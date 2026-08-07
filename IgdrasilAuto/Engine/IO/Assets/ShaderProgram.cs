using System.Xml;
using System.Text;
using System.Text.RegularExpressions;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Graphics.Structures.Shaders;
using Silk.NET.OpenGL;

namespace IgdrasilEngine.Engine.IO.Assets;

public partial struct ShaderProgram : IEquatable<ShaderProgram>, IShaderDefinitionSource
{
    [SerializableField("Properties")] private readonly List<ShaderPropertyDefinition> _properties;
    [SerializableField("Bindings")] private readonly List<ShaderBindingDefinition> _bindings;
    [SerializableField("Passes")] private readonly List<ShaderPassDefinition> _passes;

    public IReadOnlyList<ShaderPropertyDefinition> Properties => _properties;
    public IReadOnlyList<ShaderBindingDefinition> Bindings => _bindings;
    public IReadOnlyList<ShaderPassDefinition> Passes => _passes;
    public IReadOnlyList<ShaderScript> Scripts => _passes.Count == 0 ? [] : _passes[0].ToScripts();
    [SerializableField] public string? Name { get; set; }

    public ShaderProgram(IEnumerable<ShaderScript> scripts) : this(null, scripts) { }

    public ShaderProgram(string? name, IEnumerable<ShaderScript> scripts)
    {
        Name = name;
        _properties = [];
        _bindings = [];
        _passes = [new ShaderPassDefinition("Main", scripts.Select(script => new ShaderStageDefinition(script.Type, null, script.Code)))];
        ShaderDefinitionRegistry.Register(this);
    }

    public ShaderProgram(
        string? name,
        IEnumerable<ShaderPropertyDefinition> properties,
        IEnumerable<ShaderBindingDefinition> bindings,
        IEnumerable<ShaderPassDefinition> passes)
    {
        Name = name;
        _properties = properties.ToList();
        _bindings = bindings.ToList();
        _passes = passes.ToList();
        ShaderDefinitionRegistry.Register(this);
    }

    public ShaderProgram(string path)
    {
        var text = File.ReadAllText(path);
        var defaultName = GuessShaderNameFromPath(path);
        var parsed = text.TrimStart().StartsWith("<", StringComparison.Ordinal)
#pragma warning disable CS0618
            ? ReadLegacyXml(path)
#pragma warning restore CS0618
            : ReadDsl(path);

        Name = parsed.Name ?? defaultName;
        _properties = parsed._properties;
        _bindings = parsed._bindings;
        _passes = parsed._passes;
        ShaderDefinitionRegistry.Register(this);
    }

    public void Save(string path)
    {
        File.WriteAllText(path, ToEditable(Name ?? GuessShaderNameFromPath(path)));
    }

    public override string ToString()
    {
        return ToEditable(Name ?? "Unnamed");
    }

    private string ToEditable(string shaderName)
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

        foreach (var pass in _passes)
        {
            builder.Append("    Pass");
            if (!string.IsNullOrWhiteSpace(pass.Name))
                builder.Append(' ').Append('"').Append(pass.Name).Append('"');
            builder.AppendLine();
            builder.AppendLine("    {");
            foreach (var stage in pass.Stages)
            {
                builder.Append("        ").Append(ToStageName(stage.Type)).Append(" = ");
                if (!string.IsNullOrWhiteSpace(stage.SourcePath))
                {
                    builder.Append('"').Append(stage.SourcePath).AppendLine("\"");
                    continue;
                }

                builder.AppendLine("\"\"\"");
                var lines = (stage.Code ?? "").Replace("\r\n", "\n").Split('\n');
                foreach (var line in lines)
                    builder.Append("        ").AppendLine(line);
                builder.AppendLine("        \"\"\"");
            }
            builder.AppendLine("    }");
        }

