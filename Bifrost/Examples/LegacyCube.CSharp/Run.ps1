param(
    [ValidateSet('Auto', 'Intel', 'NVIDIA')][string]$Gpu = 'Auto',
    [ValidateSet('Debug', 'Release')][string]$Configuration = 'Release',
    [switch]$Benchmark,
    [switch]$Capture,
    [switch]$VSync,
    [string]$Mesh = '',
    [ValidateRange(1, 10000)][int]$Objects = 1,
    [switch]$Static,
    [string]$Scene = '',
    [ValidateRange(1, 10000)][int]$SceneMultiplier = 1
)
$ErrorActionPreference = 'Stop'
$legacyExecutable = (Resolve-Path (Join-Path $PSScriptRoot "../../../artifacts/LegacyCube.CSharp/$Configuration/net8.0/LegacyCube.CSharp.exe")).Path
$legacyArguments = @()
if ($Benchmark) { $legacyArguments += '--benchmark' }
if ($Capture) { $legacyArguments += '--capture' }
if ($VSync) { $legacyArguments += '--vsync' }
if ($Scene) {
    if ($Mesh -or $PSBoundParameters.ContainsKey('Objects')) { throw 'Scene cannot be combined with Mesh or Objects.' }
    $legacyArguments += @('--scene', $Scene, '--scene-multiplier', "$SceneMultiplier")
}
else {
    if ($PSBoundParameters.ContainsKey('SceneMultiplier')) { throw 'SceneMultiplier requires Scene.' }
    if ($Mesh) { $legacyArguments += @('--mesh', $Mesh) }
    $legacyArguments += @('--objects', "$Objects")
}
if ($Static) { $legacyArguments += '--static' }
$legacyPreferenceKey = $null
$legacyOriginalValue = $null
$legacyHadPreference = $false
try {
    if ($Gpu -ne 'Auto') {
        # Windows selects the OpenGL adapter before context creation. Scope the preference
        # to this executable and restore its previous value after the child process exits.
        $legacyPreferenceKey = [Microsoft.Win32.Registry]::CurrentUser.CreateSubKey('Software\Microsoft\DirectX\UserGpuPreferences')
        $legacyHadPreference = $legacyPreferenceKey.GetValueNames() -contains $legacyExecutable
        if ($legacyHadPreference) {
            $legacyOriginalValue = $legacyPreferenceKey.GetValue($legacyExecutable)
            $legacyOriginalKind = $legacyPreferenceKey.GetValueKind($legacyExecutable)
        }
        $legacyPreference = if ($Gpu -eq 'NVIDIA') { 'GpuPreference=2;' } else { 'GpuPreference=1;' }
        $legacyPreferenceKey.SetValue($legacyExecutable, $legacyPreference, [Microsoft.Win32.RegistryValueKind]::String)
        $legacyArguments += @('--expect-gpu', $(if ($Gpu -eq 'NVIDIA') { 'RTX 3070' } else { 'Intel' }))
    }
    & $legacyExecutable @legacyArguments
    $legacyExitCode = $LASTEXITCODE
}
finally {
    if ($null -ne $legacyPreferenceKey) {
        if ($legacyHadPreference) { $legacyPreferenceKey.SetValue($legacyExecutable, $legacyOriginalValue, $legacyOriginalKind) }
        else { $legacyPreferenceKey.DeleteValue($legacyExecutable, $false) }
        $legacyPreferenceKey.Dispose()
    }
}
exit $legacyExitCode
