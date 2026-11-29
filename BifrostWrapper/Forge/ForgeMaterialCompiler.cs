using IgdrasilEngine.Engine.Bifrost.Enums;
using IgdrasilEngine.Engine.Bifrost.Primitives.Shaders;
using IgdrasilEngine.Engine.Bifrost.Shaders.Compilation;
using IgdrasilEngine.Engine.Bifrost.Shaders.Models;
using IgdrasilEngine.Engine.Bifrost.Shaders.Rune.Syntax;

namespace IgdrasilEngine.Engine.Bifrost.Forge;

/// <summary>Compiles a single graphics pass for Forge's fixed vertex and resource layout.</summary>
/// <param name="library">Compiler registry providing the source language implementations.</param>
/// <param name="target">Backend artifact target compatible with the Forge context.</param>
public sealed class ForgeMaterialCompiler(IShaderCompilerLibrary library, ShaderCompilationTarget target)
{
    private readonly IShaderCompilerLibrary _library = library ?? throw new ArgumentNullException(nameof(library));
    private readonly ShaderCompilationTarget _target = target ?? throw new ArgumentNullException(nameof(target));

    /// <summary>Compiles the selected pass without creating GPU resources. Warnings are delivered with stage context.</summary>
    /// <param name="definition">Shader description with explicitly declared Forge resource bindings.</param>
    /// <param name="passName">Exact pass name, required when the description contains multiple passes.</param>
    /// <param name="warning">Optional compiler diagnostic receiver.</param>
    /// <returns>Compiled stages ready for material creation.</returns>
    /// <exception cref="ArgumentException">The pass selection or stage combination is invalid.</exception>
    /// <exception cref="NotSupportedException">The definition requires a custom layout or unsupported entry point.</exception>
    /// <exception cref="ShaderCompilationException">A stage could not be compiled.</exception>
    public ForgeMaterialDescription Compile(IShaderDefinitionSource definition, string? passName = null, Action<string>? warning = null)
    {
        ArgumentNullException.ThrowIfNull(definition);
        if (definition.Bindings.Count != 0 || definition.Properties.Count != 0)
            throw new NotSupportedException("Forge currently uses fixed matrices/tint and texture bindings. Rune Properties/Bindings require a custom material layout, which Forge does not yet support. Declare Forge bindings in the stage source.");
        var passes = definition.Passes.Where(p => passName is null || p.Name == passName).ToArray();
        if (passes.Length != 1)
            throw new ArgumentException($"Shader '{definition.Name}' must select exactly one pass; found {passes.Length}. Specify an exact pass name.", nameof(passName));
        var pass = passes[0];
        if (pass.Stages.Count != 2 || pass.Stages.Count(s => s.Type == ShaderType.VertexShader) != 1 ||
            pass.Stages.Count(s => s.Type == ShaderType.FragmentShader) != 1)
            throw new ArgumentException("Forge requires exactly one vertex stage and one fragment stage.", nameof(definition));
        if (pass.Stages.Any(s => s.EntryPoint != "main"))
            throw new NotSupportedException("The current Forge bridge requires entry point 'main'.");

        CompiledShaderArtifact CompileStage(ShaderType type)
        {
            var stage = pass.Stages.Single(s => s.Type == type);
            var label = $"{definition.Name ?? "Shader"}/{pass.Name ?? "Pass"}/{type}";
            // Resolve source files here so Rune lowering receives their contents too.
            if (!string.IsNullOrWhiteSpace(stage.SourcePath))
                stage = new ShaderStageDefinition(stage.Type, stage.Language, stage.EntryPoint,
                    Path.GetFullPath(stage.SourcePath), File.ReadAllText(stage.SourcePath));
            if (stage.Language == ShaderSourceLanguage.Rune)
            {
                stage = new ShaderStageDefinition(stage.Type, stage.Language, stage.EntryPoint, null, stage.Code);
                var rune = new RuneShaderDefinition([new ShaderPassDefinition(pass.Name, [stage], pass.RenderState)]);
                stage = new ShaderStageDefinition(stage.Type, stage.Language, stage.EntryPoint, null,
                    rune.ToEditable(definition.Name ?? "ForgeMaterial"));
            }
            try
            {
                var result = _library.Compile(new ShaderCompilationRequest(_target, stage, label));
                foreach (var message in result.Warnings) warning?.Invoke($"{label}: {message}");
                var artifacts = result.Artifacts.Where(a => a.Stage == type).ToArray();
                if (artifacts.Length != 1)
                    throw new ShaderCompilationException($"Expected one {type} artifact, received {artifacts.Length}.");
                return artifacts[0];
            }
            catch (ShaderCompilationException error)
            {
                throw new ShaderCompilationException($"Forge material compilation failed for '{label}': {error.Message}", error);
            }
        }

        var description = ForgeMaterialDescription.FromArtifacts(CompileStage(ShaderType.VertexShader), CompileStage(ShaderType.FragmentShader));
        return pass.RenderState is null ? description : description with { Options = ForgeMaterialOptions.FromRenderState(pass.RenderState) };
    }
}
