using IgdrasilEngine.Engine.Bifrost.Shaders.Compilation;
using IgdrasilEngine.Engine.Bifrost.Shaders.Models;
using IgdrasilEngine.Engine.Bifrost.Shaders.Rune.Lowering;

namespace IgdrasilEngine.Engine.Bifrost.Vulkan.Shaders.Compilation;

/// <summary>
/// Compiles Rune shader stages for Vulkan by lowering them into Slang and then delegating to the Vulkan Slang compiler.
/// </summary>
public sealed class VulkanRuneShaderCompiler : IShaderCompiler
{
    private readonly IRuneToSlangLowerer _lowerer;
    private readonly VulkanSlangShaderCompiler _slangCompiler;

    /// <summary>
    /// Initializes a new Vulkan Rune compiler.
    /// </summary>
    /// <param name="lowerer">The Rune-to-Slang lowerer.</param>
    /// <param name="slangCompiler">The Vulkan Slang compiler used for the final SPIR-V compilation step.</param>
    public VulkanRuneShaderCompiler(
        IRuneToSlangLowerer? lowerer = null,
        VulkanSlangShaderCompiler? slangCompiler = null)
    {
        _lowerer = lowerer ?? new RuneSemanticToSlangLowerer();
        _slangCompiler = slangCompiler ?? new VulkanSlangShaderCompiler();
    }

    /// <inheritdoc />
    public string Name => "Vulkan Rune";

    /// <inheritdoc />
    public string BackendName => "Vulkan";

    /// <inheritdoc />
    public int Priority => 100;

    /// <inheritdoc />
    public bool CanCompile(ShaderCompilationRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        return request.BackendName.Equals(BackendName, StringComparison.OrdinalIgnoreCase)
               && request.Language == ShaderSourceLanguage.Rune;
    }

    /// <inheritdoc />
    public ShaderCompilationResult Compile(ShaderCompilationRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (!CanCompile(request))
        {
            throw new ShaderCompilationException(
                $"Compiler '{Name}' cannot compile backend '{request.BackendName}' with language '{request.Language}'.");
        }

        var lowering = _lowerer.Lower(request);
        var slangRequest = request.WithStage(lowering.Stage);
        var slangResult = _slangCompiler.Compile(slangRequest);

        var warnings = lowering.Warnings.Count == 0
            ? slangResult.Warnings
            : lowering.Warnings.Concat(slangResult.Warnings).ToArray();

        return new ShaderCompilationResult(Name, request.Target, slangResult.Artifacts, warnings);
    }
}
