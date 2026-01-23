using GuidingTurtle.Models.Code;
using MoonSharp.Interpreter;

namespace GuidingTurtle.Services.Code.CodeExtractors;

/// <summary>
/// Экстрактор Lua кода использующий MoonSharp для парсинга
/// Требует установки пакета: MoonSharp (>= 2.0.0)
/// </summary>
public class LuaCodeExtractor : ICodeExtractor
{
    private readonly string _sourceCode;
    private readonly Script _script;
    private readonly Dictionary<string, CodeMemberInfo> _memberCache = new();
    private readonly string _namespace;

    public string? FilePath { get; }

    public LuaCodeExtractor(string filePath)
    {
        FilePath = filePath;
        _sourceCode = File.ReadAllText(filePath);
        _script = new Script();
        _namespace = ComputeNamespaceFromPath(filePath);
        ParseMembers();
    }

    public LuaCodeExtractor(string sourceCode, string fileName)
    {
        FilePath = fileName;
        _sourceCode = sourceCode;
        _script = new Script();
        _namespace = ComputeNamespaceFromPath(fileName);
        ParseMembers();
    }

    private void ParseMembers()
    {
        try
        {
            // Parse the Lua code
            _script.DoString(_sourceCode);

            // Extract global functions
            foreach (var global in _script.Globals.Keys)
            {
                var value = _script.Globals.Get(global);
                _memberCache[global.String] = value.Type switch
                {
                    DataType.Function => new CodeMemberInfo
                    {
                        Name = global.String, Type = "function", IsLocal = false
                    },
                    DataType.Table => new CodeMemberInfo { Name = global.String, Type = "module", IsLocal = false },
                    _ => _memberCache[global.String]
                };
            }

            // Also parse with regex for local functions that MoonSharp might not expose
            ParseLocalFunctions();
        }
        catch
        {
            // If execution fails, parse with regex
            ParseLocalFunctions();
        }
    }

    private void ParseLocalFunctions()
    {
        var functionMatches = System.Text.RegularExpressions.Regex.Matches(_sourceCode,
            @"(local\s+)?function\s+([\w.:]+)\(([^)]*)\)");

        foreach (System.Text.RegularExpressions.Match match in functionMatches)
        {
            var isLocal = match.Groups[1].Success;
            var name = match.Groups[2].Value.Trim();
            var parameters = match.Groups[3].Value.Trim();

            if (!_memberCache.ContainsKey(name))
            {
                _memberCache[name] = new CodeMemberInfo
                {
                    Name = name,
                    Type = "function",
                    IsLocal = isLocal,
                    Parameters = parameters
                };
            }
        }
    }

    public IEnumerable<CodeItem> ExtractCodeItems()
    {
        foreach (var member in _memberCache.Values)
        {
            var itemType = member.Type switch
            {
                "function" => CodeItemType.Method,
                "module" => CodeItemType.Class,
                _ => CodeItemType.Method
            };

            yield return new CodeItem
            {
                Name = member.Name,
                Type = itemType,
                Namespace = _namespace,
                Signature = GetCodeItemSignature(member.Name),
                AccessModifiers = member.IsLocal ? new[] { "local" } : new[] { "global" },
                Location = GetCodeLocation(member.Name)
            };
        }
    }

    public Summary? TryGetCodeItemSummary(string codeItemName)
    {
        return null; // Lua: нет стандартизированных докстрингов в текущей реализации
    }

    public string GetCodeItemSignature(string codeItemName)
    {
        if (!_memberCache.TryGetValue(codeItemName, out var member))
            return string.Empty;

        var scope = member.IsLocal ? "local " : "";
        return member.Type switch
        {
            "function" => $"{scope}function {member.Name}({member.Parameters})",
            "module" => $"{scope}{member.Name} = {{}}",
            _ => string.Empty
        };
    }

    public string GetCodeItemDeclaration(string codeItemName) => GetCodeItemSignature(codeItemName);
    
    public IEnumerable<string> GetAccessModifiers(string codeItemName)
    {
        if (!_memberCache.TryGetValue(codeItemName, out var member))
            return [];
        return member.IsLocal ? new[] { "local" } : new[] { "global" };
    }

    public IEnumerable<string> GetBaseTypes(string codeItemName) => [];
    public IEnumerable<string> GetAttributes(string codeItemName) => [];
    public string? GetRawDocumentation(string codeItemName) => null;
    public IEnumerable<CodeItem> GetNestedItems(string codeItemName) => [];
    
    public CodeLocation? GetCodeLocation(string codeItemName)
    {
        if (!_memberCache.TryGetValue(codeItemName, out var member))
            return null;

        return new CodeLocation
        {
            FilePath = FilePath ?? string.Empty,
            StartLine = 1,
            EndLine = 1
        };
    }

    private string ComputeNamespaceFromPath(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return string.Empty;

        var fullPath = Path.GetFullPath(path);
        var normalized = fullPath.Replace(Path.AltDirectorySeparatorChar, Path.DirectorySeparatorChar);
        var segments = normalized.Split(Path.DirectorySeparatorChar, StringSplitOptions.RemoveEmptyEntries).ToList();

        var markerIndex = segments.FindIndex(s => s.Equals("GuidingTurtle", StringComparison.OrdinalIgnoreCase));
        var startIndex = markerIndex >= 0 ? markerIndex + 1 : 1;
        if (startIndex >= segments.Count)
            return string.Empty;

        var slice = segments.Skip(startIndex).ToList();
        if (slice.Count == 0)
            return string.Empty;

        var fileSegment = slice[^1];
        var nameWithoutExt = Path.GetFileNameWithoutExtension(fileSegment);

        slice[^1] = nameWithoutExt;

        if (nameWithoutExt.Equals("init", StringComparison.OrdinalIgnoreCase))
            slice.RemoveAt(slice.Count - 1);

        return slice.Count == 0 ? string.Empty : string.Join('.', slice);
    }

    private class CodeMemberInfo
    {
        public required string Name { get; set; }
        public required string Type { get; set; }
        public bool IsLocal { get; set; }
        public string Parameters { get; set; } = string.Empty;
    }
}
