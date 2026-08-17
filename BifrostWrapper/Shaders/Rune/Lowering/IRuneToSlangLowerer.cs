using IgdrasilEngine.Engine.Bifrost.Shaders.Compilation;

namespace IgdrasilEngine.Engine.Bifrost.Shaders.Rune.Lowering;

/// <summary>
/// Lowers a Rune shader stage into a Slang shader stage.
/// </summary>
public interface IRuneToSlangLowerer
{
    /// <summary>
    /// Converts a Rune compilation request into an equivalent Slang stage.
    /// </summary>
    /// <param name="request">The Rune stage compilation request.</param>
    /// <returns>The lowering result containing a Slang stage definition.</returns>
    RuneToSlangLoweringResult Lower(ShaderCompilationRequest request);
}
