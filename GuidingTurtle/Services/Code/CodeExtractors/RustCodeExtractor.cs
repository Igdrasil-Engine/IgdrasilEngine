using System.Text.RegularExpressions;
using GuidingTurtle.Models.Code;

namespace GuidingTurtle.Services.Code.CodeExtractors;

/// <summary>
/// Экстрактор Rust кода (regex-based)
/// </summary>
public partial class RustCodeExtractor : ICodeExtractor
{
    private readonly string _sourceCode;
    private readonly Dictionary<string, CodeMemberInfo> _memberCache = new();

    public string? FilePath { get; }

    public RustCodeExtractor(string filePath)
    {
        FilePath = filePath;
        _sourceCode = File.ReadAllText(filePath);
        ParseMembers();
    }

    public RustCodeExtractor(string sourceCode, string fileName)
    {
        FilePath = fileName;
        _sourceCode = sourceCode;
        ParseMembers();
    }

    private void ParseMembers()
    {
        // Parse structs
        var structMatches = StructRegex().Matches(_sourceCode);
        foreach (Match match in structMatches)
        {
            var visibility = match.Groups[1].Value.Trim();
            var name = match.Groups[2].Value.Trim();
            var generics = match.Groups[3].Success ? match.Groups[3].Value.Trim() : string.Empty;

            _memberCache[name] = new CodeMemberInfo
            {
                Name = name,
                Type = "struct",
                Visibility = visibility,
                Generics = generics,
                StartIndex = match.Index
            };
        }

        // Parse enums
        var enumMatches = EnumRegex().Matches(_sourceCode);
        foreach (Match match in enumMatches)
        {
            var visibility = match.Groups[1].Value.Trim();
            var name = match.Groups[2].Value.Trim();
            var generics = match.Groups[3].Success ? match.Groups[3].Value.Trim() : string.Empty;

            _memberCache[name] = new CodeMemberInfo
            {
                Name = name,
                Type = "enum",
                Visibility = visibility,
                Generics = generics,
                StartIndex = match.Index
            };
        }

        // Parse traits
        var traitMatches = TraitRegex().Matches(_sourceCode);
        foreach (Match match in traitMatches)
        {
            var visibility = match.Groups[1].Value.Trim();
            var name = match.Groups[2].Value.Trim();
            var generics = match.Groups[3].Success ? match.Groups[3].Value.Trim() : string.Empty;

            _memberCache[name] = new CodeMemberInfo
            {
                Name = name,
                Type = "trait",
                Visibility = visibility,
                Generics = generics,
                StartIndex = match.Index
            };
        }

        // Parse functions
        var fnMatches = FunctionRegex().Matches(_sourceCode);
        foreach (Match match in fnMatches)
        {
            var visibility = match.Groups[1].Value.Trim();
            var isAsync = match.Groups[2].Success;
            var isUnsafe = match.Groups[3].Success;
            var name = match.Groups[4].Value.Trim();
            var generics = match.Groups[5].Success ? match.Groups[5].Value.Trim() : string.Empty;
            var parameters = match.Groups[6].Value.Trim();
            var returnType = match.Groups[7].Success ? match.Groups[7].Value.Trim() : null;

            var typePrefix = (isAsync ? "async " : "") + (isUnsafe ? "unsafe " : "");

            _memberCache[name] = new CodeMemberInfo
            {
                Name = name,
                Type = typePrefix + "fn",
                Visibility = visibility,
                Generics = generics,
                Parameters = parameters,
                ReturnType = returnType,
                StartIndex = match.Index
            };
        }
    }

    public IEnumerable<CodeItem> ExtractCodeItems()
    {
        foreach (var member in _memberCache.Values)
        {
            var itemType = member.Type switch
            {
                string t when t.Contains("struct") => CodeItemType.Struct,
                string t when t.Contains("enum") => CodeItemType.Enum,
                string t when t.Contains("trait") => CodeItemType.Interface,
                _ => CodeItemType.Method
            };

            var modifiers = new List<string>();
            if (!string.IsNullOrEmpty(member.Visibility))
                modifiers.Add(member.Visibility);
            if (member.Type.Contains("async"))
                modifiers.Add("async");
            if (member.Type.Contains("unsafe"))
                modifiers.Add("unsafe");

            yield return new CodeItem
            {
                Name = member.Name,
                Type = itemType,
                Namespace = string.Empty,
                Signature = GetCodeItemSignature(member.Name),
                AccessModifiers = modifiers,
                Location = GetCodeLocation(member.Name)
            };
        }
    }

    public Summary? TryGetCodeItemSummary(string codeItemName)
    {
        if (!_memberCache.TryGetValue(codeItemName, out var member))
            return null;

        var docComment = ExtractDocComment(member.StartIndex);
        if (string.IsNullOrWhiteSpace(docComment))
            return null;

        return ParseDocComment(docComment);
    }

    public string GetCodeItemSignature(string codeItemName)
    {
        if (!_memberCache.TryGetValue(codeItemName, out var member))
            return string.Empty;

        var vis = string.IsNullOrEmpty(member.Visibility) ? "" : member.Visibility + " ";
        var generics = string.IsNullOrEmpty(member.Generics) ? "" : member.Generics;

        return member.Type switch
        {
            "struct" => $"{vis}struct {member.Name}{generics}",
            "enum" => $"{vis}enum {member.Name}{generics}",
            "trait" => $"{vis}trait {member.Name}{generics}",
            string t when t.Contains("fn") => $"{vis}{member.Type} {member.Name}{generics}({member.Parameters}){(member.ReturnType != null ? $" -> {member.ReturnType}" : "")}",
            _ => string.Empty
        };
    }

