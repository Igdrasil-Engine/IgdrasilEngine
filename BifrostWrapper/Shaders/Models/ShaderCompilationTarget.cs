namespace IgdrasilEngine.Engine.Bifrost.Shaders.Models;

/// <summary>
/// Describes how a shader should be compiled for a concrete backend.
/// </summary>
public sealed class ShaderCompilationTarget
{
    /// <summary>
    /// Initializes a new compilation target.
    /// </summary>
    /// <param name="backendName">The target backend name.</param>
    /// <param name="preferredFormat">The preferred output artifact format.</param>
    /// <param name="profile">The optional shader profile.</param>
    /// <param name="optimize">Whether optimization should be enabled.</param>
    /// <param name="emitDebugInformation">Whether debug information should be emitted.</param>
    public ShaderCompilationTarget(
        string backendName,
        ShaderArtifactFormat preferredFormat,
        string? profile = null,
        bool optimize = true,
        bool emitDebugInformation = false)
    {
        BackendName = string.IsNullOrWhiteSpace(backendName)
            ? throw new ArgumentException("Backend name is required.", nameof(backendName))
            : backendName;
        PreferredFormat = preferredFormat;
        Profile = profile;
        Optimize = optimize;
        EmitDebugInformation = emitDebugInformation;
    }

    /// <summary>
    /// Gets the target backend name.
    /// </summary>
    public string BackendName { get; }

    /// <summary>
    /// Gets the preferred output artifact format.
    /// </summary>
    public ShaderArtifactFormat PreferredFormat { get; }

    /// <summary>
    /// Gets the optional shader profile.
    /// </summary>
    public string? Profile { get; }

    /// <summary>
    /// Gets a value indicating whether optimization should be enabled.
    /// </summary>
    public bool Optimize { get; }

    /// <summary>
    /// Gets a value indicating whether debug information should be emitted.
    /// </summary>
    public bool EmitDebugInformation { get; }
}
