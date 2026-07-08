using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;
using IgdrasilEngine.Engine.Scripting;

namespace IgdrasilEngine.Engine.Scripting.Java;

public sealed class JavaSourceEngine : IScriptEngine<object, string, JavaModuleInterface>
{
    private static readonly Regex JavaTypeNameRegex =
        new(@"\b(?:public\s+)?(?:final\s+|abstract\s+)?(?:class|interface|enum|record)\s+(?<name>[A-Za-z_][A-Za-z0-9_]*)",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);

    private readonly JavaEngine _artifactEngine;

    public JavaSourceEngine(string name, JavaSourceLanguage language = JavaSourceLanguage.Java)
    {
        ArgumentException.ThrowIfNullOrEmpty(name);
        if (language != JavaSourceLanguage.Java && language != JavaSourceLanguage.Kotlin)
        {
            throw new NotSupportedException($"Unsupported source language '{language}'.");
        }

        Name = name;
        SourceLanguage = language;
        _artifactEngine = new JavaEngine(name);
    }

    public string Name { get; }

    public JavaSourceLanguage SourceLanguage { get; }

    public string LanguageName => SourceLanguage.ToString();

    public IScript<object> Compile(string script)
    {
        ArgumentException.ThrowIfNullOrEmpty(script);
        return new JavaSourceExecutable(this, script);
    }

    public object Evaluate(string script)
    {
        ArgumentException.ThrowIfNullOrEmpty(script);

        if (TryResolveRegisteredMember(script, out var registeredValue))
        {
            return registeredValue!;
        }

        if (LooksLikeCompilationUnit(script))
        {
            return EvaluateCompilationUnit(script);
        }

        return EvaluateSnippet(script);
    }

    public void Execute(string script)
    {
        ArgumentException.ThrowIfNullOrEmpty(script);

        if (TryExecuteRegisteredMember(script))
        {
            return;
        }

        if (LooksLikeCompilationUnit(script))
        {
            ExecuteCompilationUnit(script);
            return;
        }

        ExecuteSnippet(script);
    }

    public void RegisterModule(Module<JavaModuleInterface> module) => _artifactEngine.RegisterModule(module);

    public void SetValue<T>(string key, T value) => _artifactEngine.SetValue(key, value);

    public void DeleteValue<T>(string key) => _artifactEngine.DeleteValue<T>(key);

    public T? GetValue<T>(string name) => _artifactEngine.GetValue<T>(name);

    public bool TryGetValue<T>(string name, [NotNullWhen(true)] out T? value) => _artifactEngine.TryGetValue(name, out value);

    public Task<IScript<object>> CompileAsync(string script, CancellationToken cancellationToken = default) =>
        Task.FromResult(Compile(script));

    public Task<object> EvaluateAsync(string script, CancellationToken cancellationToken = default) =>
        Task.Run(() => Evaluate(script), cancellationToken);

    public Task ExecuteAsync(string script, CancellationToken cancellationToken = default) =>
        Task.Run(() => Execute(script), cancellationToken);

    public bool TryEvaluate(string script, [NotNullWhen(true)] out object? result)
    {
        try
        {
            result = Evaluate(script);
            return true;
        }
        catch
        {
            result = null;
            return false;
        }
    }

    public async Task<(bool Success, object? Result)> TryEvaluateAsync(string script, CancellationToken cancellationToken = default)
    {
        try
        {
            return (true, await EvaluateAsync(script, cancellationToken));
        }
        catch
        {
            return (false, null);
        }
    }

    public IScriptEngineProfiler? Profiler => _artifactEngine.Profiler;

    public IScriptCache<object>? Cache => _artifactEngine.Cache;

    public IScriptDebugger? Debugger => _artifactEngine.Debugger;

    public void Update(float deltaTime) => _artifactEngine.Update(deltaTime);

    public IScriptContext CreateContext() => _artifactEngine.CreateContext();

    public bool RemoveContext(string contextId) => _artifactEngine.RemoveContext(contextId);

    public IScriptContext? GetContext(string contextId) => _artifactEngine.GetContext(contextId);

    public void Dispose()
    {
        _artifactEngine.Dispose();
        GC.SuppressFinalize(this);
    }

