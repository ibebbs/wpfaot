# Capture WPF ETW while running wpfaot.exe and report which render-path events fired.
# Uses wevtutil to register the WPF ETW manifest (Stack Overflow: https://stackoverflow.com/questions/4093445/getting-wpf-etw-events-using-xperf-exe)
# so logman can enable the provider by name. Requires Administrator.
#
# To see the wpfaot window: run PowerShell as Administrator first, then run this script from that window.
# Do not launch the script via "Run as Administrator" from a non-elevated session - the app window may not appear.
#
# If scripts are disabled: run with bypass for this session only:
#   powershell -ExecutionPolicy Bypass -File .\Capture-WpfEtw.ps1 -RunSeconds 12 -DelayAfterStart 3
#
# Usage: .\Capture-WpfEtw.ps1 [-WpfaotExe <path>] [-RunSeconds <int>] [-DelayAfterStart <int>] [-OutDir <path>] [-SkipManifestRegistration] [-ManualRun]
# -ManualRun: script starts the trace, you run wpfaot yourself (e.g. double-click), then press Enter to stop the trace (window will be visible).

param(
    [string] $WpfaotExe = "",
    [int]    $RunSeconds = 12,
    [int]    $DelayAfterStart = 3,   # Seconds to wait after launch before main wait (so you can see the window)
    [string] $OutDir = "",
    [string] $ResultFile = "",
    [switch] $SkipManifestRegistration,   # Set if manifest already registered
    [switch] $ManualRun   # Don't start wpfaot from script; prompt user to run it so the window appears in their session
)

$ErrorActionPreference = "Stop"
# Unique name per run so we never conflict with a leftover session (e.g. from a crashed previous run)
$SessionName = "WpfAotRender_$PID"
$ProviderName = "Microsoft-Windows-WPF"
$ProviderGuid = "E13B77A8-14B6-11DE-8069-001B212B5009"

# Resolve paths
$RepoRoot = Split-Path -Parent $PSScriptRoot
$ManifestPath = Join-Path $RepoRoot "wpf\src\Microsoft.DotNet.Wpf\src\Shared\Tracing\wpf-etw.man"
if (-not $WpfaotExe) {
    $WpfaotExe = Join-Path $RepoRoot "wpfaot\bin\Release\net10.0-windows\win-x64\publish\wpfaot.exe"
}
if (-not $OutDir) {
    $OutDir = $env:TEMP
}
$EtlPath = Join-Path $OutDir "wpfaot-render.etl"

# Result file: write even on failure (default to script dir)
$ResultPath = if ($ResultFile) { $ResultFile } else { Join-Path $PSScriptRoot "wpfaot-etw-result.txt" }
$sawPostRender = $false
$sawRenderHandlerBegin = $false
$sawMediaRenderBegin = $false
$events = @()
function Write-ResultSummary {
    $summary = @"
ETL: $EtlPath
WClientPostRender: $(if ($sawPostRender) { 'YES' } else { 'NO' })
WClientRenderHandlerBegin: $(if ($sawRenderHandlerBegin) { 'YES' } else { 'NO' })
WClientMediaRenderBegin: $(if ($sawMediaRenderBegin) { 'YES' } else { 'NO' })
Total WPF events: $($events.Count)
"@
    $summary | Out-File -LiteralPath $ResultPath -Encoding utf8 -Force
}

# Event ID -> name (WPF render path; from wpf-etw.cs)
$RenderEventNames = @{
    11047 = "WClientRenderHandlerBegin"
    11048 = "WClientRenderHandlerEnd"
    11051 = "WClientMediaRenderBegin"
    11052 = "WClientMediaRenderEnd"
    11053 = "WClientPostRender"
    11055 = "WClientPrecomputeSceneBegin"
    11056 = "WClientPrecomputeSceneEnd"
    11057 = "WClientCompileSceneBegin"
    11058 = "WClientCompileSceneEnd"
}

if (-not (Test-Path -LiteralPath $WpfaotExe)) {
    Write-ResultSummary
    Write-Error "wpfaot.exe not found: $WpfaotExe"
}

# Register WPF ETW manifest so the provider is known to the system (Stack Overflow approach)
if (-not $SkipManifestRegistration) {
    if (Test-Path -LiteralPath $ManifestPath) {
        Write-Host "Registering WPF ETW manifest: $ManifestPath"
        wevtutil im $ManifestPath 2>&1
        if ($LASTEXITCODE -ne 0) {
            Write-Warning "wevtutil im failed (manifest may already be installed or path invalid). Continuing."
        }
    } else {
        Write-Warning "Manifest not found: $ManifestPath. Use -SkipManifestRegistration if already registered."
    }
}

