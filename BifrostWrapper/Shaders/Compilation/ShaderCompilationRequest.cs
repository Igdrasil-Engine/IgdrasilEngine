using IgdrasilEngine.Engine.Bifrost.Primitives.Shaders;
using IgdrasilEngine.Engine.Bifrost.Shaders.Models;

namespace IgdrasilEngine.Engine.Bifrost.Shaders.Compilation;

/// <summary>
/// Describes a single shader stage compilation request.
/// </summary>
public sealed class ShaderCompilationRequest
{
    /// <summary>
    /// Initializes a new shader compilation request.
    /// </summary>
    /// <param name="target">The backend compilation target.</param>
    /// <param name="stage">The shader stage definition to compile.</param>
    /// <param name="debugName">An optional debug name used in diagnostics.</param>
    public ShaderCompilationRequest(ShaderCompilationTarget target, ShaderStageDefinition stage, string? debugName = null)
    {
        Target = target ?? throw new ArgumentNullException(nameof(target));
        Stage = stage ?? throw new ArgumentNullException(nameof(stage));
        DebugName = debugName;
    }

    /// <summary>
    /// Gets the backend compilation target.
    /// </summary>
    public ShaderCompilationTarget Target { get; }

    /// <summary>
    /// Gets the shader stage to compile.
    /// </summary>
    public ShaderStageDefinition Stage { get; }

    /// <summary>
    /// Gets the optional debug name used in diagnostics.
    /// </summary>
    public string? DebugName { get; }

    /// <summary>Gets additional directories searched for source includes and imported modules.</summary>
    public IReadOnlyList<string> IncludeDirectories { get; init; } = [];

    /// <summary>Lowers Rune Properties using Forge's shared graphics/compute parameter layout.</summary>
    public bool UseForgeParameters { get; init; }

    /// <summary>
    /// Gets the target backend name.
    /// </summary>
    public string BackendName => Target.BackendName;

    /// <summary>
    /// Gets the stage source language.
    /// </summary>
    public ShaderSourceLanguage Language => Stage.Language;

    /// <summary>
    /// Gets the shader entry point.
    /// </summary>
    public string EntryPoint => Stage.EntryPoint;

    /// <summary>
    /// Gets the optional source path.
    /// </summary>
    public string? SourcePath => Stage.SourcePath;

    /// <summary>
    /// Gets the optional inline source code.
    /// </summary>
    public string? SourceCode => Stage.Code;

    /// <summary>
    /// Returns a stable identifier for diagnostics.
    /// </summary>
    /// <returns>The best-effort source identifier.</returns>
    public string GetSourceIdentifier() =>
        !string.IsNullOrWhiteSpace(SourcePath)
            ? SourcePath
            : !string.IsNullOrWhiteSpace(DebugName)
                ? DebugName
                : Stage.Type.ToString();

    /// <summary>
    /// Creates a new request with the same target and debug metadata but a different stage.
    /// </summary>
    /// <param name="stage">The replacement stage.</param>
    /// <returns>The cloned request.</returns>
    public ShaderCompilationRequest WithStage(ShaderStageDefinition stage) =>
        new(Target, stage, DebugName) { IncludeDirectories = IncludeDirectories, UseForgeParameters = UseForgeParameters };
}