    private object EvaluateCompilationUnit(string sourceCode)
    {
        var fileName = InferSourceFileName(sourceCode);
        return SourceLanguage switch
        {
            JavaSourceLanguage.Java => _artifactEngine.EvaluateJavaSource(sourceCode, fileName),
            JavaSourceLanguage.Kotlin => _artifactEngine.EvaluateKotlinSource(sourceCode, fileName),
            _ => throw new NotSupportedException($"Unsupported source language '{SourceLanguage}'.")
        };
    }

    private void ExecuteCompilationUnit(string sourceCode)
    {
        var fileName = InferSourceFileName(sourceCode);
        switch (SourceLanguage)
        {
            case JavaSourceLanguage.Java:
                _artifactEngine.ExecuteJavaSource(sourceCode, fileName);
                break;
            case JavaSourceLanguage.Kotlin:
                _artifactEngine.ExecuteKotlinSource(sourceCode, fileName);
                break;
            default:
                throw new NotSupportedException($"Unsupported source language '{SourceLanguage}'.");
        }
    }

    private object EvaluateSnippet(string script)
    {
        var compilationUnit = BuildSnippetCompilationUnit(script, returnsValue: true);

        return SourceLanguage switch
        {
            JavaSourceLanguage.Java => _artifactEngine.EvaluateJavaSource(compilationUnit.SourceCode, compilationUnit.FileName),
            JavaSourceLanguage.Kotlin => _artifactEngine.EvaluateKotlinSource(compilationUnit.SourceCode, compilationUnit.FileName),
            _ => throw new NotSupportedException($"Unsupported source language '{SourceLanguage}'.")
        };
    }

    private void ExecuteSnippet(string script)
    {
        var compilationUnit = BuildSnippetCompilationUnit(script, returnsValue: false);

        switch (SourceLanguage)
        {
            case JavaSourceLanguage.Java:
                _artifactEngine.ExecuteJavaSource(compilationUnit.SourceCode, compilationUnit.FileName);
                break;
            case JavaSourceLanguage.Kotlin:
                _artifactEngine.ExecuteKotlinSource(compilationUnit.SourceCode, compilationUnit.FileName);
                break;
            default:
                throw new NotSupportedException($"Unsupported source language '{SourceLanguage}'.");
        }
    }

    private bool TryResolveRegisteredMember(string script, [NotNullWhen(true)] out object? value)
    {
        try
        {
            value = _artifactEngine.Evaluate(script);
            return true;
        }
        catch (NotSupportedException)
        {
            value = null;
            return false;
        }
    }

    private bool TryExecuteRegisteredMember(string script)
    {
        try
        {
            _artifactEngine.Execute(script);
            return true;
        }
        catch (NotSupportedException)
        {
            return false;
        }
    }

    private bool LooksLikeCompilationUnit(string script)
    {
        var trimmed = script.TrimStart();
        return trimmed.StartsWith("package ", StringComparison.Ordinal)
               || trimmed.StartsWith("import ", StringComparison.Ordinal)
               || trimmed.Contains(" class ", StringComparison.Ordinal)
               || trimmed.Contains(" interface ", StringComparison.Ordinal)
               || trimmed.Contains(" enum ", StringComparison.Ordinal)
               || trimmed.Contains(" record ", StringComparison.Ordinal)
               || trimmed.StartsWith("class ", StringComparison.Ordinal)
               || trimmed.StartsWith("interface ", StringComparison.Ordinal)
               || trimmed.StartsWith("enum ", StringComparison.Ordinal)
               || trimmed.StartsWith("record ", StringComparison.Ordinal)
               || trimmed.StartsWith("object ", StringComparison.Ordinal)
               || trimmed.StartsWith("fun ", StringComparison.Ordinal);
    }

    private string InferSourceFileName(string sourceCode)
    {
        if (SourceLanguage == JavaSourceLanguage.Kotlin)
        {
            return $"Script_{Guid.NewGuid():N}.kt";
        }

        var match = JavaTypeNameRegex.Match(sourceCode);
        var typeName = match.Success
            ? match.Groups["name"].Value
            : $"Script_{Guid.NewGuid():N}";

        return $"{typeName}.java";
    }

