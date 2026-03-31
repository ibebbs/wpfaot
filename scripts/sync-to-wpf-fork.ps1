# sync-to-wpf-fork.ps1 — Extract wpf/-scoped commits from the mono-repo and apply
# them as patches to a local clone of ibebbs/wpf@feature/native-aot.
#
# Usage:
#   powershell -ExecutionPolicy Bypass -File scripts\sync-to-wpf-fork.ps1 -WpfForkPath C:\Source\wpf
#   powershell -ExecutionPolicy Bypass -File scripts\sync-to-wpf-fork.ps1 -DryRun
#   powershell -ExecutionPolicy Bypass -File scripts\sync-to-wpf-fork.ps1 -FileSync -WpfForkPath C:\Source\wpf
#
# First-time setup:
#   1. Clone the WPF fork alongside the mono-repo:
#        cd C:\Source
#        git clone https://github.com/ibebbs/wpf.git
#        cd wpf
#        git checkout feature/native-aot
#   2. Run this script. It will generate patches for all mono-repo commits that
#      touch wpf/ since origin/main (or since the last sync) and apply them to
#      the fork clone.

param(
    [string]$WpfForkPath,
    [string]$ForkBranch = 'feature/native-aot',
    [switch]$Push,
    [switch]$DryRun,
    [switch]$FileSync
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$repoRoot   = Split-Path $PSScriptRoot -Parent
$markerFile = Join-Path $repoRoot '.last-wpf-sync'

# Resolve the wpf fork clone path: explicit param > sibling directory > error
if (-not $WpfForkPath) {
    $siblingPath = Join-Path (Split-Path $repoRoot -Parent) 'wpf'
    if (Test-Path (Join-Path $siblingPath '.git')) {
        $WpfForkPath = $siblingPath
    }
}

function Write-Step([string]$msg)  { Write-Host "`n>>> $msg" -ForegroundColor Cyan }
function Write-Info([string]$msg)  { Write-Host "    $msg" }
function Write-Warn([string]$msg)  { Write-Host "    $msg" -ForegroundColor Yellow }
function Write-Err([string]$msg)   { Write-Host "    $msg" -ForegroundColor Red }

# ---------------------------------------------------------------------------
# Determine sync range
# ---------------------------------------------------------------------------

function Get-SyncBase {
    if (Test-Path $markerFile) {
        $hash = (Get-Content $markerFile -Raw).Trim()
        $valid = git -C $repoRoot rev-parse --verify "$hash^{commit}" 2>$null
        if ($valid) { return $hash }
        Write-Warn "Marker commit $hash not found in history; falling back to origin/main."
    }
    return 'origin/main'
}

function Get-WpfCommits([string]$base) {
    $lines = git -C $repoRoot log --oneline "$base..HEAD" -- wpf/ 2>&1
    if (-not $lines -or $lines.Count -eq 0) { return @() }
    return @($lines)
}

# ---------------------------------------------------------------------------
# Patch-based sync (default)
# ---------------------------------------------------------------------------

function Invoke-PatchSync {
    param([string]$base)

    $patchDir = Join-Path ([System.IO.Path]::GetTempPath()) "wpfaot-patches-$(Get-Date -Format 'yyyyMMdd-HHmmss')"
    New-Item -ItemType Directory -Path $patchDir -Force | Out-Null

    Write-Step "Generating patches ($base..HEAD -- wpf/)"
    git -C $repoRoot format-patch --relative=wpf/ -o $patchDir "$base..HEAD" -- wpf/
    $patches = Get-ChildItem $patchDir -Filter '*.patch' | Sort-Object Name
    if ($patches.Count -eq 0) {
        Write-Info "No patches generated."
        Remove-Item $patchDir -Recurse -Force
        return $false
    }
    Write-Info "$($patches.Count) patch(es) generated in $patchDir"
    foreach ($p in $patches) { Write-Info "  $($p.Name)" }

    if ($DryRun) {
        Write-Warn "Dry-run mode — patches were NOT applied."
        return $false
    }

    # Verify fork clone
    if (-not $WpfForkPath -or -not (Test-Path (Join-Path $WpfForkPath '.git'))) {
        Write-Err "WPF fork clone not found. Specify -WpfForkPath or clone ibebbs/wpf as a sibling directory."
        Write-Err "Patches are saved at: $patchDir"
        return $false
    }

    # Verify git identity is configured in the fork clone
    $userName  = git -C $WpfForkPath config user.name 2>$null
    $userEmail = git -C $WpfForkPath config user.email 2>$null
    if (-not $userName -or -not $userEmail) {
        Write-Err "Git identity not configured in $WpfForkPath."
        Write-Err "Run the following to fix:"
        Write-Err "  git -C $WpfForkPath config user.name `"Your Name`""
        Write-Err "  git -C $WpfForkPath config user.email `"you@example.com`""
        Write-Err "Patches are saved at: $patchDir"
        return $false
    }

    Write-Step "Applying patches to $WpfForkPath ($ForkBranch)"
    $currentBranch = git -C $WpfForkPath branch --show-current
    if ($currentBranch -ne $ForkBranch) {
        Write-Info "Switching to branch $ForkBranch"
        git -C $WpfForkPath checkout $ForkBranch
    }

    $patchFiles = ($patches | Sort-Object Name | ForEach-Object { $_.FullName })
    $amResult = git -C $WpfForkPath am @patchFiles 2>&1
    $amExitCode = $LASTEXITCODE
    if ($amExitCode -ne 0) {
        Write-Err "git am failed. Resolve conflicts in $WpfForkPath then run:"
        Write-Err "  cd $WpfForkPath"
        Write-Err "  git am --continue"
        Write-Err ""
        Write-Err "Or abort with: git am --abort"
        Write-Host $amResult
        return $false
    }

    Write-Info "All patches applied successfully."
    Remove-Item $patchDir -Recurse -Force
    return $true
}

# ---------------------------------------------------------------------------
# File-level sync (fallback)
# ---------------------------------------------------------------------------

function Invoke-FileSync {
    if (-not $WpfForkPath -or -not (Test-Path (Join-Path $WpfForkPath '.git'))) {
        Write-Err "WPF fork clone not found. Specify -WpfForkPath or clone ibebbs/wpf as a sibling directory."
        return $false
    }

    Write-Step "File-level sync: mirroring wpf/ -> $WpfForkPath"

    $currentBranch = git -C $WpfForkPath branch --show-current
    if ($currentBranch -ne $ForkBranch) {
        Write-Info "Switching to branch $ForkBranch"
        git -C $WpfForkPath checkout $ForkBranch
    }

    $source = Join-Path $repoRoot 'wpf'
    $excludeDirs = @('.git', 'artifacts', '.dotnet', '.packages', '.tools', '.vs', 'bin', 'obj')
    $excludeArgs = $excludeDirs | ForEach-Object { "/XD"; $_ }

    if ($DryRun) {
        Write-Info "Dry-run: would robocopy $source -> $WpfForkPath"
        robocopy $source $WpfForkPath /MIR /XO @excludeArgs /L /NJH /NJS /NP | Select-Object -First 30
        Write-Warn "Dry-run mode — no files were copied."
        return $false
    }

    robocopy $source $WpfForkPath /MIR @excludeArgs /NJH /NJS /NP
    # robocopy returns 0-7 for success/partial
    if ($LASTEXITCODE -gt 7) {
        Write-Err "robocopy failed with exit code $LASTEXITCODE"
        return $false
    }

    $monoHead = git -C $repoRoot rev-parse --short HEAD
    git -C $WpfForkPath add -A
    $status = git -C $WpfForkPath status --porcelain
    if (-not $status) {
        Write-Info "No differences — fork is already in sync."
        return $true
    }

    $commitMsg = "Sync from wpfaot mono-repo at $monoHead"
    git -C $WpfForkPath commit -m $commitMsg
    Write-Info "Committed: $commitMsg"
    return $true
}

# ---------------------------------------------------------------------------
# Main
# ---------------------------------------------------------------------------

Write-Step "WPF Fork Sync"
Write-Info "Mono-repo:  $repoRoot"
Write-Info "Fork clone: $(if ($WpfForkPath) { $WpfForkPath } else { '(not specified)' })"
Write-Info "Mode:       $(if ($FileSync) { 'file-sync' } else { 'patch' })"
Write-Info "Dry-run:    $DryRun"

$base = Get-SyncBase
Write-Info "Sync base:  $base"

$commits = Get-WpfCommits $base
if ($commits.Count -eq 0) {
    Write-Info "No commits touching wpf/ since $base. Nothing to sync."
    exit 0
}

Write-Step "Commits to sync ($($commits.Count)):"
foreach ($c in $commits) { Write-Info "  $c" }

if ($FileSync) {
    $ok = Invoke-FileSync
} else {
    $ok = Invoke-PatchSync -base $base
}

if ($ok) {
    # Update marker
    $head = git -C $repoRoot rev-parse HEAD
    Set-Content -Path $markerFile -Value $head -NoNewline
    Write-Info "Sync marker updated: $head"

    if ($Push -and -not $DryRun) {
        Write-Step "Pushing to origin/$ForkBranch"
        git -C $WpfForkPath push origin $ForkBranch
        Write-Info "Push complete."
    } elseif ($Push) {
        Write-Warn "Dry-run mode — push skipped."
    }
}

Write-Host ""
