param(
    [string]$Mesh = '',
    [int[]]$Objects = @(1, 4),
    [ValidateRange(1, 10)][int]$Repeats = 2,
    [switch]$DisableImplicitLayers,
    [string]$Output = '',
    [string]$Scene = '',
    [int[]]$SceneMultiplier = @(1)
)
$ErrorActionPreference = 'Stop'
$benchmarkRoot = (Resolve-Path (Join-Path $PSScriptRoot '../../..')).Path
$forgeExe = Join-Path $benchmarkRoot 'artifacts/BifrostForgeCube.CSharp/Release/net8.0/BifrostForgeCube.CSharp.exe'
$legacyRunner = Join-Path $PSScriptRoot '../LegacyCube.CSharp/Run.ps1'
if ($Mesh) { $Mesh = (Resolve-Path -LiteralPath $Mesh).Path }
if ($Scene -and ($Mesh -or $PSBoundParameters.ContainsKey('Objects'))) { throw 'Scene cannot be combined with Mesh or Objects.' }
if (!$Scene -and $PSBoundParameters.ContainsKey('SceneMultiplier')) { throw 'SceneMultiplier requires Scene.' }
if (!$Objects.Count -or !$SceneMultiplier.Count) { throw 'At least one workload is required.' }
foreach ($count in $Objects) {
    if ($count -lt 1 -or $count -gt 10000) { throw 'Objects must be in 1..10000.' }
}
if (!$Output) { $Output = Join-Path $benchmarkRoot ('artifacts/BifrostForgeBenchmark/scenes-' + (Get-Date -Format 'yyyyMMdd-HHmmss')) }
New-Item -ItemType Directory -Path $Output -Force | Out-Null
$benchmarkAssets = [ordered]@{}
$benchmarkCases = @()
$benchmarkSourceSceneHash = $null
$benchmarkResolvedScene = $null
if ($Scene) {
    $Scene = (Resolve-Path -LiteralPath $Scene).Path
    $benchmarkSourceSceneHash = (Get-FileHash -LiteralPath $Scene -Algorithm SHA256).Hash
    $benchmarkDefinition = Get-Content -LiteralPath $Scene -Raw | ConvertFrom-Json
    if (!$benchmarkDefinition.groups -or !$benchmarkDefinition.groups.Count) { throw 'Scene requires groups.' }
    $benchmarkSceneDirectory = Split-Path -Parent $Scene
    [long]$benchmarkBaseCount = 0
    foreach ($group in $benchmarkDefinition.groups) {
        [long]$benchmarkGroupCount = if ($null -eq $group.count) { 1 } else { $group.count }
        if ($benchmarkGroupCount -lt 0) { throw 'Group counts cannot be negative.' }
        $benchmarkBaseCount += $benchmarkGroupCount
        if ($group.mesh) {
            $group.mesh = [IO.Path]::GetFullPath($group.mesh, $benchmarkSceneDirectory)
            if ($benchmarkGroupCount -gt 0 -and !$benchmarkAssets.Contains($group.mesh)) {
                $benchmarkAssets[$group.mesh] = (Get-FileHash -LiteralPath $group.mesh -Algorithm SHA256).Hash
            }
        }
    }
    $benchmarkResolvedScene = Join-Path ([IO.Path]::GetFullPath($Output)) 'scene.resolved.json'
    $benchmarkDefinition | ConvertTo-Json -Depth 6 | Set-Content -LiteralPath $benchmarkResolvedScene -Encoding utf8
    foreach ($factor in $SceneMultiplier) {
        $benchmarkTotalCount = $benchmarkBaseCount * $factor
        if ($factor -lt 1 -or $benchmarkTotalCount -lt 1 -or $benchmarkTotalCount -gt 10000) { throw 'Multiplied scene requires 1..10000 objects.' }
        $benchmarkCases += [pscustomobject]@{ Tag = "mixed-x$factor"; Objects = $benchmarkTotalCount; Multiplier = $factor }
    }
}
else {
    if ($Mesh) { $benchmarkAssets[$Mesh] = (Get-FileHash -LiteralPath $Mesh -Algorithm SHA256).Hash }
    foreach ($count in $Objects) { $benchmarkCases += [pscustomobject]@{ Tag = "$count"; Objects = $count; Multiplier = 1 } }
}
$benchmarkSavedSdk = $env:VULKAN_SDK
$benchmarkSavedLayers = $env:VK_LOADER_LAYERS_DISABLE
$benchmarkSavedRtss = $env:DISABLE_RTSS_LAYER
$benchmarkResults = [System.Collections.Generic.List[object]]::new()
try {
    if (!$env:VULKAN_SDK) { $env:VULKAN_SDK = 'D:/VulkanSDK/1.4.357.0' }
    if ($DisableImplicitLayers) {
        $env:VK_LOADER_LAYERS_DISABLE = '~implicit~'
        $env:DISABLE_RTSS_LAYER = '1'
    }
    foreach ($case in $benchmarkCases) {
        $count = $case.Objects
        for ($repeat = 1; $repeat -le $Repeats; $repeat++) {
            # Alternate order to reduce a consistent first/second-run bias.
            $order = if ($repeat % 2) { @('Forge', 'OpenGL') } else { @('OpenGL', 'Forge') }
            foreach ($backend in $order) {
                $log = Join-Path $Output "$backend-$($case.Tag)-$repeat.txt"
                Write-Output "Running $backend; objects=$count; repeat=$repeat"
                if ($backend -eq 'Forge') {
                    $benchmarkArgs = @('--benchmark', '--profile', '--gpu', 'RTX 3070', '--present-mode', 'Immediate', '--static')
                    if ($Scene) { $benchmarkArgs += @('--scene', $benchmarkResolvedScene, '--scene-multiplier', "$($case.Multiplier)") }
                    else {
                        $benchmarkArgs += @('--objects', "$count")
                        if ($Mesh) { $benchmarkArgs += @('--mesh', $Mesh) }
                    }
                    & $forgeExe @benchmarkArgs *> $log
                }
                else {
                    if ($Scene) { & $legacyRunner -Gpu NVIDIA -Benchmark -Scene $benchmarkResolvedScene -SceneMultiplier $case.Multiplier -Static *> $log }
                    else { & $legacyRunner -Gpu NVIDIA -Benchmark -Mesh $Mesh -Objects $count -Static *> $log }
                }
                if ($LASTEXITCODE -ne 0) { throw "$backend failed. See $log" }
                $text = Get-Content -LiteralPath $log -Raw
                $match = [regex]::Match($text, '([\d.]+) FPS; mean ([\d.]+) ms; p50 ([\d.]+) ms; p95 ([\d.]+) ms; p99 ([\d.]+) ms')
                if (!$match.Success) { throw "Missing benchmark result in $log" }
                $culture = [Globalization.CultureInfo]::InvariantCulture
                $benchmarkResults.Add([ordered]@{
                    Backend = $backend; Objects = $count; SceneMultiplier = $case.Multiplier; Repeat = $repeat
                    FPS = [double]::Parse($match.Groups[1].Value, $culture)
                    MeanMs = [double]::Parse($match.Groups[2].Value, $culture)
                    P50Ms = [double]::Parse($match.Groups[3].Value, $culture)
                    P95Ms = [double]::Parse($match.Groups[4].Value, $culture)
                    P99Ms = [double]::Parse($match.Groups[5].Value, $culture)
                    Log = $log
                })
                Write-Output $match.Value
            }
        }
    }
}
finally {
    $env:VULKAN_SDK = $benchmarkSavedSdk
    $env:VK_LOADER_LAYERS_DISABLE = $benchmarkSavedLayers
    $env:DISABLE_RTSS_LAYER = $benchmarkSavedRtss
    [ordered]@{
        Mesh = $Mesh
        MeshSha256 = $(if ($Mesh) { $benchmarkAssets[$Mesh] } else { $null })
        SourceScene = $Scene; SourceSceneSha256 = $benchmarkSourceSceneHash
        ResolvedScene = $benchmarkResolvedScene; MeshAssets = $benchmarkAssets
        GPU = 'RTX 3070 Laptop GPU'; Window = '960x640'; Pose = 'static at 0.75 seconds'
        WarmupSeconds = 2; MeasurementSeconds = 10
        DisableImplicitLayers = $DisableImplicitLayers.IsPresent
        Results = $benchmarkResults.ToArray()
    } | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath (Join-Path $Output 'results.json') -Encoding utf8
}
