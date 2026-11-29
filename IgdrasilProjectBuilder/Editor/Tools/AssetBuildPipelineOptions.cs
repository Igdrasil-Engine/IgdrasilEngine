namespace IgdrasilEngine.Editor.Tools;

public sealed class AssetBuildPipelineOptions
{
    public bool CompileShaders { get; init; }
    public bool PackCode { get; init; }
    /// <summary>Optional headless Vulkan precompiler. This is independent of legacy OpenGL CompileShaders.</summary>
    public IgdrasilEngine.Engine.Bifrost.Shaders.Compilation.IShaderCompilerLibrary? VulkanShaderCompiler { get; init; }
}
