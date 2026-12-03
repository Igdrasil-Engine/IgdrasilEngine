using System.Text;
using System.Text.RegularExpressions;
using IgdrasilEngine.Engine.Bifrost.Enums;
using IgdrasilEngine.Engine.Bifrost.Primitives.Shaders;
using IgdrasilEngine.Engine.Bifrost.Shaders.Models;

namespace IgdrasilEngine.Engine.Bifrost.Shaders.Rune.Syntax;

/// <summary>
/// Represents a Rune shader definition using the legacy Igdrasil shader DSL syntax.
/// </summary>
public partial class RuneShaderDefinition : IEquatable<RuneShaderDefinition>, IShaderDefinitionSource
{
    private readonly List<ShaderPropertyDefinition> _properties;
    private readonly List<ShaderBindingDefinition> _bindings;
    private readonly List<ShaderPassDefinition> _passes;
    private readonly List<ShaderRenderTargetDefinition> _renderTargets;

    /// <summary>
    /// Initializes a new Rune shader definition from passes only.
    /// </summary>
    /// <param name="passes">The shader passes.</param>
    public RuneShaderDefinition(IEnumerable<ShaderPassDefinition> passes)
        : this(null, [], [], passes)
    {
    }

    /// <summary>
    /// Initializes a new Rune shader definition.
    /// </summary>
    /// <param name="name">The optional shader name.</param>
    /// <param name="properties">The shader properties.</param>
    /// <param name="bindings">The shader bindings.</param>
    /// <param name="passes">The shader passes.</param>
    public RuneShaderDefinition(
        string? name,
        IEnumerable<ShaderPropertyDefinition> properties,
        IEnumerable<ShaderBindingDefinition> bindings,
        IEnumerable<ShaderPassDefinition> passes)
        : this(name, properties, bindings, passes, []) { }

    /// <summary>Creates a Rune shader with named render targets.</summary>
    /// <param name="name">Shader name.</param>
    /// <param name="properties">Properties.</param>
    /// <param name="bindings">Bindings.</param>
    /// <param name="passes">Passes in declaration order.</param>
    /// <param name="renderTargets">Named render targets.</param>
    public RuneShaderDefinition(string? name, IEnumerable<ShaderPropertyDefinition> properties,
        IEnumerable<ShaderBindingDefinition> bindings, IEnumerable<ShaderPassDefinition> passes, IEnumerable<ShaderRenderTargetDefinition> renderTargets)
    {
        Name = name;
        _properties = properties.ToList();
        _bindings = bindings.ToList();
        _passes = passes.ToList();
        _renderTargets = renderTargets.ToList();
    }

    /// <summary>
    /// Initializes a Rune shader definition by reading a shader file.
    /// </summary>
    /// <param name="path">The Rune shader file path.</param>
    public RuneShaderDefinition(string path)
    {
        var parsed = Parse(File.ReadAllText(path), path);
        Name = parsed.Name ?? GuessShaderNameFromPath(path);
        _properties = parsed._properties;
        _bindings = parsed._bindings;
        _passes = parsed._passes;
        _renderTargets = parsed._renderTargets;
    }

    /// <summary>
    /// Gets the shader name.
    /// </summary>
    public string? Name { get; }

    /// <inheritdoc />
    public IReadOnlyList<ShaderPropertyDefinition> Properties => _properties;

    /// <inheritdoc />
    public IReadOnlyList<ShaderBindingDefinition> Bindings => _bindings;

    /// <inheritdoc />
    public IReadOnlyList<ShaderPassDefinition> Passes => _passes;
    /// <inheritdoc />
    public IReadOnlyList<ShaderRenderTargetDefinition> RenderTargets => _renderTargets.AsReadOnly();

    /// <inheritdoc />
    public IReadOnlyList<ShaderScript> Scripts => _passes.Count == 0 ? [] : _passes[0].ToScripts();