# Clean up legacy fixed-name session if left running from a previous run (ignore errors)
logman stop WpfAotRender -ets 2>$null
logman stop WpfAotRender 2>$null
logman delete WpfAotRender -ets 2>$null
logman delete WpfAotRender 2>$null
Start-Sleep -Seconds 1

# This run uses a unique session name; no need to clean it before create
logman stop $SessionName -ets 2>$null
logman delete $SessionName -ets 2>$null
Start-Sleep -Seconds 1

Write-Host "Creating trace session '$SessionName' (provider $ProviderName)..."
logman create trace $SessionName -p $ProviderName -o $EtlPath -ets
if ($LASTEXITCODE -ne 0) {
    Write-ResultSummary
    Write-Error "logman create failed. Ensure manifest was registered (wevtutil im) and run as Administrator."
}

logman start $SessionName -ets 2>&1
if ($LASTEXITCODE -ne 0) {
    Write-Warning "logman start reported an error (session may already be running after create). Continuing."
}

# Option A: script starts wpfaot (window may not appear when PowerShell is elevated)
# Option B: user runs wpfaot manually so the window appears in their session
if ($ManualRun) {
    Write-Host "Trace session '$SessionName' is running. Run wpfaot yourself so the window is visible:"
    Write-Host "  $WpfaotExe"
    Write-Host "Wait for the window, use the app, then press Enter here to stop the trace..."
    Read-Host
} else {
    Write-Host "Starting wpfaot.exe: $WpfaotExe"
    $p = Start-Process -FilePath $WpfaotExe -PassThru -WorkingDirectory (Split-Path -Parent $WpfaotExe)
    Write-Host "wpfaot launched (PID $($p.Id)). Waiting $DelayAfterStart s for window to appear..."
    Start-Sleep -Seconds $DelayAfterStart
    Write-Host "Waiting up to $RunSeconds s more - do you see the wpfaot window? (script will then stop the app and finish.)"
    try {
        $p.WaitForExit($RunSeconds * 1000)
        if (-not $p.HasExited) {
            Stop-Process -Id $p.Id -Force -ErrorAction SilentlyContinue
            Write-Host "Process stopped after timeout."
        }
    } finally {
        Start-Sleep -Milliseconds 500
    }
}

logman stop $SessionName -ets
logman delete $SessionName -ets 2>$null

if (-not (Test-Path -LiteralPath $EtlPath)) {
    Write-Error "ETL file was not created: $EtlPath"
}

Write-Host "ETL saved: $EtlPath"
Write-Host ""

# Parse ETL: get events from WPF provider (GUID)
$WpfGuid = [System.Guid]::new($ProviderGuid)
try {
    # ETL must be read in forward chronological order (-Oldest)
    $events = Get-WinEvent -Path $EtlPath -Oldest -ErrorAction SilentlyContinue | Where-Object { $_.ProviderId -eq $WpfGuid }
} catch {
    Write-Warning "Get-WinEvent failed: $_"
}

$byId = $events | Group-Object -Property Id
Write-Host "--- WPF ETW events (render path) ---"
$sawMediaRenderBegin = $false
$sawRenderHandlerBegin = $false
$sawPostRender = $false
foreach ($g in ($byId | Sort-Object Name)) {
    $id = [int]$g.Name
    $name = $RenderEventNames[$id]
    if (-not $name) { $name = "Event_$id" }
    Write-Host ("  {0,6} {1} : {2}" -f $id, $name, $g.Count)
    if ($id -eq 11051) { $sawMediaRenderBegin = $true }
    if ($id -eq 11047) { $sawRenderHandlerBegin = $true }
    if ($id -eq 11053) { $sawPostRender = $true }
}
if ($byId.Count -eq 0) {
    Write-Host "  (no WPF events found in trace)"
}

Write-Host ""
Write-Host "--- Diagnosis ---"
if ($events.Count -eq 0) {
    Write-Host "No WPF events were captured. Possible causes: provider not enabled for process, or app exited before any render."
} elseif (-not $sawPostRender) {
    Write-Host "WClientPostRender never fired: render was never requested or message never posted."
} elseif (-not $sawRenderHandlerBegin) {
    Write-Host "WClientRenderHandlerBegin never fired: render handler did not run (e.g. Channel was null and we returned early)."
} elseif (-not $sawMediaRenderBegin) {
    Write-Host "WClientMediaRenderBegin never fired: we entered the handler but returned early before Render() (e.g. Channel still null after retry)."
} else {
    Write-Host "WClientMediaRenderBegin fired: MIL Render() ran. If the window is still blank, the issue is downstream (compile, channel commit, or composition)."
}
Write-Host ""
Write-Host "Full ETL: $EtlPath (open in PerfView for details)."
Write-ResultSummary