        builder.AppendLine("}");
        return builder.ToString();
    }

    private static ShaderProgram ReadDsl(string path)
    {
        var lines = File.ReadAllLines(path);
        var index = 0;
        var header = ReadNextContentLine(lines, ref index);
        var shaderMatch = ShaderRegex().Match(header);
        if (!shaderMatch.Success)
            throw new FormatException("Shader definition must start with `Shader \"Name\"`.");

        ExpectLine(ReadNextContentLine(lines, ref index), "{");
        var properties = new List<ShaderPropertyDefinition>();
        var bindings = new List<ShaderBindingDefinition>();
        var passes = new List<ShaderPassDefinition>();
        var baseDirectory = Path.GetDirectoryName(Path.GetFullPath(path)) ?? Environment.CurrentDirectory;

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

            if (!line.StartsWith("Pass", StringComparison.Ordinal))
                throw new FormatException($"Unexpected shader section `{line}`.");
            passes.Add(ParsePass(lines, ref index, line, baseDirectory));
        }

        return passes.Count == 0 
            ? throw new FormatException("Shader definition must contain at least one pass.") 
            : new ShaderProgram(shaderMatch.Groups["name"].Value, properties, bindings, passes);
    }

    [Obsolete("Legacy XML shader format is deprecated and will be removed after root asset migration.")]
    private static ShaderProgram ReadLegacyXml(string path)
    {
        var xml = new XmlDocument();
        xml.Load(path);
        var root = xml.DocumentElement;
        if (root == null)
            throw new FileNotFoundException("Shader asset structure malformed.");
        if (root.Name != "program")
            throw new XmlException("Root element <program> expected.");

        var name = root.HasAttribute("name") ? root.GetAttribute("name") : null;
        var scripts = root.ChildNodes
            .OfType<XmlElement>()
            .Where(element => element.Name == "shader")
            .Select(element => new ShaderScript(Enum.Parse<ShaderType>(element.GetAttribute("type")), element.InnerText.Trim())).ToList();
        return new ShaderProgram(name, scripts);
    }

    public bool Equals(ShaderProgram other)
    {
        var namesEqual = string.Equals(Name, other.Name, StringComparison.Ordinal)
                         || string.IsNullOrWhiteSpace(Name)
                         || string.IsNullOrWhiteSpace(other.Name);
        return namesEqual
               && _properties.SequenceEqual(other._properties)
               && _bindings.SequenceEqual(other._bindings)
               && ShaderPassComparer.Instance.SequenceEqual(_passes, other._passes);
    }

    public override bool Equals(object? obj)
    {
        return obj is ShaderProgram other && Equals(other);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Name);
        foreach (var property in _properties) hash.Add(property);
        foreach (var binding in _bindings) hash.Add(binding);
        foreach (var pass in _passes)
        {
            hash.Add(pass.Name);
            foreach (var stage in pass.Stages)
            {
                hash.Add((int)stage.Type);
                hash.Add(stage.SourcePath);
                hash.Add(stage.Code);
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
                throw new FormatException($"Invalid property declaration `{line}`.");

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
                throw new FormatException($"Invalid binding declaration `{line}`.");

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
            throw new FormatException($"Invalid pass header `{header}`.");

        ExpectLine(ReadNextContentLine(lines, ref index), "{");
        var stages = new List<ShaderStageDefinition>();
        while (TryReadNextContentLine(lines, ref index, out var line) && line != "}")
        {
            var stageMatch = StageRegex().Match(line);
            if (!stageMatch.Success)
                throw new FormatException($"Invalid stage declaration `{line}`.");

            var stageType = ParseStageType(stageMatch.Groups["stage"].Value);
            var value = stageMatch.Groups["value"].Value.Trim();
            if (value == "\"\"\"")
            {
                stages.Add(new ShaderStageDefinition(stageType, null, ReadMultilineStage(lines, ref index)));
                continue;
            }

            var sourcePath = UnwrapQuotedString(value);
            var fullPath = Path.Combine(baseDirectory, sourcePath);
            stages.Add(File.Exists(fullPath)
                ? new ShaderStageDefinition(stageType, sourcePath, File.ReadAllText(fullPath))
                : new ShaderStageDefinition(stageType, null, sourcePath));
        }

        return new ShaderPassDefinition(passMatch.Groups["name"].Success ? passMatch.Groups["name"].Value : null, stages);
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

    private static ShaderType ParseStageType(string stage)
    {
        return stage.Trim().ToLowerInvariant() switch
        {
            "vertex" => ShaderType.VertexShader,
            "fragment" => ShaderType.FragmentShader,
            "geometry" => ShaderType.GeometryShader,
            _ => throw new FormatException($"Unsupported shader stage `{stage}`.")
        };
    }

    private static string ToStageName(ShaderType type) => type switch
    {
        ShaderType.VertexShader => "Vertex",
        ShaderType.FragmentShader => "Fragment",
        ShaderType.GeometryShader => "Geometry",
        _ => type.ToString().Replace("Shader", "", StringComparison.Ordinal)
    };

    private static string GuessShaderNameFromPath(string path)
    {
        var fileName = Path.GetFileName(path);
        return fileName.EndsWith(".shader.xml", StringComparison.OrdinalIgnoreCase) 
            ? fileName[..^".shader.xml".Length] 
            : Path.GetFileNameWithoutExtension(fileName);
    }

    private static string ReadNextContentLine(string[] lines, ref int index)
    {
        return !TryReadNextContentLine(lines, ref index, out var line) 
            ? throw new FormatException("Unexpected end of shader definition.") 
            : line;
    }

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

        line = "";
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

    private sealed class ShaderPassComparer : IEqualityComparer<ShaderPassDefinition>
    {
        public static readonly ShaderPassComparer Instance = new();

        public bool Equals(ShaderPassDefinition? x, ShaderPassDefinition? y)
        {
            if (ReferenceEquals(x, y)) return true;
            if (x is null || y is null) return false;
            if (!string.Equals(x.Name, y.Name, StringComparison.Ordinal)) return false;
            if (x.Stages.Count != y.Stages.Count) return false;
            for (var i = 0; i < x.Stages.Count; i++)
            {
                var left = x.Stages[i];
                var right = y.Stages[i];
                if (left.Type != right.Type) return false;
                if (!string.Equals(left.SourcePath, right.SourcePath, StringComparison.Ordinal)) return false;
                if (!string.Equals(NormalizeCode(left.Code), NormalizeCode(right.Code), StringComparison.Ordinal))
                    return false;
            }
            return true;
        }

        public int GetHashCode(ShaderPassDefinition obj) => obj.Name?.GetHashCode() ?? 0;

        public bool SequenceEqual(IReadOnlyList<ShaderPassDefinition> left, IReadOnlyList<ShaderPassDefinition> right)
        {
            if (left.Count != right.Count) return false;
            return !left.Where((t, i) => !Equals(t, right[i])).Any();
        }

        private static string NormalizeCode(string? code) =>
            (code ?? string.Empty).Replace("\r\n", "\n", StringComparison.Ordinal).Trim();
    }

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