    public string GetCodeItemDeclaration(string codeItemName)
    {
        return GetCodeItemSignature(codeItemName);
    }

    public IEnumerable<string> GetAccessModifiers(string codeItemName)
    {
        if (!_memberCache.TryGetValue(codeItemName, out var member))
            return [];

        var modifiers = new List<string>();
        if (!string.IsNullOrEmpty(member.Visibility))
            modifiers.Add(member.Visibility);
        if (member.Type.Contains("async"))
            modifiers.Add("async");
        if (member.Type.Contains("unsafe"))
            modifiers.Add("unsafe");

        return modifiers;
    }

    public IEnumerable<string> GetBaseTypes(string codeItemName)
    {
        // Would need more sophisticated parsing for trait bounds
        return [];
    }

    public IEnumerable<string> GetAttributes(string codeItemName)
    {
        if (!_memberCache.TryGetValue(codeItemName, out var member))
            return [];

        // Extract #[...] attributes
        var textBefore = _sourceCode[..member.StartIndex];
        var lines = textBefore.Split('\n');
        var attributes = new List<string>();

        for (int i = lines.Length - 1; i >= 0; i--)
        {
            var line = lines[i].Trim();
            if (line.StartsWith("#["))
            {
                var attrMatch = AttributeRegex().Match(line);
                if (attrMatch.Success)
                    attributes.Insert(0, attrMatch.Groups[1].Value);
            }
            else if (!string.IsNullOrWhiteSpace(line) && !line.StartsWith("//"))
                break;
        }

        return attributes;
    }

    public string? GetRawDocumentation(string codeItemName)
    {
        if (!_memberCache.TryGetValue(codeItemName, out var member))
            return null;

        return ExtractDocComment(member.StartIndex);
    }

    public IEnumerable<CodeItem> GetNestedItems(string codeItemName)
    {
        return [];
    }

    public CodeLocation? GetCodeLocation(string codeItemName)
    {
        if (!_memberCache.TryGetValue(codeItemName, out var member))
            return null;

        var startLine = _sourceCode[..member.StartIndex].Count(c => c == '\n') + 1;

        return new CodeLocation
        {
            FilePath = FilePath ?? string.Empty,
            StartLine = startLine,
            EndLine = startLine + 1
        };
    }

    private string? ExtractDocComment(int beforeIndex)
    {
        var textBefore = _sourceCode[..beforeIndex];
        var lines = textBefore.Split('\n');
        var docLines = new List<string>();

        for (int i = lines.Length - 1; i >= 0; i--)
        {
            var line = lines[i].Trim();
            if (line.StartsWith("///"))
            {
                docLines.Insert(0, line[3..].Trim());
            }
            else if (line.StartsWith("//!"))
            {
                docLines.Insert(0, line[3..].Trim());
            }
            else if (!string.IsNullOrWhiteSpace(line) && !line.StartsWith("#["))
                break;
        }

        return docLines.Count > 0 ? string.Join("\n", docLines) : null;
    }

    private Summary ParseDocComment(string? docComment)
    {
        if (string.IsNullOrEmpty(docComment))
            return new Summary { Description = string.Empty };

        var lines = docComment.Split('\n');
        var description = new List<string>();
        var parameters = new Dictionary<string, string>();
        string? returns = null;

        foreach (var line in lines)
        {
            var trimmed = line.Trim();
            
            if (trimmed.StartsWith("# Arguments"))
            {
                continue; // Section header
            }
            else if (trimmed.StartsWith("*") || trimmed.StartsWith("-"))
            {
                // Parameter documentation
                var paramMatch = ParamDocRegex().Match(trimmed);
                if (paramMatch.Success)
                    parameters[paramMatch.Groups[1].Value] = paramMatch.Groups[2].Value.Trim();
            }
            else if (trimmed.StartsWith("# Returns") || trimmed.StartsWith("Returns:"))
            {
                returns = trimmed.Split(':', 2).Last().Trim();
            }
            else if (trimmed.StartsWith("#"))
            {
                // Other section, skip
                continue;
            }
            else
            {
                description.Add(trimmed);
            }
        }

        return new Summary
        {
            Description = string.Join(" ", description).Trim(),
            Parameters = parameters,
            Returns = returns
        };
    }

    [GeneratedRegex(@"(pub(?:\([^)]*\))?\s+)?struct\s+(\w+)(<[^>]+>)?")]
    private static partial Regex StructRegex();

    [GeneratedRegex(@"(pub(?:\([^)]*\))?\s+)?enum\s+(\w+)(<[^>]+>)?")]
    private static partial Regex EnumRegex();

    [GeneratedRegex(@"(pub(?:\([^)]*\))?\s+)?trait\s+(\w+)(<[^>]+>)?")]
    private static partial Regex TraitRegex();

    [GeneratedRegex(@"(pub(?:\([^)]*\))?\s+)?(async\s+)?(unsafe\s+)?fn\s+(\w+)(<[^>]+>)?\(([^)]*)\)(?:\s*->\s*([^{]+))?")]
    private static partial Regex FunctionRegex();

    [GeneratedRegex(@"#\[([^\]]+)\]")]
    private static partial Regex AttributeRegex();

    [GeneratedRegex(@"[*-]\s*`(\w+)`\s*[-:]?\s*(.+)")]
    private static partial Regex ParamDocRegex();

    private class CodeMemberInfo
    {
        public required string Name { get; set; }
        public required string Type { get; set; }
        public string Visibility { get; set; } = string.Empty;
        public string Generics { get; set; } = string.Empty;
        public string Parameters { get; set; } = string.Empty;
        public string? ReturnType { get; set; }
        public required int StartIndex { get; set; }
    }
}
