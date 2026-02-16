# collect-perf.ps1 — Publish wpfaot in 3 deployment modes and collect performance stats.
# Usage: powershell -ExecutionPolicy Bypass -File scripts\collect-perf.ps1
# Output: wpfaot-perf.md at the repository root.

param(
    [int]$Iterations = 3,        # timed startup runs (median is reported)
    [int]$WarmupRuns  = 1,        # discarded cold-cache runs before timing
    [int]$StabiliseMs = 2000      # ms to wait after window appears before reading memory
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$repoRoot    = Split-Path $PSScriptRoot -Parent
$projDir     = Join-Path $repoRoot 'wpfaot'
$csproj      = Join-Path $projDir  'wpfaot.csproj'
$perfOutDir  = Join-Path $projDir  'bin\perf'
$reportPath  = Join-Path $repoRoot 'wpfaot-perf.md'

# ---------------------------------------------------------------------------
# Helpers
# ---------------------------------------------------------------------------

function Write-Step([string]$msg) { Write-Host "`n>>> $msg" -ForegroundColor Cyan }

function Measure-DirectorySize([string]$dir) {
    $items    = Get-ChildItem $dir -Recurse -File
    $pdbItems = $items | Where-Object { $_.Extension -eq '.pdb' }
    $rtItems  = $items | Where-Object { $_.Extension -ne '.pdb' }

    $totalBytes = ($items | Measure-Object -Property Length -Sum).Sum
    $pdbBytes   = if ($pdbItems) { ($pdbItems | Measure-Object -Property Length -Sum).Sum } else { 0 }
    $rtBytes    = $totalBytes - $pdbBytes

    return @{
        TotalBytes   = [long]$totalBytes
        TotalMB      = [math]::Round($totalBytes / 1MB, 2)
        FileCount    = $items.Count
        RuntimeFiles = $rtItems.Count
        RuntimeMB    = [math]::Round($rtBytes / 1MB, 2)
        PdbFiles     = if ($pdbItems) { $pdbItems.Count } else { 0 }
        PdbMB        = [math]::Round($pdbBytes / 1MB, 2)
    }
}

function Get-SharedRuntimeSize() {
    # Measure the WindowsDesktop shared runtime for context
    $runtimeDir = "C:\Program Files\dotnet\shared\Microsoft.WindowsDesktop.App\10.0.2"
    if (Test-Path $runtimeDir) {
        $items = Get-ChildItem $runtimeDir -Recurse -File
        $totalBytes = ($items | Measure-Object -Property Length -Sum).Sum
        return [math]::Round($totalBytes / 1MB, 2)
    }
    return $null
}

function Measure-App([string]$exePath, [string]$arguments, [int]$iterations, [int]$warmups, [int]$stabiliseMs) {
    # Returns hashtable: StartupMs (median), WorkingSetMB, PrivateMemMB
    $startupTimes = @()

    $totalRuns = $warmups + $iterations
    for ($i = 0; $i -lt $totalRuns; $i++) {
        $isWarmup = ($i -lt $warmups)
        $label = if ($isWarmup) { "warmup $($i+1)" } else { "run $($i - $warmups + 1)" }
        Write-Host "    $label ... " -NoNewline

        $psi = New-Object System.Diagnostics.ProcessStartInfo
        $psi.FileName  = $exePath
        if ($arguments) { $psi.Arguments = $arguments }
        $psi.UseShellExecute = $false

        $sw = [System.Diagnostics.Stopwatch]::StartNew()
        $proc = [System.Diagnostics.Process]::Start($psi)

        # Poll for main window handle (window visible)
        $timeout = 30000  # 30s max
        $elapsed = 0
        while ($proc.MainWindowHandle -eq [IntPtr]::Zero -and $elapsed -lt $timeout) {
            Start-Sleep -Milliseconds 50
            $elapsed += 50
            $proc.Refresh()
        }
        $sw.Stop()
        $startupMs = $sw.ElapsedMilliseconds

        if ($proc.MainWindowHandle -eq [IntPtr]::Zero) {
            Write-Host "TIMEOUT (no window after ${timeout}ms)" -ForegroundColor Red
            try { $proc.Kill(); $null = $proc.WaitForExit(5000) } catch {}
            continue
        }

        Write-Host "window in ${startupMs}ms" -NoNewline

        # Memory measurement (last timed run only, or warmup if needed)
        $workingSetMB  = $null
        $privateMemMB  = $null

        if (-not $isWarmup -and $i -eq ($totalRuns - 1)) {
            # Last timed run — measure memory after stabilisation
            Start-Sleep -Milliseconds $stabiliseMs
            $proc.Refresh()
            $workingSetMB  = [math]::Round($proc.WorkingSet64 / 1MB, 1)
            $privateMemMB  = [math]::Round($proc.PrivateMemorySize64 / 1MB, 1)
            Write-Host ", WS=${workingSetMB}MB, PM=${privateMemMB}MB" -NoNewline
        }

        Write-Host ""

        try { $proc.Kill(); $null = $proc.WaitForExit(5000) } catch {}

        if (-not $isWarmup) {
            $startupTimes += $startupMs
        }
    }

    # Median startup time
    $sorted = $startupTimes | Sort-Object
    $medianIdx = [math]::Floor($sorted.Count / 2)
    $medianStartup = if ($sorted.Count -gt 0) { $sorted[$medianIdx] } else { -1 }

    return @{
        StartupMs     = $medianStartup
        WorkingSetMB  = $workingSetMB
        PrivateMemMB  = $privateMemMB
    }
}

# ---------------------------------------------------------------------------
# Publish all 3 modes
# ---------------------------------------------------------------------------

# Clean perf output
if (Test-Path $perfOutDir) { Remove-Item $perfOutDir -Recurse -Force }

$modes = @(
    @{
        Name     = 'Framework-dependent'
        Label    = 'fdd'
        OutDir   = Join-Path $perfOutDir 'fdd'
        Args     = @('-c', 'Release', '-p:PublishAot=false', '-p:SelfContained=false', '--no-self-contained')
        RunExe   = 'dotnet'
        RunArgs  = $null   # set after publish (path to DLL)
    },
    @{
        Name     = 'Self-contained'
        Label    = 'scd'
        OutDir   = Join-Path $perfOutDir 'scd'
        Args     = @('-c', 'Release', '-r', 'win-x64', '--self-contained', 'true', '-p:PublishAot=false', '-p:PublishTrimmed=false')
        RunExe   = $null   # set after publish
        RunArgs  = $null
    },
    @{
        Name     = 'AOT + trimmed'
        Label    = 'aot'
        OutDir   = Join-Path $perfOutDir 'aot'
        Args     = @('-c', 'Release', '-r', 'win-x64')
        RunExe   = $null   # set after publish
        RunArgs  = $null
    }
)

foreach ($mode in $modes) {
    Write-Step "Publishing: $($mode.Name)"
    $publishArgs = @('publish', $csproj) + $mode.Args + @('-o', $mode.OutDir)
    Write-Host "  dotnet $($publishArgs -join ' ')"
    $publishOutput = & dotnet @publishArgs 2>&1
    $exitCode = $LASTEXITCODE
    if ($exitCode -ne 0) {
        Write-Host "PUBLISH FAILED (exit $exitCode):" -ForegroundColor Red
        $publishOutput | ForEach-Object { Write-Host "  $_" }
        exit 1
    }
    Write-Host "  Published to $($mode.OutDir)"

    # Resolve run command
    if ($mode.Label -eq 'fdd') {
        $mode.RunArgs = (Join-Path $mode.OutDir 'wpfaot.dll')
    } else {
        $mode.RunExe = (Join-Path $mode.OutDir 'wpfaot.exe')
    }
}

# ---------------------------------------------------------------------------
# Collect measurements
# ---------------------------------------------------------------------------

$results = @()

foreach ($mode in $modes) {
    Write-Step "Measuring: $($mode.Name)"

    # Deployment size
    $size = Measure-DirectorySize $mode.OutDir
    Write-Host "  Size: $($size.TotalMB) MB ($($size.FileCount) files)"

    # Startup + memory
    $perf = Measure-App -exePath $mode.RunExe -arguments $mode.RunArgs `
                        -iterations $Iterations -warmups $WarmupRuns `
                        -stabiliseMs $StabiliseMs

    $results += @{
        Name         = $mode.Name
        Label        = $mode.Label
        SizeMB       = $size.TotalMB
        FileCount    = $size.FileCount
        RuntimeFiles = $size.RuntimeFiles
        RuntimeMB    = $size.RuntimeMB
        PdbFiles     = $size.PdbFiles
        PdbMB        = $size.PdbMB
        StartupMs    = $perf.StartupMs
        WorkingSetMB = $perf.WorkingSetMB
        PrivateMemMB = $perf.PrivateMemMB
    }
}

# ---------------------------------------------------------------------------
# Gather environment info
# ---------------------------------------------------------------------------

$dotnetVersion = (dotnet --version 2>&1).Trim()
$osVersion     = [System.Environment]::OSVersion.VersionString
$cpuName       = (Get-CimInstance Win32_Processor | Select-Object -First 1).Name
$ramGB         = [math]::Round((Get-CimInstance Win32_ComputerSystem).TotalPhysicalMemory / 1GB, 0)
$sharedRtMB    = Get-SharedRuntimeSize

# ---------------------------------------------------------------------------
# Write report
# ---------------------------------------------------------------------------

Write-Step "Writing report to $reportPath"

$fdd = $results | Where-Object { $_.Label -eq 'fdd' }
$scd = $results | Where-Object { $_.Label -eq 'scd' }
$aot = $results | Where-Object { $_.Label -eq 'aot' }

$report = @"
# wpfaot Performance Comparison

> Auto-generated by ``scripts/collect-perf.ps1`` on $(Get-Date -Format 'yyyy-MM-dd HH:mm')

## Environment

| Property | Value |
|----------|-------|
| .NET SDK | $dotnetVersion |
| OS | $osVersion |
| CPU | $cpuName |
| RAM | ${ramGB} GB |
| WPF | Fork (from ``wpf\artifacts\packaging``) |

## Results

| Metric | Framework-dependent | Self-contained | AOT + trimmed |
|--------|--------------------:|---------------:|--------------:|
| Deployment size | $($fdd.SizeMB) MB | $($scd.SizeMB) MB | $($aot.SizeMB) MB |
| Runtime files | $($fdd.RuntimeFiles) files ($($fdd.RuntimeMB) MB) | $($scd.RuntimeFiles) files ($($scd.RuntimeMB) MB) | $($aot.RuntimeFiles) files ($($aot.RuntimeMB) MB) |
| PDB files | $($fdd.PdbFiles) files ($($fdd.PdbMB) MB) | $($scd.PdbFiles) files ($($scd.PdbMB) MB) | $($aot.PdbFiles) files ($($aot.PdbMB) MB) |
| Startup time (median) | $($fdd.StartupMs) ms | $($scd.StartupMs) ms | $($aot.StartupMs) ms |
| Working set (RSS) | $($fdd.WorkingSetMB) MB | $($scd.WorkingSetMB) MB | $($aot.WorkingSetMB) MB |
| Private memory | $($fdd.PrivateMemMB) MB | $($scd.PrivateMemMB) MB | $($aot.PrivateMemMB) MB |

$(if ($sharedRtMB) { "**Note**: Framework-dependent deployment requires the .NET WindowsDesktop runtime ($sharedRtMB MB) to be pre-installed." })

## Methodology

- **Deployment size**: Total size of all files in the publish output directory (recursive).
- **Startup time**: Elapsed time from ``Process.Start()`` to ``MainWindowHandle != 0`` (window visible). $WarmupRuns warmup run(s) discarded, median of $Iterations timed runs reported.
- **Working set**: ``Process.WorkingSet64`` (physical RAM) measured ${StabiliseMs}ms after the window appeared, on the final timed run.
- **Private memory**: ``Process.PrivateMemorySize64`` (committed virtual memory) measured at the same point.
- **Framework-dependent** mode is launched via ``dotnet wpfaot.dll``; the other two modes launch ``wpfaot.exe`` directly.
- All modes use the same WPF fork assemblies. Feature switches (Accessibility, Printing, etc. disabled) are set in the csproj but only take effect during trimming (AOT mode).

## Deployment Mode Details

### Framework-dependent (not self-contained)
The publish output contains only the application assembly, its dependencies (including the WPF fork DLLs), and configuration files. The .NET 10 runtime must be installed on the target machine. This is the smallest deployment but requires a compatible runtime.

### Self-contained (no AOT)
The publish output includes the full .NET 10 runtime alongside the application. No pre-installed runtime is required. At $($scd.RuntimeMB) MB of runtime files, this is the largest deployment due to the complete runtime inclusion.

### AOT + trimmed (Native AOT)
The application is ahead-of-time compiled to a native executable. The IL trimmer removes unused code, and feature switches eliminate disabled subsystems. The $($aot.RuntimeFiles) runtime files ($($aot.RuntimeMB) MB) consist of the single native AOT binary (``wpfaot.exe``) plus native C++ DLLs required by WPF (``D3DCompiler_47_cor3.dll``, ``wpfgfx_cor3.dll``, ``PresentationNative_cor3.dll``, ``PenImc_cor3.dll``, ``vcruntime140_cor3.dll``). The $($aot.PdbFiles) PDB files ($($aot.PdbMB) MB) are debug symbols not required at runtime.
"@

Set-Content -Path $reportPath -Value $report -Encoding UTF8
Write-Step "Done. Report written to $reportPath"
