using IgdrasilEngine.Engine.Bifrost.Primitives.Shaders;
using IgdrasilEngine.Engine.Bifrost.Shaders.Compilation;
using IgdrasilEngine.Engine.Bifrost.Shaders.Models;

namespace IgdrasilEngine.Engine.Bifrost.Vulkan.Shaders.Compilation;

/// <summary>Supplies already compiled Vulkan stages without invoking an external compiler.</summary>
public sealed class SpirVShaderCompiler : IShaderCompiler
{
    /// <inheritdoc />
    public string Name => "Precompiled SPIR-V";
    /// <inheritdoc />
    public string BackendName => "Vulkan";
    /// <inheritdoc />
    public int Priority => 1000;
    /// <inheritdoc />
    public bool CanCompile(ShaderCompilationRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        return request.Language == ShaderSourceLanguage.SpirV
            && request.BackendName.Equals(BackendName, StringComparison.OrdinalIgnoreCase)
            && request.Target.PreferredFormat == ShaderArtifactFormat.SpirV;
    }

    /// <inheritdoc />
    public ShaderCompilationResult Compile(ShaderCompilationRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (!CanCompile(request)) throw new ShaderCompilationException("The compiled shader requires a Vulkan SPIR-V target.");
        var data = request.Stage.SpirV ?? throw new ShaderCompilationException("The compiled stage has no SPIR-V data.");
        ShaderStageDefinition.ValidateSpirV(data);
        var artifact = new CompiledShaderArtifact(request.Stage.Type, ShaderArtifactFormat.SpirV,
            data, request.EntryPoint, BackendName, Name, request.Target.Profile);
        return new ShaderCompilationResult(Name, request.Target, [artifact]);
    }
}
