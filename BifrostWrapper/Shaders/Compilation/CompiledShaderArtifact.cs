using IgdrasilEngine.Engine.Bifrost.Enums;
using IgdrasilEngine.Engine.Bifrost.Shaders.Models;

namespace IgdrasilEngine.Engine.Bifrost.Shaders.Compilation;

/// <summary>
/// Describes a single backend-ready shader artifact produced by a compiler.
/// </summary>
public sealed class CompiledShaderArtifact
{
    /// <summary>
    /// Initializes a new compiled shader artifact.
    /// </summary>
    /// <param name="stage">The shader stage.</param>
    /// <param name="format">The artifact format.</param>
    /// <param name="data">The compiled payload.</param>
    /// <param name="entryPoint">The compiled entry point.</param>
    /// <param name="backendName">The target backend name.</param>
    /// <param name="compilerName">The compiler that produced the artifact.</param>
    /// <param name="profile">The target profile used during compilation.</param>
    public CompiledShaderArtifact(
        ShaderType stage,
        ShaderArtifactFormat format,
        byte[] data,
        string entryPoint,
        string backendName,
        string compilerName,
        string? profile)
    {
        Stage = stage;
        Format = format;
        Data = data ?? throw new ArgumentNullException(nameof(data));
        EntryPoint = string.IsNullOrWhiteSpace(entryPoint) ? "main" : entryPoint;
        BackendName = string.IsNullOrWhiteSpace(backendName)
            ? throw new ArgumentException("Backend name is required.", nameof(backendName))
            : backendName;
        CompilerName = string.IsNullOrWhiteSpace(compilerName)
            ? throw new ArgumentException("Compiler name is required.", nameof(compilerName))
            : compilerName;
        Profile = profile;
    }

    /// <summary>
    /// Gets the shader stage.
    /// </summary>
    public ShaderType Stage { get; }

    /// <summary>
    /// Gets the artifact format.
    /// </summary>
    public ShaderArtifactFormat Format { get; }

    /// <summary>
    /// Gets the compiled payload.
    /// </summary>
    public byte[] Data { get; }

    /// <summary>
    /// Gets the compiled entry point.
    /// </summary>
    public string EntryPoint { get; }

    /// <summary>
    /// Gets the backend name for which the artifact was produced.
    /// </summary>
    public string BackendName { get; }

    /// <summary>
    /// Gets the compiler name that produced the artifact.
    /// </summary>
    public string CompilerName { get; }

    /// <summary>
    /// Gets the target profile used during compilation.
    /// </summary>
    public string? Profile { get; }
}
