using System.Text.RegularExpressions;
using GuidingTurtle.Models.Code;

namespace GuidingTurtle.Services.Code.CodeExtractors;

/// <summary>
/// Экстрактор Java кода (regex-based)
/// </summary>
public partial class JavaCodeExtractor : ICodeExtractor
{
    private readonly string _sourceCode;
    private readonly Dictionary<string, CodeMemberInfo> _memberCache = new();

    public string? FilePath { get; }

    public JavaCodeExtractor(string filePath)
    {
        FilePath = filePath;
        _sourceCode = File.ReadAllText(filePath);
        ParseMembers();
    }

    public JavaCodeExtractor(string sourceCode, string fileName)
    {
        FilePath = fileName;
        _sourceCode = sourceCode;
        ParseMembers();
    }

    private void ParseMembers()
    {
        // Parse package
        var packageMatch = PackageRegex().Match(_sourceCode);
        var packageName = packageMatch.Success ? packageMatch.Groups[1].Value.Trim() : string.Empty;

        // Parse classes, interfaces, enums
        var typeMatches = TypeDeclarationRegex().Matches(_sourceCode);
        foreach (Match match in typeMatches)
        {
            var modifiers = match.Groups[1].Value.Trim();
            var typeKind = match.Groups[2].Value.Trim(); // class, interface, enum
            var name = match.Groups[3].Value.Trim();
            var fullDeclaration = match.Value;

            var fullName = string.IsNullOrEmpty(packageName) ? name : $"{packageName}.{name}";

            _memberCache[fullName] = new CodeMemberInfo
            {
                Name = name,
                FullName = fullName,
                Modifiers = modifiers,
                TypeKind = typeKind,
                Declaration = fullDeclaration,
                StartIndex = match.Index,
                EndIndex = match.Index + match.Length
            };
        }
    }

    public IEnumerable<CodeItem> ExtractCodeItems()
    {
        var packageMatch = PackageRegex().Match(_sourceCode);
        var packageName = packageMatch.Success ? packageMatch.Groups[1].Value.Trim() : string.Empty;

        foreach (var member in _memberCache.Values)
        {
            var itemType = member.TypeKind switch
            {
                "class" => CodeItemType.Class,
                "interface" => CodeItemType.Interface,
                "enum" => CodeItemType.Enum,
                _ => CodeItemType.Class
            };

            yield return new CodeItem
            {
                Name = member.Name,
                Type = itemType,
                Namespace = packageName,
                Signature = GetCodeItemSignature(member.FullName),
                AccessModifiers = ParseModifiers(member.Modifiers).ToList(),
                BaseTypes = ExtractBaseTypes(member.Declaration).ToList(),
                Location = GetCodeLocation(member.FullName)
            };
        }
    }

    public Summary? TryGetCodeItemSummary(string codeItemName)
    {
        if (!_memberCache.TryGetValue(codeItemName, out var member))
            return null;

        var javadoc = ExtractJavadoc(member.StartIndex);
        if (string.IsNullOrWhiteSpace(javadoc))
            return null;

        return ParseJavadoc(javadoc);
    }

    public string GetCodeItemSignature(string codeItemName)
    {
        if (!_memberCache.TryGetValue(codeItemName, out var member))
            return string.Empty;

        // Extract signature line (everything before the opening brace)
        var declarationMatch = SignatureLineRegex().Match(member.Declaration);
        return declarationMatch.Success ? declarationMatch.Groups[1].Value.Trim() : member.Declaration;
    }

    public string GetCodeItemDeclaration(string codeItemName)
    {
        if (!_memberCache.TryGetValue(codeItemName, out var member))
            return string.Empty;

        return member.Declaration;
    }

    public IEnumerable<string> GetAccessModifiers(string codeItemName)
    {
        if (!_memberCache.TryGetValue(codeItemName, out var member))
            return [];

        return ParseModifiers(member.Modifiers);
    }

    public IEnumerable<string> GetBaseTypes(string codeItemName)
    {
        if (!_memberCache.TryGetValue(codeItemName, out var member))
            return [];

        return ExtractBaseTypes(member.Declaration);
    }

    public IEnumerable<string> GetAttributes(string codeItemName)
    {
        if (!_memberCache.TryGetValue(codeItemName, out var member))
            return [];

        // Extract annotations (@Override, @Deprecated, etc.)
        var textBeforeMember = _sourceCode[..member.StartIndex];
        var annotations = AnnotationRegex().Matches(textBeforeMember)
            .Cast<Match>()
            .Select(m => m.Groups[1].Value.Trim())
            .ToList();

        return annotations;
    }

