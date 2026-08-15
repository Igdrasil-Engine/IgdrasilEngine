using IgdrasilEngine.Engine.Bifrost.Shaders.Compilation;

namespace IgdrasilEngine.Engine.Bifrost.Vulkan.Shaders.Compilation;

/// <summary>
/// Creates default Vulkan shader compiler libraries.
/// </summary>
public static class VulkanShaderCompilerLibraryFactory
{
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
