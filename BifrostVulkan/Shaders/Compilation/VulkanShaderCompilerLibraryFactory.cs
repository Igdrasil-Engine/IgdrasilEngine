using IgdrasilEngine.Engine.Bifrost.Shaders.Compilation;
using IgdrasilEngine.Engine.Bifrost.Forge;
using IgdrasilEngine.Engine.Bifrost.Shaders.Models;

namespace IgdrasilEngine.Engine.Bifrost.Vulkan.Shaders.Compilation;

/// <summary>
/// Creates default Vulkan shader compiler libraries.
/// </summary>
public static class VulkanShaderCompilerLibraryFactory
{
    /// <summary>Creates Forge's runtime Rune/Slang material compiler targeting Vulkan SPIR-V.</summary>
    /// <param name="slangCompilerPath">Explicit executable, or null to use VULKAN_SDK/Bin/slangc.exe then PATH.</param>
    /// <returns>A compiler service reusable across material creations.</returns>
    public static ForgeMaterialCompiler CreateForgeCompiler(string? slangCompilerPath = null)
    {
        if (slangCompilerPath is null)
        {
            var sdk = Environment.GetEnvironmentVariable("VULKAN_SDK");
            var candidate = string.IsNullOrWhiteSpace(sdk) ? null : Path.Combine(sdk, "Bin", "slangc.exe");
            slangCompilerPath = candidate is not null && File.Exists(candidate) ? candidate : "slangc";
        }
        return new ForgeMaterialCompiler(CreateDefault(slangCompilerPath), new ShaderCompilationTarget("Vulkan", ShaderArtifactFormat.SpirV));
    }

    /// <summary>
    /// Creates the default Vulkan compiler library.
    /// </summary>
    /// <returns>The configured compiler library.</returns>
    public static IShaderCompilerLibrary CreateDefault() =>
        CreateDefault("slangc");

    /// <summary>
    /// Creates the default Vulkan compiler library with an explicit Slang compiler path.
    /// </summary>
    /// <param name="slangCompilerPath">The path to the <c>slangc</c> executable.</param>
    /// <returns>The configured compiler library.</returns>
    public static IShaderCompilerLibrary CreateDefault(string slangCompilerPath)
    {
        var slangCompiler = new VulkanSlangShaderCompiler(slangCompilerPath);
        return new ShaderCompilerLibrary(
        [
            slangCompiler,
            new VulkanRuneShaderCompiler(slangCompiler: slangCompiler)
        ]);
    }
}
