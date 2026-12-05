param(
    [string]$MSBuildPath = 'D:\VisualStudio\Tools\MSBuild\Current\Bin\MSBuild.exe',
    [string]$VulkanSdkDir = 'D:\VulkanSDK\1.4.357.0',
    [string]$NuGetSource = '',
    [ValidateSet('Debug', 'Release')][string]$Configuration = 'Debug'
)
$ErrorActionPreference = 'Stop'
$forgeRepository = (Resolve-Path (Join-Path $PSScriptRoot '../../..')).Path
$forgeArtifactRoot = if ($Configuration -eq 'Release') { 'artifacts/BifrostForgeBenchmark' } else { 'artifacts/BifrostFrames' }
$forgeNativeOutput = Join-Path $forgeRepository "$forgeArtifactRoot/bin/"
& $MSBuildPath (Join-Path $forgeRepository 'Bifrost/Bifrost.vcxproj') /t:Build "/p:Configuration=$Configuration" /p:Platform=x64 "/p:VulkanSdkDir=$VulkanSdkDir" "/p:OutDir=$forgeNativeOutput" "/p:IntDir=$forgeRepository/$forgeArtifactRoot/obj/" /verbosity:minimal /nologo
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
$forgeManagedProject = Join-Path $PSScriptRoot 'BifrostForgeCube.CSharp.csproj'
$forgeRestoreOptions = @()
if ($NuGetSource) {
    dotnet restore $forgeManagedProject --source $NuGetSource --ignore-failed-sources
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
    $forgeRestoreOptions = @('--no-restore')
}
dotnet build $forgeManagedProject --configuration $Configuration @forgeRestoreOptions "/p:VulkanSdkDir=$VulkanSdkDir" "/p:NativeBifrostPath=$forgeNativeOutput/Bifrost.dll"
exit $LASTEXITCODE
