param([string]$Output = '')
$ErrorActionPreference = 'Stop'
$legacyTraceRoot = (Resolve-Path (Join-Path $PSScriptRoot '../../..')).Path
if (!$Output) { $Output = Join-Path $legacyTraceRoot 'artifacts/BifrostForgeBenchmark/legacy-gpu.etl' }
wpr -start GPU -filemode
if ($LASTEXITCODE -ne 0) { throw 'GPU capture could not start. Use an administrator PowerShell and ensure another WPR session is not active.' }
try {
    & (Join-Path $PSScriptRoot 'Run.ps1') -Gpu NVIDIA -Benchmark
    if ($LASTEXITCODE -ne 0) { throw 'Legacy benchmark failed; inspect its output.' }
}
finally {
    wpr -stop $Output
}
