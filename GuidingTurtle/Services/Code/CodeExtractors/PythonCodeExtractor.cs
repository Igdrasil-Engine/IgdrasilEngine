using GuidingTurtle.Models.Code;
using IronPython.Hosting;
using Microsoft.Scripting.Hosting;

namespace GuidingTurtle.Services.Code.CodeExtractors;

/// <summary>
/// Экстрактор Python кода использующий IronPython для парсинга AST
/// Требует установки пакета: IronPython (>= 3.4.0)
/// </summary>
public class PythonCodeExtractor : ICodeExtractor
{
    private readonly string _sourceCode;
    private readonly ScriptEngine _engine;
    private readonly dynamic _ast;
    private readonly Dictionary<string, CodeMemberInfo> _memberCache = new();
    private readonly string _namespace;

    public string? FilePath { get; }

    public PythonCodeExtractor(string filePath)
    {
        FilePath = filePath;
        _sourceCode = File.ReadAllText(filePath);
        _engine = Python.CreateEngine();
        _ast = ParseWithAST();
        _namespace = ComputeNamespaceFromPath(filePath);
        ParseMembers();
    }

    public PythonCodeExtractor(string sourceCode, string fileName)
    {
        FilePath = fileName;
        _sourceCode = sourceCode;
        _engine = Python.CreateEngine();
        _ast = ParseWithAST();
        _namespace = ComputeNamespaceFromPath(fileName);
        ParseMembers();
    }

