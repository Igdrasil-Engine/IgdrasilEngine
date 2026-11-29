using System.Text;
using System.Text.RegularExpressions;
using IgdrasilEngine.Engine.Bifrost.Primitives.Shaders;
using IgdrasilEngine.Engine.Bifrost.Shaders.Compilation;
using IgdrasilEngine.Engine.Bifrost.Shaders.Models;
using IgdrasilEngine.Engine.Bifrost.Shaders.Rune.Syntax;

namespace IgdrasilEngine.Engine.Bifrost.Shaders.Rune.Lowering;

/// <summary>
/// Lowers full Rune shader definitions into Slang stage source with generated declarations for properties and bindings.
/// </summary>
public sealed class RuneSemanticToSlangLowerer : IRuneToSlangLowerer
{
    private readonly IRuneToSlangLowerer _fallbackLowerer;

    /// <summary>
    /// Initializes a new semantic Rune lowerer.
    /// </summary>
    /// <param name="fallbackLowerer">The fallback lowerer used when the input is not a full Rune shader definition.</param>
    public RuneSemanticToSlangLowerer(IRuneToSlangLowerer? fallbackLowerer = null)
    {
        _fallbackLowerer = fallbackLowerer ?? new RunePassthroughToSlangLowerer();
    }

    /// <inheritdoc />
    public RuneToSlangLoweringResult Lower(ShaderCompilationRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.Language != ShaderSourceLanguage.Rune)
        {
            throw new ShaderCompilationException(
                $"Rune lowerer expected '{ShaderSourceLanguage.Rune}', but got '{request.Language}'.");
        }

        if (string.IsNullOrWhiteSpace(request.SourceCode))
            return _fallbackLowerer.Lower(request);

        if (!TryParseDefinition(request, out var definition) || definition == null)
            return _fallbackLowerer.Lower(request);

        var pass = SelectPass(definition, request);
        var stage = pass.Stages.FirstOrDefault(item => item.Type == request.Stage.Type);
        if (stage == null)
        {
            throw new ShaderCompilationException(
                $"Rune shader '{definition.Name ?? request.GetSourceIdentifier()}' does not contain stage '{request.Stage.Type}'.");
        }

        var sourceBuilder = new StringBuilder();
        var warnings = new List<string>();

        sourceBuilder.AppendLine("// Generated from Rune shader definition.");
        sourceBuilder.AppendLine("// Semantic lowering stage: Rune -> Slang preamble injection.");
        sourceBuilder.AppendLine();

        if (pass.RenderState?.UsesDepthTexture == true && stage.Type == IgdrasilEngine.Engine.Bifrost.Enums.ShaderType.FragmentShader)
        {
            sourceBuilder.AppendLine("[[vk::binding(2, 0)]] Sampler2D RuneDepth;");
            sourceBuilder.AppendLine("float RuneSampleDepth(float2 uv) { return RuneDepth.SampleLevel(uv, 0).r; }");
        }

        AppendPropertyBindings(sourceBuilder, definition, stage, warnings);
        AppendEngineBindings(sourceBuilder, definition, stage, warnings);

        if (sourceBuilder.Length > 0 && sourceBuilder[^1] != '\n')
            sourceBuilder.AppendLine();

        sourceBuilder.AppendLine(stage.Code ?? string.Empty);

        var loweredStage = new ShaderStageDefinition(
            stage.Type,
            ShaderSourceLanguage.Slang,
            request.EntryPoint,
            sourcePath: null,
            code: sourceBuilder.ToString());

