namespace IgdrasilEngine.Engine.Bifrost.Shaders.Models;

/// <summary>
/// Describes the authoring language of a shader stage.
/// </summary>
public enum ShaderSourceLanguage
{
    /// <summary>
    /// Bifrost Rune backend-neutral shader source.
    /// </summary>
    Rune,

    /// <summary>
    /// Slang shader source.
    /// </summary>
    Slang,

    /// <summary>
    /// GLSL shader source.
    /// </summary>
    Glsl,

    /// <summary>Precompiled Vulkan SPIR-V carried by the stage definition.</summary>
    SpirV
}