    private dynamic ParseWithAST()
    {
        var scope = _engine.CreateScope();
        
        // Import ast module
        _engine.Execute(@"
import ast
import sys

def parse_code(code):
    try:
        return ast.parse(code)
    except SyntaxError as e:
        return None

def get_classes(tree):
    classes = []
    for node in ast.walk(tree):
        if isinstance(node, ast.ClassDef):
            classes.append({
                'name': node.name,
                'bases': [get_name(base) for base in node.bases],
                'decorators': [get_name(dec) for dec in node.decorator_list],
                'lineno': node.lineno,
                'end_lineno': getattr(node, 'end_lineno', node.lineno),
                'docstring': ast.get_docstring(node)
            })
    return classes

def get_functions(tree):
    functions = []
    for node in ast.walk(tree):
        if isinstance(node, ast.FunctionDef) or isinstance(node, ast.AsyncFunctionDef):
            is_async = isinstance(node, ast.AsyncFunctionDef)
            params = []
            for arg in node.args.args:
                param_name = arg.arg
                annotation = get_annotation(arg.annotation) if arg.annotation else None
                params.append({'name': param_name, 'annotation': annotation})
            
            return_annotation = get_annotation(node.returns) if node.returns else None
            
            functions.append({
                'name': node.name,
                'is_async': is_async,
                'params': params,
                'return_annotation': return_annotation,
                'decorators': [get_name(dec) for dec in node.decorator_list],
                'lineno': node.lineno,
                'end_lineno': getattr(node, 'end_lineno', node.lineno),
                'docstring': ast.get_docstring(node)
            })
    return functions

def get_name(node):
    if isinstance(node, ast.Name):
        return node.id
    elif isinstance(node, ast.Attribute):
        return get_name(node.value) + '.' + node.attr
    elif isinstance(node, ast.Constant):
        return str(node.value)
    else:
        return str(type(node).__name__)

def get_annotation(node):
    if node is None:
        return None
    return get_name(node)
", scope);

        scope.SetVariable("source_code", _sourceCode);
        var parseResult = _engine.Execute("parse_code(source_code)", scope);
        
        if (parseResult == null)
            throw new InvalidOperationException("Failed to parse Python source code");

        return parseResult;
    }

    private void ParseMembers()
    {
        var scope = _engine.CreateScope();
        scope.SetVariable("tree", _ast);
        
        // Get classes
        var classes = _engine.Execute("get_classes(tree)", scope) as IEnumerable<object>;
        if (classes != null)
        {
            foreach (dynamic classInfo in classes)
            {
                var name = (string)classInfo["name"];
                _memberCache[name] = new CodeMemberInfo
                {
                    Name = name,
                    Type = "class",
                    Bases = classInfo["bases"] as IEnumerable<string> ?? [],
                    Decorators = classInfo["decorators"] as IEnumerable<string> ?? [],
                    LineNumber = (int)classInfo["lineno"],
                    EndLineNumber = (int)classInfo["end_lineno"],
                    Docstring = classInfo["docstring"] as string
                };
            }
        }

        // Get functions
        var functions = _engine.Execute("get_functions(tree)", scope) as IEnumerable<object>;
        if (functions != null)
        {
            foreach (dynamic funcInfo in functions)
            {
                var name = (string)funcInfo["name"];
                var isAsync = (bool)funcInfo["is_async"];
                
                _memberCache[name] = new CodeMemberInfo
                {
                    Name = name,
                    Type = isAsync ? "async_function" : "function",
                    IsAsync = isAsync,
                    Parameters = funcInfo["params"] as IEnumerable<dynamic> ?? [],
                    ReturnAnnotation = funcInfo["return_annotation"] as string,
                    Decorators = funcInfo["decorators"] as IEnumerable<string> ?? [],
                    LineNumber = (int)funcInfo["lineno"],
                    EndLineNumber = (int)funcInfo["end_lineno"],
                    Docstring = funcInfo["docstring"] as string
                };
            }
        }
    }

    public IEnumerable<CodeItem> ExtractCodeItems()
    {
        foreach (var member in _memberCache.Values.Where(m => m.Type == "class"))
        {
            yield return new CodeItem
            {
                Name = member.Name,
                Type = CodeItemType.Class,
                Namespace = _namespace,
                Signature = GetCodeItemSignature(member.Name),
                BaseTypes = member.Bases.ToList(),
                Location = GetCodeLocation(member.Name)
            };
        }
    }

    public Summary? TryGetCodeItemSummary(string codeItemName)
    {
        if (!_memberCache.TryGetValue(codeItemName, out var member))
            return null;

        if (string.IsNullOrWhiteSpace(member.Docstring))
            return null;

        return ParseDocstring(member.Docstring, member.Parameters);
    }

    public string GetCodeItemSignature(string codeItemName)
    {
        if (!_memberCache.TryGetValue(codeItemName, out var member))
            return string.Empty;

        if (member.Type == "class")
        {
            var bases = member.Bases.Any() ? $"({string.Join(", ", member.Bases)})" : "";
            return $"class {member.Name}{bases}";
        }

        if (member.Type.Contains("function"))
        {
            var asyncPrefix = member.IsAsync ? "async " : "";
            var paramList = string.Join(", ", member.Parameters.Select(p =>
            {
                dynamic param = p;
                var name = (string)param["name"];
                var annotation = param["annotation"] as string;
                return annotation != null ? $"{name}: {annotation}" : name;
            }));
            var returnType = member.ReturnAnnotation != null ? $" -> {member.ReturnAnnotation}" : "";
            return $"{asyncPrefix}def {member.Name}({paramList}){returnType}";
        }

        return string.Empty;
    }

    public string GetCodeItemDeclaration(string codeItemName)
    {
        return GetCodeItemSignature(codeItemName);
    }

    public IEnumerable<string> GetAccessModifiers(string codeItemName)
    {
        if (!_memberCache.TryGetValue(codeItemName, out var member))
            return [];

        if (member.Name.StartsWith("__") && !member.Name.EndsWith("__"))
            return ["private"];
        if (member.Name.StartsWith("_"))
            return ["protected"];
        
        return ["public"];
    }

    public IEnumerable<string> GetBaseTypes(string codeItemName)
    {
        if (!_memberCache.TryGetValue(codeItemName, out var member))
            return [];

        return member.Bases;
    }

    public IEnumerable<string> GetAttributes(string codeItemName)
    {
        if (!_memberCache.TryGetValue(codeItemName, out var member))
            return [];

        return member.Decorators.Select(d => $"@{d}");
    }

    public string? GetRawDocumentation(string codeItemName)
    {
        if (!_memberCache.TryGetValue(codeItemName, out var member))
            return null;

        return member.Docstring;
    }

    public IEnumerable<CodeItem> GetNestedItems(string codeItemName)
    {
        return [];
    }

    public CodeLocation? GetCodeLocation(string codeItemName)
    {
        if (!_memberCache.TryGetValue(codeItemName, out var member))
            return null;

        return new CodeLocation
        {
            FilePath = FilePath ?? string.Empty,
            StartLine = member.LineNumber,
            EndLine = member.EndLineNumber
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

        if (nameWithoutExt.Equals("__init__", StringComparison.OrdinalIgnoreCase) || nameWithoutExt.Equals("init", StringComparison.OrdinalIgnoreCase))
            slice.RemoveAt(slice.Count - 1);

        return slice.Count == 0 ? string.Empty : string.Join('.', slice);
    }

    private Summary ParseDocstring(string? docstring, IEnumerable<dynamic> parameters)
    {
        if (string.IsNullOrEmpty(docstring))
            return new Summary { Description = string.Empty };

        var lines = docstring.Split('\n').Select(l => l.Trim()).ToList();
        var description = new List<string>();
        var paramDict = new Dictionary<string, string>();
        var typeParamDict = new Dictionary<string, string>();
        string? returns = null;

        foreach (var line in lines)
        {
            if (line.StartsWith(":param") || line.Contains("Args:") || line.Contains("Parameters"))
            {
                var parts = line.Split(':');
                if (parts.Length >= 3)
                {
                    var paramName = parts[1].Replace("param", "").Trim();
                    paramDict[paramName] = parts[2].Trim();
                }
            }
            else if (line.StartsWith(":typeparam"))
            {
                var parts = line.Split(':');
                if (parts.Length >= 3)
                {
                    var typeParamName = parts[1].Replace("typeparam", "").Trim();
                    typeParamDict[typeParamName] = parts[2].Trim();
                }
            }
            else if (line.StartsWith(":return") || line.StartsWith("Returns:"))
            {
                returns = line.Split(':', 2).Last().Trim();
            }
            else
            {
                description.Add(line);
            }
        }

        return new Summary
        {
            Description = string.Join(" ", description).Trim(),
            Parameters = paramDict,
            TypeParameters = typeParamDict,
            Returns = returns
        };
    }

    private class CodeMemberInfo
    {
        public required string Name { get; set; }
        public required string Type { get; set; }
        public IEnumerable<string> Bases { get; set; } = [];
        public IEnumerable<string> Decorators { get; set; } = [];
        public bool IsAsync { get; set; }
        public IEnumerable<dynamic> Parameters { get; set; } = [];
        public string? ReturnAnnotation { get; set; }
        public int LineNumber { get; set; }
        public int EndLineNumber { get; set; }
        public string? Docstring { get; set; }
    }
}