        return new RuneToSlangLoweringResult(loweredStage, warnings);
    }

    private static bool TryParseDefinition(ShaderCompilationRequest request, out RuneShaderDefinition? definition)
    {
        try
        {
            definition = RuneShaderDefinition.Parse(request.SourceCode!, request.SourcePath);
            return true;
        }
        catch (FormatException)
        {
            definition = null;
            return false;
        }
    }

    private static ShaderPassDefinition SelectPass(RuneShaderDefinition definition, ShaderCompilationRequest request)
    {
        if (!string.IsNullOrWhiteSpace(request.DebugName))
        {
            var passByName = definition.Passes.FirstOrDefault(pass =>
                request.DebugName.Contains(pass.Name ?? string.Empty, StringComparison.OrdinalIgnoreCase));
            if (passByName != null)
                return passByName;
        }

        return definition.Passes[0];
    }

    private static void AppendPropertyBindings(
        StringBuilder builder,
        RuneShaderDefinition definition,
        ShaderStageDefinition stage,
        ICollection<string> warnings)
    {
        var propertyBindings = definition.Bindings
            .Where(binding => binding.SourceKind == ShaderBindingSourceKind.Property)
            .ToArray();

        if (propertyBindings.Length == 0)
            return;

        var scalarBindings = new List<(ShaderPropertyDefinition Property, ShaderBindingDefinition Binding)>();
        var textureBindings = new List<(ShaderPropertyDefinition Property, ShaderBindingDefinition Binding)>();

        foreach (var binding in propertyBindings)
        {
            var property = definition.Properties.FirstOrDefault(candidate =>
                string.Equals(candidate.Name, binding.SourceName, StringComparison.Ordinal));
            if (property == null)
            {
                warnings.Add($"Property binding '{binding.SourceName} -> {binding.TargetName}' has no matching property definition.");
                continue;
            }

            if (HasExistingDeclaration(stage.Code, binding.TargetName))
            {
                warnings.Add($"Skipped generated declaration for '{binding.TargetName}' because the stage already declares a symbol with that name.");
                continue;
            }

            if (property.Type == ShaderPropertyType.Texture2D)
                textureBindings.Add((property, binding));
            else
                scalarBindings.Add((property, binding));
        }

        if (scalarBindings.Count > 0)
        {
            builder.AppendLine("cbuffer RuneMaterialParameters");
            builder.AppendLine("{");
            foreach (var (property, binding) in scalarBindings)
                builder.Append("    ").Append(MapPropertyType(property.Type)).Append(' ').Append(binding.TargetName).AppendLine(";");
            builder.AppendLine("}");
            builder.AppendLine();
        }

        foreach (var (_, binding) in textureBindings)
        {
            builder.Append("Texture2D ").Append(binding.TargetName).AppendLine(";");
            builder.Append("SamplerState ").Append(binding.TargetName).AppendLine("Sampler;");
        }

        if (textureBindings.Count > 0)
            builder.AppendLine();
    }

    private static void AppendEngineBindings(
        StringBuilder builder,
        RuneShaderDefinition definition,
        ShaderStageDefinition stage,
        ICollection<string> warnings)
    {
        var engineBindings = definition.Bindings
            .Where(binding => binding.SourceKind == ShaderBindingSourceKind.Engine)
            .ToArray();

        if (engineBindings.Length == 0)
            return;

        var declaredAny = false;
        builder.AppendLine("cbuffer RuneEngineParameters");
        builder.AppendLine("{");
        foreach (var binding in engineBindings)
        {
            if (HasExistingDeclaration(stage.Code, binding.TargetName))
            {
                warnings.Add($"Skipped generated engine declaration for '{binding.TargetName}' because the stage already declares a symbol with that name.");
                continue;
            }

            if (!TryMapEngineBinding(binding.SourceName, out var slangType))
            {
                warnings.Add($"Engine binding '{binding.SourceName}' is not mapped yet and was omitted from generated Slang declarations.");
                continue;
            }

            builder.Append("    ").Append(slangType).Append(' ').Append(binding.TargetName).AppendLine(";");
            declaredAny = true;
        }
        builder.AppendLine("}");
        builder.AppendLine();

        if (!declaredAny)
        {
            builder.AppendLine("// Rune engine bindings were present, but none could be lowered into typed Slang declarations yet.");
            builder.AppendLine();
        }
    }

    private static string MapPropertyType(ShaderPropertyType type) => type switch
    {
        ShaderPropertyType.Float => "float",
        ShaderPropertyType.Double => "double",
        ShaderPropertyType.Int => "int",
        ShaderPropertyType.UInt => "uint",
        ShaderPropertyType.Bool => "bool",
        ShaderPropertyType.Vector2 => "float2",
        ShaderPropertyType.Vector3 => "float3",
        ShaderPropertyType.Vector4 => "float4",
        ShaderPropertyType.String => "int",
        _ => throw new ShaderCompilationException($"Property type '{type}' cannot be mapped into a Slang parameter.")
    };

    private static bool TryMapEngineBinding(string sourceName, out string slangType)
    {
        switch (sourceName.Trim().ToLowerInvariant())
        {
            case "objecttoworld":
            case "worldtoobject":
            case "worldtoview":
            case "viewtoworld":
            case "viewtoscreen":
            case "screentoview":
                slangType = "float4x4";
                return true;
            case "screensize":
                slangType = "int2";
                return true;
            default:
                slangType = string.Empty;
                return false;
        }
    }

    private static bool HasExistingDeclaration(string? code, string identifier)
    {
        if (string.IsNullOrWhiteSpace(code))
            return false;

        var pattern = $@"(^|\n)\s*[\w<>\[\]]+\s+{Regex.Escape(identifier)}(\s*[:;=,\)])";
        return Regex.IsMatch(code, pattern, RegexOptions.Multiline | RegexOptions.CultureInvariant);
    }
}
