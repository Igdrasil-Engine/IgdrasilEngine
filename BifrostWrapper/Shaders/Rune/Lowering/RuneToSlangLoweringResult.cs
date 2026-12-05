using IgdrasilEngine.Engine.Bifrost.Primitives.Shaders;

namespace IgdrasilEngine.Engine.Bifrost.Shaders.Rune.Lowering;

/// <summary>
/// Represents the result of lowering a Rune stage into Slang.
/// </summary>
public sealed class RuneToSlangLoweringResult
{
    /// <summary>
    /// Initializes a new lowering result.
    /// </summary>
    /// <param name="stage">The generated Slang stage.</param>
    /// <param name="warnings">Optional lowering warnings.</param>
    public RuneToSlangLoweringResult(ShaderStageDefinition stage, IReadOnlyList<string>? warnings = null)
    {
        Stage = stage ?? throw new ArgumentNullException(nameof(stage));
        Warnings = warnings ?? [];
    }

    /// <summary>
    /// Gets the generated Slang stage.
    /// </summary>
    public ShaderStageDefinition Stage { get; }

    /// <summary>
    /// Gets optional lowering warnings.
    /// </summary>
    public IReadOnlyList<string> Warnings { get; }
}
