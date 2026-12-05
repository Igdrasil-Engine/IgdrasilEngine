using IgdrasilEngine.Engine.Bifrost.Enums;
using IgdrasilEngine.Engine.Bifrost.Shaders.Compilation;
using IgdrasilEngine.Engine.Bifrost.Shaders.Models;

namespace IgdrasilEngine.Engine.Bifrost.Forge;

/// <summary>Shader stages following Forge's matrices/tint and combined-image-sampler binding convention.</summary>
public sealed record ForgeMaterialDescription(ForgeShaderCode Vertex, ForgeShaderCode Fragment, ForgeMaterialOptions? Options = null)
{
    /// <summary>Rune property schema used by these stages.</summary>
    public IReadOnlyList<IgdrasilEngine.Engine.Bifrost.Primitives.Shaders.ShaderPropertyDefinition> Properties { get; init; } = [];
    /// <summary>Requires an unsigned identity texture at binding 13 before drawing.</summary>
    public bool RequiresIdTexture { get; init; }
    /// <summary>Adapts existing compiler artifacts to Forge's current SPIR-V/main-entry-point shader contract.</summary>
    public static ForgeMaterialDescription FromArtifacts(CompiledShaderArtifact vertex, CompiledShaderArtifact fragment)
    {
        ArgumentNullException.ThrowIfNull(vertex); ArgumentNullException.ThrowIfNull(fragment);
        if (vertex.Stage != ShaderType.VertexShader || fragment.Stage != ShaderType.FragmentShader)
            throw new ArgumentException("Expected vertex and fragment shader artifacts in that order.");
        foreach (var artifact in new[] { vertex, fragment })
            if (artifact.Format != ShaderArtifactFormat.SpirV || artifact.EntryPoint != "main")
                throw new NotSupportedException("The current Forge material bridge accepts SPIR-V artifacts with entry point 'main'.");
        return new ForgeMaterialDescription(new ForgeShaderCode("spirv", vertex.Data), new ForgeShaderCode("spirv", fragment.Data));
    }
}