    /// <summary>
    /// Parses Rune shader text.
    /// </summary>
    /// <param name="text">The text to parse.</param>
    /// <param name="sourcePath">The optional source path used for relative includes.</param>
    /// <returns>The parsed Rune shader definition.</returns>
    public static RuneShaderDefinition Parse(string text, string? sourcePath = null)
    {
        var lines = text.Replace("\r\n", "\n", StringComparison.Ordinal).Split('\n');
        var index = 0;
        var header = ReadNextContentLine(lines, ref index);
        var shaderMatch = ShaderRegex().Match(header);
        if (!shaderMatch.Success)
            throw new FormatException("Rune shader definition must start with `Shader \"Name\"`.");

        ExpectLine(ReadNextContentLine(lines, ref index), "{");
        var properties = new List<ShaderPropertyDefinition>();
        var bindings = new List<ShaderBindingDefinition>();
        var passes = new List<ShaderPassDefinition>();
        var targets = new List<ShaderRenderTargetDefinition>();
        var baseDirectory = sourcePath == null
            ? Environment.CurrentDirectory
            : Path.GetDirectoryName(Path.GetFullPath(sourcePath)) ?? Environment.CurrentDirectory;

        while (TryReadNextContentLine(lines, ref index, out var line) && line != "}")
        {
            switch (line)
            {
                case "Properties":
                    ParseProperties(lines, ref index, properties);
                    continue;
                case "Bindings":
                    ParseBindings(lines, ref index, bindings);
                    continue;
            }

            if (line.StartsWith("RenderTarget", StringComparison.Ordinal) && line.Length > "RenderTarget".Length && char.IsWhiteSpace(line["RenderTarget".Length]))
            { targets.Add(ParseTarget(lines,ref index,line)); continue; }
            if (!line.StartsWith("Pass", StringComparison.Ordinal))
                throw new FormatException($"Unexpected Rune shader section `{line}`.");

            passes.Add(ParsePass(lines, ref index, line, baseDirectory));
        }

        if (passes.Count == 0)
            throw new FormatException("Rune shader definition must contain at least one pass.");

        return new RuneShaderDefinition(shaderMatch.Groups["name"].Value, properties, bindings, passes, targets);
    }

    /// <summary>
    /// Saves the Rune shader definition to disk.
    /// </summary>
    /// <param name="path">The target file path.</param>
    public void Save(string path) => File.WriteAllText(path, ToEditable(Name ?? GuessShaderNameFromPath(path)));

    /// <summary>
    /// Converts the definition into editable Rune text.
    /// </summary>
    /// <param name="shaderName">The shader name to emit.</param>
    /// <returns>The editable Rune source.</returns>
    public string ToEditable(string shaderName)
    {
        var builder = new StringBuilder();
        builder.Append("Shader ").Append('"').Append(shaderName).AppendLine("\"");
        builder.AppendLine("{");

        if (_properties.Count > 0)
        {
            builder.AppendLine("    Properties");
            builder.AppendLine("    {");
            foreach (var property in _properties)
            {
                builder.Append("        ").Append(property.Type).Append(' ').Append(property.Name);
                if (!string.IsNullOrWhiteSpace(property.DisplayName))
                    builder.Append(' ').Append('"').Append(property.DisplayName).Append('"');
                builder.Append(" = ").AppendLine(property.DefaultValue);
            }

            builder.AppendLine("    }");
            builder.AppendLine();
        }

        if (_bindings.Count > 0)
        {
            builder.AppendLine("    Bindings");
            builder.AppendLine("    {");
            foreach (var binding in _bindings)
            {
                builder.Append("        ")
                    .Append(binding.SourceKind)
                    .Append(' ')
                    .Append(binding.SourceName)
                    .Append(" -> ")
                    .Append(binding.TargetName);
                if (binding.Transpose)
                    builder.Append(" transpose");
                builder.AppendLine();
            }

            builder.AppendLine("    }");
            builder.AppendLine();
        }

        foreach (var target in _renderTargets) WriteTarget(builder,target);
        foreach (var pass in _passes)
        {
            builder.Append("    Pass");
            if (!string.IsNullOrWhiteSpace(pass.Name))
                builder.Append(' ').Append('"').Append(pass.Name).Append('"');
            builder.AppendLine();
            builder.AppendLine("    {");
            if (pass.RenderState is not null) WriteRenderState(builder, pass.RenderState);
            if (pass.Execution is not null) WriteExecution(builder,pass.Execution);
            foreach (var stage in pass.Stages)
            {
                builder.Append("        ").Append(ToStageName(stage.Type)).Append(" = ");
                if (!string.IsNullOrWhiteSpace(stage.SourcePath))
                {
                    builder.Append('"').Append(stage.SourcePath).AppendLine("\"");
                    continue;
                }

                builder.AppendLine("\"\"\"");
                var stageLines = (stage.Code ?? string.Empty).Replace("\r\n", "\n", StringComparison.Ordinal).Split('\n');
                foreach (var line in stageLines)
                    builder.Append("        ").AppendLine(line);
                builder.AppendLine("        \"\"\"");
            }

            builder.AppendLine("    }");
        }

        builder.AppendLine("}");
        return builder.ToString();
    }

    /// <inheritdoc />
    public override string ToString() => ToEditable(Name ?? "Unnamed");

