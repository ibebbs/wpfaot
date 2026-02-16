# Run wpfaot.exe with WpfAotDiagnostics=1 and report render-path log findings.
# Usage: .\Run-WpfaotDiagnostics.ps1 [-WpfaotExe <path>] [-RunSeconds <int>]

param(
    [string] $WpfaotExe = "",
    [int]    $RunSeconds = 6
)

$ErrorActionPreference = "Stop"
$RepoRoot = Split-Path -Parent $PSScriptRoot
if (-not $WpfaotExe) {
    $WpfaotExe = Join-Path $RepoRoot "wpfaot\bin\Release\net10.0-windows\win-x64\publish\wpfaot.exe"
}
$LogPath = Join-Path $env:TEMP "wpfaot-render.log"
$ResultPath = Join-Path $PSScriptRoot "wpfaot-diagnostics-result.txt"

if (-not (Test-Path -LiteralPath $WpfaotExe)) {
    Write-Error "wpfaot.exe not found: $WpfaotExe. Run: dotnet publish -c Release -r win-x64 from wpfaot folder."
}

# Clear previous log so we only see this run
if (Test-Path -LiteralPath $LogPath) {
    Remove-Item -LiteralPath $LogPath -Force
}

$env:WpfAotDiagnostics = "1"
Write-Host "Starting wpfaot.exe with WpfAotDiagnostics=1 (wait $RunSeconds s)..."
$p = Start-Process -FilePath $WpfaotExe -PassThru -WorkingDirectory (Split-Path -Parent $WpfaotExe)
try {
    $p.WaitForExit($RunSeconds * 1000)
    if (-not $p.HasExited) {
        Stop-Process -Id $p.Id -Force -ErrorAction SilentlyContinue
    }
} finally {
    Remove-Item env:WpfAotDiagnostics -ErrorAction SilentlyContinue
}

Start-Sleep -Milliseconds 300

$logContent = ""
if (Test-Path -LiteralPath $LogPath) {
    $logContent = Get-Content -LiteralPath $LogPath -Raw -ErrorAction SilentlyContinue
}

$earlyReturn = $logContent -match "early return \(Channel still null\)"
$proceedingToRender = $logContent -match "proceeding to render"
$compileConnected = $logContent -match "Compile: IsConnected true"
$compileSkipped = $logContent -match "Compile: IsConnected false"
$channelNullOnEntry = $logContent -match "Channel null on entry"

$report = @()
$report += "--- wpfaot render diagnostics ---"
$report += "Log: $LogPath"
$report += "Channel null on entry: $(if ($channelNullOnEntry) { 'YES' } else { 'NO' })"
$report += "Early return (Channel still null): $(if ($earlyReturn) { 'YES' } else { 'NO' })"
$report += "Proceeding to render: $(if ($proceedingToRender) { 'YES' } else { 'NO' })"
$report += "Compile IsConnected true: $(if ($compileConnected) { 'YES' } else { 'NO' })"
$report += "Compile IsConnected false (skip): $(if ($compileSkipped) { 'YES' } else { 'NO' })"
$report += ""
$report += "--- Diagnosis ---"
if (-not $logContent) {
    $report += "No log file. Ensure WPF fork is built with diagnostic logging and wpfaot uses the fork."
} elseif ($earlyReturn) {
    $report += "RenderMessageHandlerCore returns early: Channel is still null after EnsureTransportConnected/ConnectChannels. Fix: channel creation or retry logic in MediaSystem/MediaContext."
} elseif (-not $proceedingToRender) {
    $report += "RenderMessageHandlerCore never reached 'proceeding to render'. Check log lines above."
} elseif ($compileSkipped -and -not $compileConnected) {
    $report += "We reach Render() but Compile sees IsConnected=false. CompositionTarget.Render is not calling _rootVisual.Render; scene not compiled."
} elseif ($compileConnected) {
    $report += "Compile ran (_rootVisual.Render called). If window is still blank, issue is downstream (channel commit, composition, or DWM)."
}
$report += ""
$report += "--- Last 30 log lines ---"
if ($logContent) {
    $lines = $logContent -split "`n"
    $report += $lines | Select-Object -Last 30
} else {
    $report += "(none)"
}

$report | Out-File -LiteralPath $ResultPath -Encoding utf8 -Force
$report | Write-Host
Write-Host ""
Write-Host "Result saved: $ResultPath"

# Exit 0 if we saw compile run, 1 otherwise (for automation)
if ($compileConnected) { exit 0 } else { exit 1 }
