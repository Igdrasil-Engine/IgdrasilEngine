using IgdrasilEngine.Engine.Bifrost.Primitives.Shaders;
using IgdrasilEngine.Engine.Bifrost.Shaders.Compilation;
using IgdrasilEngine.Engine.Bifrost.Shaders.Models;
using IgdrasilEngine.Engine.Bifrost.Shaders.Rune.Syntax;

namespace IgdrasilEngine.Editor.Tools;

/// <summary>Compiles all passes and stages of a Rune shader asset without creating a graphics context.</summary>
public static class VulkanShaderAssetPrecompiler
{
    /// <summary>Replaces editable shader stages with serializable Vulkan SPIR-V stages.</summary>
    /// <param name="path">Rune shader definition path. Relative stage paths are resolved from this file.</param>
    /// <param name="compiler">Host shader compiler library.</param>
    /// <returns>A compiled shader definition with its name, passes and binding metadata preserved.</returns>
    public static SpirVShaderDefinition Compile(string path, IShaderCompilerLibrary compiler)
    {
        ArgumentNullException.ThrowIfNull(compiler);
        var definition = new RuneShaderDefinition(path);
        var target = new ShaderCompilationTarget("Vulkan", ShaderArtifactFormat.SpirV);
        var passes = new List<ShaderPassDefinition>();
        foreach (var pass in definition.Passes)
        {
            var stages = new List<ShaderStageDefinition>();
            foreach (var stage in pass.Stages)
            {
                var label = $"{path}/{pass.Name}/{stage.Type}";
                try
                {
                    var source = stage;
                    if (!string.IsNullOrWhiteSpace(stage.SourcePath))
                        source = new ShaderStageDefinition(stage.Type, stage.Language, stage.EntryPoint,
                            stage.SourcePath, File.ReadAllText(stage.SourcePath));
                    if (stage.Language == ShaderSourceLanguage.Rune)
                    {
                        var wrapped = new RuneShaderDefinition(definition.Name, definition.Properties,
                            definition.Bindings, [new ShaderPassDefinition(pass.Name, [source], pass.RenderState,pass.Execution)],definition.RenderTargets);
                        source = new ShaderStageDefinition(stage.Type, stage.Language, stage.EntryPoint, null, wrapped.ToEditable(definition.Name ?? Path.GetFileNameWithoutExtension(path)));
                    }
                    var directories = new List<string> { Path.GetDirectoryName(Path.GetFullPath(path))! };
                    if (!string.IsNullOrWhiteSpace(stage.SourcePath))
                        directories.Insert(0, Path.GetDirectoryName(Path.GetFullPath(stage.SourcePath))!);
                    var result = compiler.Compile(new ShaderCompilationRequest(target, source, label)
                    {
                        IncludeDirectories = directories.Distinct().ToArray(), UseForgeParameters = true
                    });
                    var artifact = result.Artifacts.Single(item => item.Stage == stage.Type && item.Format == ShaderArtifactFormat.SpirV);
                    stages.Add(ShaderStageDefinition.FromSpirV(stage.Type, artifact.Data, artifact.EntryPoint));
                }
                catch (Exception error)
                {
                    throw new ShaderCompilationException($"Vulkan asset precompilation failed for '{label}': {error.Message}", error);
                }
            }
            passes.Add(new ShaderPassDefinition(pass.Name, stages, pass.RenderState,pass.Execution));
        }
        return new SpirVShaderDefinition(definition.Name, definition.Properties, definition.Bindings, passes,definition.RenderTargets);
    }
}
