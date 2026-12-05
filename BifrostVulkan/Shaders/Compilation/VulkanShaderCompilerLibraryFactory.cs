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
    /// <param name="slangCompilerPath">Explicit executable, or null to search the packaged compiler, VULKAN_SDK and PATH.</param>
    /// <returns>A compiler service reusable across material creations.</returns>
    public static ForgeMaterialCompiler CreateForgeCompiler(string? slangCompilerPath = null)
    {
        return new ForgeMaterialCompiler(CreateDefault(slangCompilerPath ?? "slangc"), new ShaderCompilationTarget("Vulkan", ShaderArtifactFormat.SpirV));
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
            new SpirVShaderCompiler(),
            slangCompiler,
            new VulkanRuneShaderCompiler(slangCompiler: slangCompiler)
        ]);
    }
}
