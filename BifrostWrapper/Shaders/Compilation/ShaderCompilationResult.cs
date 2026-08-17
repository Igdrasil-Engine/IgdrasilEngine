using IgdrasilEngine.Engine.Bifrost.Shaders.Models;

namespace IgdrasilEngine.Engine.Bifrost.Shaders.Compilation;

/// <summary>
/// Represents the result of a shader compilation request.
/// </summary>
public sealed class ShaderCompilationResult
{
    /// <summary>
    /// Initializes a new compilation result.
    /// </summary>
    /// <param name="compilerName">The compiler that produced the result.</param>
    /// <param name="target">The compilation target.</param>
    /// <param name="artifacts">The produced artifacts.</param>
    /// <param name="warnings">Optional compiler warnings.</param>
    public ShaderCompilationResult(
        string compilerName,
        ShaderCompilationTarget target,
        IReadOnlyList<CompiledShaderArtifact> artifacts,
        IReadOnlyList<string>? warnings = null)
    {
        CompilerName = string.IsNullOrWhiteSpace(compilerName)
            ? throw new ArgumentException("Compiler name is required.", nameof(compilerName))
            : compilerName;
        Target = target ?? throw new ArgumentNullException(nameof(target));
        Artifacts = artifacts ?? throw new ArgumentNullException(nameof(artifacts));
        Warnings = warnings ?? [];
    }

    /// <summary>
    /// Gets the compiler name that produced the result.
    /// </summary>
    public string CompilerName { get; }

    /// <summary>
    /// Gets the compilation target.
    /// </summary>
    public ShaderCompilationTarget Target { get; }

    /// <summary>
    /// Gets the produced artifacts.
    /// </summary>
    public IReadOnlyList<CompiledShaderArtifact> Artifacts { get; }

    /// <summary>
    /// Gets optional compiler warnings.
    /// </summary>
    public IReadOnlyList<string> Warnings { get; }
}