    private GeneratedCompilationUnit BuildSnippetCompilationUnit(string script, bool returnsValue)
    {
        var body = BuildSnippetBody(script, returnsValue);
        var typeName = $"Snippet_{Guid.NewGuid():N}";
        var fileName = SourceLanguage == JavaSourceLanguage.Kotlin
            ? $"{typeName}.kt"
            : $"{typeName}.java";

        var sourceCode = SourceLanguage switch
        {
            JavaSourceLanguage.Java => $$"""
                package igdrasil.generated;

                public final class {{typeName}} {
                    private {{typeName}}() {
                    }

                    public static {{(returnsValue ? "Object" : "void")}} run() {
                {{IndentBody(body, "        ")}}
                    }
                }
                """,
            JavaSourceLanguage.Kotlin => $$"""
                package igdrasil.generated

                object {{typeName}} {
                    @JvmStatic
                    fun run(): {{(returnsValue ? "Any?" : "Unit")}} {
                {{IndentBody(body, "        ")}}
                    }
                }
                """,
            _ => throw new NotSupportedException($"Unsupported source language '{SourceLanguage}'.")
        };

        return new GeneratedCompilationUnit(fileName, sourceCode);
    }

    private string BuildSnippetBody(string script, bool returnsValue)
    {
        var trimmed = script.Trim();
        if (string.IsNullOrWhiteSpace(trimmed))
        {
            return returnsValue ? "return null;" : "return;";
        }

        if (!returnsValue)
        {
            return EnsureStatementTerminator(trimmed);
        }

        if (ContainsReturnStatement(trimmed))
        {
            return trimmed;
        }

        if (trimmed.EndsWith(";", StringComparison.Ordinal))
        {
            return $"{trimmed}{Environment.NewLine}return null;";
        }

        return $"return {trimmed};";
    }

    private static bool ContainsReturnStatement(string script) =>
        script.Contains("return ", StringComparison.Ordinal)
        || script.Contains("return;", StringComparison.Ordinal);

    private static string EnsureStatementTerminator(string script) =>
        script.EndsWith(";", StringComparison.Ordinal) ? script : $"{script};";

    private static string IndentBody(string body, string indent)
    {
        var lines = body.Replace("\r\n", "\n", StringComparison.Ordinal).Split('\n');
        return string.Join(Environment.NewLine, lines.Select(line => $"{indent}{line}"));
    }

    private sealed record GeneratedCompilationUnit(string FileName, string SourceCode);

    private sealed class JavaSourceExecutable(JavaSourceEngine engine, string script) : IScript<object>
    {
        private readonly Dictionary<string, object?> _localValues = new(StringComparer.Ordinal);

        public void Execute() => _ = Evaluate();

        public object Evaluate()
        {
            if (_localValues.TryGetValue(script, out var localValue))
            {
                return localValue!;
            }

            return engine.Evaluate(script);
        }

        public void SetValue<T>(string key, T value)
        {
            ArgumentException.ThrowIfNullOrEmpty(key);
            _localValues[key] = value;
        }

        public void DeleteValue<T>(string key)
        {
            ArgumentException.ThrowIfNullOrEmpty(key);
            _localValues.Remove(key);
        }

        public T? GetValue<T>(string name)
        {
            ArgumentException.ThrowIfNullOrEmpty(name);

            if (_localValues.TryGetValue(name, out var localValue) && localValue is T typedLocalValue)
            {
                return typedLocalValue;
            }

            return engine.GetValue<T>(name);
        }

        public bool TryGetValue<T>(string name, [NotNullWhen(true)] out T? value)
        {
            ArgumentException.ThrowIfNullOrEmpty(name);

            if (_localValues.TryGetValue(name, out var localValue) && localValue is T typedLocalValue)
            {
                value = typedLocalValue;
                return true;
            }

            return engine.TryGetValue(name, out value);
        }

        public Task ExecuteAsync(CancellationToken cancellationToken = default) =>
            Task.Run(Execute, cancellationToken);

        public Task<object> EvaluateAsync(CancellationToken cancellationToken = default) =>
            Task.Run(Evaluate, cancellationToken);

        public void Dispose()
        {
            _localValues.Clear();
            GC.SuppressFinalize(this);
        }
    }
}