    public string? GetRawDocumentation(string codeItemName)
    {
        if (!_memberCache.TryGetValue(codeItemName, out var member))
            return null;

        return ExtractJavadoc(member.StartIndex);
    }

    public IEnumerable<CodeItem> GetNestedItems(string codeItemName)
    {
        // Would require deeper parsing of class body
        return [];
    }

    public CodeLocation? GetCodeLocation(string codeItemName)
    {
        if (!_memberCache.TryGetValue(codeItemName, out var member))
            return null;

        var startLine = _sourceCode[..member.StartIndex].Count(c => c == '\n') + 1;
        var endLine = _sourceCode[..member.EndIndex].Count(c => c == '\n') + 1;

        return new CodeLocation
        {
            FilePath = FilePath ?? string.Empty,
            StartLine = startLine,
            EndLine = endLine
        };
    }

    private IEnumerable<string> ParseModifiers(string modifiers)
    {
        return modifiers.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    }

    private IEnumerable<string> ExtractBaseTypes(string declaration)
    {
        var extendsMatch = ExtendsRegex().Match(declaration);
        var implementsMatch = ImplementsRegex().Match(declaration);

        if (extendsMatch.Success)
            yield return extendsMatch.Groups[1].Value.Trim();

        if (implementsMatch.Success)
        {
            var interfaces = implementsMatch.Groups[1].Value.Split(',');
            foreach (var iface in interfaces)
                yield return iface.Trim();
        }
    }

    private string? ExtractJavadoc(int beforeIndex)
    {
        var textBefore = _sourceCode[..beforeIndex];
        var javadocMatch = JavadocRegex().Match(textBefore);

        return javadocMatch.Success ? javadocMatch.Groups[1].Value : null;
    }

    private Summary ParseJavadoc(string? javadoc)
    {
        if (string.IsNullOrEmpty(javadoc))
            return new Summary { Description = string.Empty };

        var lines = javadoc.Split('\n').Select(l => l.Trim(' ', '*', '\t', '\r')).ToList();
        
        var description = new List<string>();
        var parameters = new Dictionary<string, string>();
        var typeParameters = new Dictionary<string, string>();
        string? returns = null;

        foreach (var line in lines)
        {
            if (line.StartsWith("@param"))
            {
                var paramMatch = JavadocParamRegex().Match(line);
                if (paramMatch.Success)
                    parameters[paramMatch.Groups[1].Value] = paramMatch.Groups[2].Value.Trim();
            }
            else if (line.StartsWith("@typeparam"))
            {
                var typeParamMatch = JavadocParamRegex().Match(line);
                if (typeParamMatch.Success)
                    typeParameters[typeParamMatch.Groups[1].Value] = typeParamMatch.Groups[2].Value.Trim();
            }
            else if (line.StartsWith("@return"))
            {
                returns = line["@return".Length..].Trim();
            }
            else if (!line.StartsWith("@"))
            {
                description.Add(line);
            }
        }

        return new Summary
        {
            Description = string.Join(" ", description).Trim(),
            Parameters = parameters,
            TypeParameters = typeParameters,
            Returns = returns
        };
    }

    [GeneratedRegex(@"package\s+([\w.]+)\s*;")]
    private static partial Regex PackageRegex();

    [GeneratedRegex(@"((?:public|private|protected|static|final|abstract)\s+)*\s*(class|interface|enum)\s+(\w+)(?:<[^>]+>)?(?:\s+extends\s+[\w.<>,\s]+)?(?:\s+implements\s+[\w.<>,\s]+)?\s*\{")]
    private static partial Regex TypeDeclarationRegex();

    [GeneratedRegex(@"^([^{]+)")]
    private static partial Regex SignatureLineRegex();

    [GeneratedRegex(@"@(\w+(?:\([^)]*\))?)")]
    private static partial Regex AnnotationRegex();

    [GeneratedRegex(@"extends\s+([\w.<>]+)")]
    private static partial Regex ExtendsRegex();

    [GeneratedRegex(@"implements\s+([\w.<>,\s]+)")]
    private static partial Regex ImplementsRegex();

    [GeneratedRegex(@"/\*\*(.*?)\*/", RegexOptions.Singleline)]
    private static partial Regex JavadocRegex();

    [GeneratedRegex(@"@param\s+(\w+)\s+(.+)")]
    private static partial Regex JavadocParamRegex();

    private class CodeMemberInfo
    {
        public required string Name { get; set; }
        public required string FullName { get; set; }
        public required string Modifiers { get; set; }
        public required string TypeKind { get; set; }
        public required string Declaration { get; set; }
        public required int StartIndex { get; set; }
        public required int EndIndex { get; set; }
    }
}
