namespace IgdrasilEngine.Engine.Bifrost.Shaders.Models;

/// <summary>
/// Describes the runtime representation produced by a shader compiler.
/// </summary>
public enum ShaderArtifactFormat
{
    /// <summary>
    /// Backend-neutral source text.
    /// </summary>
    SourceText,

    /// <summary>
    /// SPIR-V bytecode.
    /// </summary>
    SpirV,

    /// <summary>
    /// Backend-specific opaque binary payload.
    /// </summary>
    BackendBinary
}
