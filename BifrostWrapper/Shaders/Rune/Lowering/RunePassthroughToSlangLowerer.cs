using IgdrasilEngine.Engine.Bifrost.Primitives.Shaders;
using IgdrasilEngine.Engine.Bifrost.Shaders.Compilation;
using IgdrasilEngine.Engine.Bifrost.Shaders.Models;

namespace IgdrasilEngine.Engine.Bifrost.Shaders.Rune.Lowering;

/// <summary>
/// Temporary Rune lowering strategy that treats Rune source as Slang-compatible text.
/// </summary>
public sealed class RunePassthroughToSlangLowerer : IRuneToSlangLowerer
{
    /// <inheritdoc />
    public RuneToSlangLoweringResult Lower(ShaderCompilationRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.Language != ShaderSourceLanguage.Rune)
        {
            throw new ShaderCompilationException(
                $"Rune lowerer expected '{ShaderSourceLanguage.Rune}', but got '{request.Language}'.");
        }

        if (string.IsNullOrWhiteSpace(request.SourceCode) && string.IsNullOrWhiteSpace(request.SourcePath))
        {
            throw new ShaderCompilationException(
                $"Rune stage '{request.GetSourceIdentifier()}' does not provide source code or a valid source path.");
        }

        var slangStage = new ShaderStageDefinition(
            request.Stage.Type,
            ShaderSourceLanguage.Slang,
            request.EntryPoint,
            sourcePath: null,
            code: request.SourceCode);

        var warnings = new[]
        {
            "Rune lowering is currently a passthrough adapter. Provide Slang-compatible source until the dedicated Rune compiler is implemented."
        };

        return new RuneToSlangLoweringResult(slangStage, warnings);
    }
}
