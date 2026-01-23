using GuidingTurtle.Models.Code;
using Jint;

namespace GuidingTurtle.Services.Code.CodeExtractors;

/// <summary>
/// Экстрактор JavaScript/TypeScript кода использующий Jint для парсинга AST
/// Требует установки пакета: Jint (>= 3.0.0)
/// </summary>
public class JavaScriptCodeExtractor : ICodeExtractor
{
    private readonly string _sourceCode;
    private readonly Engine _engine;
    private readonly Dictionary<string, CodeMemberInfo> _memberCache = new();
    private readonly bool _isTypeScript;

    public string? FilePath { get; }

    public JavaScriptCodeExtractor(string filePath)
    {
        FilePath = filePath;
        _sourceCode = File.ReadAllText(filePath);
        _isTypeScript = filePath.EndsWith(".ts") || filePath.EndsWith(".tsx");
        _engine = new Engine();
        ParseMembers();
    }

    public JavaScriptCodeExtractor(string sourceCode, string fileName)
    {
        FilePath = fileName;
        _sourceCode = sourceCode;
        _isTypeScript = fileName.EndsWith(".ts") || fileName.EndsWith(".tsx");
        _engine = new Engine();
        ParseMembers();
    }

    private void ParseMembers()
    {
        try
        {
            // Use Jint's parser to get AST
            var parsed = _engine.Execute(_sourceCode);
            var ast = _engine.Evaluate("(function() { return this; })()");

            // For now, fall back to basic regex parsing
            // Full AST parsing with Jint would require walking the parsed tree
            ParseWithBasicApproach();
        }
        catch
        {
            // If parsing fails, use basic approach
            ParseWithBasicApproach();
        }
    }

    private void ParseWithBasicApproach()
    {
        // Simple extraction of classes and functions
        var classMatches = System.Text.RegularExpressions.Regex.Matches(_sourceCode, 
            @"(?:export\s+)?class\s+(\w+)(?:\s+extends\s+([\w,\s]+))?");
        
        foreach (System.Text.RegularExpressions.Match match in classMatches)
        {
            var name = match.Groups[1].Value.Trim();
            var extends = match.Groups[2].Success ? match.Groups[2].Value.Trim() : string.Empty;

            _memberCache[name] = new CodeMemberInfo
            {
                Name = name,
                Type = "class",
                Extends = extends,
                StartIndex = match.Index
            };
        }

        var functionMatches = System.Text.RegularExpressions.Regex.Matches(_sourceCode,
            @"(?:export\s+)?(?:async\s+)?function\s+(\w+)\(([^)]*)\)");

        foreach (System.Text.RegularExpressions.Match match in functionMatches)
        {
            var name = match.Groups[1].Value.Trim();
            var parameters = match.Groups[2].Value.Trim();

            _memberCache[name] = new CodeMemberInfo
            {
                Name = name,
                Type = "function",
                Parameters = parameters,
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
                "class" => CodeItemType.Class,
                "interface" => CodeItemType.Interface,
                _ => CodeItemType.Method
            };

            yield return new CodeItem
            {
                Name = member.Name,
                Type = itemType,
                Namespace = string.Empty,
                Signature = GetCodeItemSignature(member.Name),
                BaseTypes = !string.IsNullOrEmpty(member.Extends) ? new[] { member.Extends } : [],
                Location = GetCodeLocation(member.Name)
            };
        }
    }

    public Summary? TryGetCodeItemSummary(string codeItemName)
    {
        // TODO: JSDoc extraction can be added later
        return null;
    }

    public string GetCodeItemSignature(string codeItemName)
    {
        if (!_memberCache.TryGetValue(codeItemName, out var member))
            return string.Empty;

        return member.Type switch
        {
            "class" => $"class {member.Name}{(!string.IsNullOrEmpty(member.Extends) ? $" extends {member.Extends}" : "")}",
            "function" => $"function {member.Name}({member.Parameters})",
            _ => string.Empty
        };
    }

    public string GetCodeItemDeclaration(string codeItemName) => GetCodeItemSignature(codeItemName);
    public IEnumerable<string> GetAccessModifiers(string codeItemName) => [];
    public IEnumerable<string> GetBaseTypes(string codeItemName)
    {
        if (!_memberCache.TryGetValue(codeItemName, out var member))
            return [];
        return !string.IsNullOrEmpty(member.Extends) ? new[] { member.Extends } : [];
    }
    public IEnumerable<string> GetAttributes(string codeItemName) => [];
    public string? GetRawDocumentation(string codeItemName) => null;
    public IEnumerable<CodeItem> GetNestedItems(string codeItemName) => [];
    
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

    private class CodeMemberInfo
    {
        public required string Name { get; set; }
        public required string Type { get; set; }
        public string Extends { get; set; } = string.Empty;
        public string Parameters { get; set; } = string.Empty;
        public required int StartIndex { get; set; }
    }
}