    /// <inheritdoc />
    public bool Equals(RuneShaderDefinition? other)
    {
        if (other is null)
            return false;

        if (!string.Equals(Name, other.Name, StringComparison.Ordinal))
            return false;

        if (!_properties.SequenceEqual(other._properties))
            return false;

        if (!_bindings.SequenceEqual(other._bindings))
            return false;
        if (!_renderTargets.SequenceEqual(other._renderTargets)) return false;

        if (_passes.Count != other._passes.Count)
            return false;

        for (var i = 0; i < _passes.Count; i++)
        {
            var leftPass = _passes[i];
            var rightPass = other._passes[i];
            if (!string.Equals(leftPass.Name, rightPass.Name, StringComparison.Ordinal))
                return false;
            if (leftPass.RenderState != rightPass.RenderState) return false;
            if (leftPass.Execution != rightPass.Execution) return false;

            if (leftPass.Stages.Count != rightPass.Stages.Count)
                return false;

            for (var stageIndex = 0; stageIndex < leftPass.Stages.Count; stageIndex++)
            {
                var leftStage = leftPass.Stages[stageIndex];
                var rightStage = rightPass.Stages[stageIndex];
                if (leftStage.Type != rightStage.Type
                    || leftStage.Language != rightStage.Language
                    || !string.Equals(leftStage.EntryPoint, rightStage.EntryPoint, StringComparison.Ordinal)
                    || !string.Equals(leftStage.SourcePath, rightStage.SourcePath, StringComparison.Ordinal)
                    || !string.Equals(NormalizeCode(leftStage.Code), NormalizeCode(rightStage.Code), StringComparison.Ordinal))
                {
                    return false;
                }
            }
        }

        return true;
    }

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is RuneShaderDefinition other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Name);
        foreach (var property in _properties) hash.Add(property);
        foreach (var binding in _bindings) hash.Add(binding);
        foreach (var target in _renderTargets) hash.Add(target);
        foreach (var pass in _passes)
        {
            hash.Add(pass.Name);
            hash.Add(pass.RenderState);
            hash.Add(pass.Execution);
            foreach (var stage in pass.Stages)
            {
                hash.Add((int)stage.Type);
                hash.Add((int)stage.Language);
                hash.Add(stage.EntryPoint);
                hash.Add(stage.SourcePath);
                hash.Add(NormalizeCode(stage.Code));
            }
        }

        return hash.ToHashCode();
    }

    private static void ParseProperties(string[] lines, ref int index, ICollection<ShaderPropertyDefinition> properties)
    {
        ExpectLine(ReadNextContentLine(lines, ref index), "{");
        while (TryReadNextContentLine(lines, ref index, out var line) && line != "}")
        {
            var match = ShaderPropertyRegex().Match(line);
            if (!match.Success)
                throw new FormatException($"Invalid Rune property declaration `{line}`.");

            properties.Add(new ShaderPropertyDefinition(
                ShaderPropertyDefinition.ParseType(match.Groups["type"].Value),
                match.Groups["name"].Value,
                match.Groups["value"].Value.Trim(),
                match.Groups["display"].Success ? match.Groups["display"].Value : null));
        }
    }

    private static void ParseBindings(string[] lines, ref int index, ICollection<ShaderBindingDefinition> bindings)
    {
        ExpectLine(ReadNextContentLine(lines, ref index), "{");
        while (TryReadNextContentLine(lines, ref index, out var line) && line != "}")
        {
            var match = ShaderBindingRegex().Match(line);
            if (!match.Success)
                throw new FormatException($"Invalid Rune binding declaration `{line}`.");

            bindings.Add(new ShaderBindingDefinition(
                Enum.Parse<ShaderBindingSourceKind>(match.Groups["kind"].Value, true),
                match.Groups["source"].Value,
                match.Groups["target"].Value,
                match.Groups["flags"].Success && match.Groups["flags"].Value.Contains("transpose", StringComparison.OrdinalIgnoreCase)));
        }
    }

    private static ShaderPassDefinition ParsePass(string[] lines, ref int index, string header, string baseDirectory)
    {
        var passMatch = PassRegex().Match(header);
        if (!passMatch.Success)
            throw new FormatException($"Invalid Rune pass header `{header}`.");

        ExpectLine(ReadNextContentLine(lines, ref index), "{");
        var stages = new List<ShaderStageDefinition>();
        ShaderRenderState? renderState = null;
        ShaderPassExecution? execution = null;
        var drawDeclared = false;
        while (TryReadNextContentLine(lines, ref index, out var line) && line != "}")
        {
            if (TryParseExecution(line,execution ?? new ShaderPassExecution(),out var parsedExecution))
            { execution = parsedExecution; drawDeclared |= StateTokens(line)[0] == "Draw"; continue; }
            var stageMatch = StageRegex().Match(line);
            if (!stageMatch.Success)
            {
                renderState = ParseRenderState(lines, ref index, line, renderState ?? new ShaderRenderState());
                continue;
            }

            var stageType = ParseStageType(stageMatch.Groups["stage"].Value);
            var value = stageMatch.Groups["value"].Value.Trim();
            if (value == "\"\"\"")
            {
                stages.Add(new ShaderStageDefinition(
                    stageType,
                    ShaderSourceLanguage.Rune,
                    "main",
                    null,
                    ReadMultilineStage(lines, ref index)));
                continue;
            }

            var sourcePath = UnwrapQuotedString(value);
            var fullPath = Path.GetFullPath(Path.Combine(baseDirectory, sourcePath));
            stages.Add(new ShaderStageDefinition(stageType, ShaderSourceLanguage.Rune, "main",
                fullPath, File.Exists(fullPath) ? File.ReadAllText(fullPath) : null));
        }

        if (!drawDeclared && stages.Count == 1 && stages[0].Type == ShaderType.ComputeShader && execution is not null)
            execution = execution with { Draw = ShaderPassDrawMode.Compute };
        if (execution?.Draw == ShaderPassDrawMode.Fullscreen && stages.All(stage => stage.Type != ShaderType.VertexShader))
            stages.Insert(0,new ShaderStageDefinition(ShaderType.VertexShader,null,FullscreenVertex));
        return new ShaderPassDefinition(passMatch.Groups["name"].Success ? passMatch.Groups["name"].Value : null, stages, renderState,execution);
    }

    private static string ReadMultilineStage(string[] lines, ref int index)
    {
        var builder = new StringBuilder();
        while (index < lines.Length)
        {
            var line = lines[index++];
            if (line.Trim() == "\"\"\"")
                break;

            var trimmed = line.StartsWith("        ", StringComparison.Ordinal) ? line[8..] : line.TrimStart();
            builder.AppendLine(trimmed);
        }

        return builder.ToString().TrimEnd();
    }

    private static ShaderType ParseStageType(string stage) => stage.Trim().ToLowerInvariant() switch
    {
        "vertex" => ShaderType.VertexShader,
        "fragment" => ShaderType.FragmentShader,
        "geometry" => ShaderType.GeometryShader,
        "compute" => ShaderType.ComputeShader,
        _ => throw new FormatException($"Unsupported Rune shader stage `{stage}`.")
    };

    private static string ToStageName(ShaderType type) => type switch
    {
        ShaderType.VertexShader => "Vertex",
        ShaderType.FragmentShader => "Fragment",
        ShaderType.GeometryShader => "Geometry",
        ShaderType.ComputeShader => "Compute",
        _ => type.ToString().Replace("Shader", string.Empty, StringComparison.Ordinal)
    };

    private static string GuessShaderNameFromPath(string path)
    {
        var fileName = Path.GetFileName(path);
        return fileName.EndsWith(".shader", StringComparison.OrdinalIgnoreCase)
            ? Path.GetFileNameWithoutExtension(fileName)
            : Path.GetFileNameWithoutExtension(fileName);
    }

    private static string ReadNextContentLine(string[] lines, ref int index) =>
        !TryReadNextContentLine(lines, ref index, out var line)
            ? throw new FormatException("Unexpected end of Rune shader definition.")
            : line;

    private static bool TryReadNextContentLine(string[] lines, ref int index, out string line)
    {
        while (index < lines.Length)
        {
            var raw = lines[index++];
            var commentIndex = raw.IndexOf("//", StringComparison.Ordinal);
            if (commentIndex >= 0)
                raw = raw[..commentIndex];

            raw = raw.Trim();
            if (string.IsNullOrWhiteSpace(raw))
                continue;

            line = raw;
            return true;
        }

        line = string.Empty;
        return false;
    }

    private static void ExpectLine(string actual, string expected)
    {
        if (!string.Equals(actual, expected, StringComparison.Ordinal))
            throw new FormatException($"Expected `{expected}`, got `{actual}`.");
    }

    private static string UnwrapQuotedString(string text)
    {
        text = text.Trim();
        if (text is ['"', _, ..] && text[^1] == '"')
            return text[1..^1];

        throw new FormatException($"Expected quoted string, got `{text}`.");
    }

    private static string NormalizeCode(string? code) =>
        (code ?? string.Empty).Replace("\r\n", "\n", StringComparison.Ordinal).Trim();

    [GeneratedRegex("^Pass(?:\\s+\"(?<name>[^\"]+)\")?$")]
    private static partial Regex PassRegex();

    [GeneratedRegex(@"^(?<stage>\w+)\s*=\s*(?<value>.+)$")]
    private static partial Regex StageRegex();

    [GeneratedRegex(@"^(?<kind>\w+)\s+(?<source>\w+)\s*->\s*(?<target>\w+)(?:\s+(?<flags>.+))?$")]
    private static partial Regex ShaderBindingRegex();

    [GeneratedRegex("^(?<type>\\w+)\\s+(?<name>\\w+)(?:\\s+\"(?<display>[^\"]+)\")?\\s*=\\s*(?<value>.+)$")]
    private static partial Regex ShaderPropertyRegex();

    [GeneratedRegex("^Shader\\s+\"(?<name>.+)\"$")]
    private static partial Regex ShaderRegex();
}
