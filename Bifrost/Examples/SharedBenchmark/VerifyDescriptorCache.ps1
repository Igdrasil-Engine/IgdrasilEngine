param(
    [string]$RenderDoc = (Join-Path $env:ProgramFiles 'RenderDoc/qrenderdoc.exe'),
    [string]$VulkanSdkDir = $env:VULKAN_SDK,
    [string]$Gpu = 'RTX 3070',
    [string]$Output = ''
)
$ErrorActionPreference = 'Stop'
$descriptorTestRoot = (Resolve-Path (Join-Path $PSScriptRoot '../../..')).Path
if (!$Output) { $Output = Join-Path $descriptorTestRoot ('artifacts/BifrostForgeBenchmark/descriptor-regression-' + (Get-Date -Format 'yyyyMMdd-HHmmss')) }
if (!$VulkanSdkDir) { throw 'Set VULKAN_SDK or pass VulkanSdkDir so the sample can compile its shader.' }
if (!(Test-Path -LiteralPath $RenderDoc)) { throw "RenderDoc executable not found: $RenderDoc" }
New-Item -ItemType Directory -Path $Output -Force | Out-Null
$Output = (Resolve-Path -LiteralPath $Output).Path
if (Get-ChildItem -LiteralPath $Output -Filter 'texture_frame*.rdc') { throw 'Choose an output directory without previous captures.' }
$descriptorTestVariables = @('BIFROST_DESCRIPTOR_TEST_ROOT', 'BIFROST_DESCRIPTOR_TEST_OUTPUT', 'BIFROST_DESCRIPTOR_TEST_GPU', 'VULKAN_SDK')
$descriptorTestSaved = @{}
foreach ($name in $descriptorTestVariables) { $descriptorTestSaved[$name] = [Environment]::GetEnvironmentVariable($name, 'Process') }
try {
    $env:BIFROST_DESCRIPTOR_TEST_ROOT = $descriptorTestRoot
    $env:BIFROST_DESCRIPTOR_TEST_OUTPUT = $Output
    $env:BIFROST_DESCRIPTOR_TEST_GPU = $Gpu
    $env:VULKAN_SDK = $VulkanSdkDir
    $script = Join-Path $PSScriptRoot 'VerifyDescriptorCache.py'
    $process = Start-Process -FilePath $RenderDoc -ArgumentList "--python `"$script`"" -WindowStyle Hidden -PassThru
    $process.WaitForExit()
    if ($process.ExitCode -ne 0) { throw "RenderDoc regression failed. See $Output/replay.json" }
    $replay = Get-Content -LiteralPath (Join-Path $Output 'replay.json') -Raw | ConvertFrom-Json
    if ($replay.error) { throw $replay.error }
    Add-Type -AssemblyName System.Drawing
    $frames = foreach ($frame in $replay.frames) {
        $bitmap = [Drawing.Bitmap]::new($frame.image)
        try {
            $green = 0
            for ($y = 0; $y -lt $bitmap.Height; $y += 4) {
                for ($x = 0; $x -lt $bitmap.Width; $x += 4) {
                    $pixel = $bitmap.GetPixel($x, $y)
                    if ($pixel.R -lt 10 -and $pixel.G -gt 60 -and $pixel.B -lt 10) { $green++ }
                }
            }
            [pscustomobject]@{ Capture = $frame.capture; GreenSamples = $green; DescriptorUpdates = $frame.descriptorUpdates }
        }
        finally { $bitmap.Dispose() }
    }
    $frames | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $Output 'pixels.json') -Encoding utf8
    if (@($frames | Where-Object GreenSamples -gt 500).Count -ne 1 -or $frames[0].GreenSamples -ne 0 -or $frames[-1].GreenSamples -ne 0) {
        throw 'Expected exactly one green frame surrounded by the original texture.'
    }
    $updates = ($frames | Measure-Object -Property DescriptorUpdates -Sum).Sum
    if ($updates -lt 1 -or $updates -gt 2 -or @($frames | Where-Object DescriptorUpdates -gt 1).Count) {
        throw 'Expected at most two descriptor update calls: temporary texture and restoration. Unchanged frames must not update descriptors.'
    }
    Write-Output "Descriptor cache GPU regression passed: one green frame, original texture restored, $updates descriptor update calls. $Output"
}
finally {
    foreach ($name in $descriptorTestVariables) { [Environment]::SetEnvironmentVariable($name, $descriptorTestSaved[$name], 'Process') }
}
