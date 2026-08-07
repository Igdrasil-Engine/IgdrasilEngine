using IgdrasilEngine.Engine.Scripting;
using IgdrasilEngine.Engine.Scripting.Exceptions;

namespace IgdrasilProjectTests.Tests.Unit;

/// <summary>
/// Тесты для профилера скриптов
/// </summary>
[TestFixture]
public class ScriptEngineProfilerTests
{
    private IScriptEngineProfiler _profiler = null!;

    [SetUp]
    public void SetUp()
    {
        _profiler = new MockScriptEngineProfiler();
    }

    [Test]
    public void GetCompilationStats_ReturnsNullForNonexistentScript()
    {
        var result = _profiler.GetCompilationStats("nonexistent");
        Assert.That(result, Is.Null);
    }

    [Test]
    public void GetExecutionStats_ReturnsNullForNonexistentScript()
    {
        var result = _profiler.GetExecutionStats("nonexistent");
        Assert.That(result, Is.Null);
    }

    [Test]
    public void GetTotalStats_ReturnsValidStatistics()
    {
        var stats = _profiler.GetTotalStats();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(stats, Is.Not.Null);
            Assert.That(stats.TotalCompiledScripts, Is.GreaterThan(0));
            Assert.That(stats.TotalExecutions, Is.GreaterThan(0));
        }
    }

    [Test]
    public void Reset_ClearsStatistics()
    {
        _profiler.Reset();
        var stats = _profiler.GetTotalStats();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(stats.TotalCompiledScripts, Is.Zero);
            Assert.That(stats.TotalExecutions, Is.Zero);
        }
    }
}

/// <summary>
/// Тесты для кеша скриптов
/// </summary>
[TestFixture]
public class ScriptCacheTests
{
    private IScriptCache<int> _cache = null!;
    private IScript<int> _mockScript = null!;

    [SetUp]
    public void SetUp()
    {
        _cache = new MockScriptCache<int>();
        _mockScript = new MockScript<int>();
    }

    [TearDown]
    public void TearDown()
    {
        _mockScript.Dispose();
    }

    [Test]
    public void Cache_StoresScript()
    {
        const string hash = "test_script";
        _cache.Cache(hash, _mockScript);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(_cache.Contains(hash), Is.True);
            Assert.That(_cache.CachedCount, Is.EqualTo(1));
        }
    }

    [Test]
    public void TryGetCached_ReturnsScriptWhenExists()
    {
        const string hash = "test_script";
        _cache.Cache(hash, _mockScript);
        
        var found = _cache.TryGetCached(hash, out var script);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(found, Is.True);
            Assert.That(_mockScript, Is.EqualTo(script));
        }
    }

    [Test]
    public void TryGetCached_ReturnsFalseWhenNotExists()
    {
        var found = _cache.TryGetCached("nonexistent", out var script);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(found, Is.False);
            Assert.That(script, Is.Null);
        }
    }

    [Test]
    public void Remove_DeletesScript()
    {
        var hash = "test_script";
        _cache.Cache(hash, _mockScript);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(_cache.Remove(hash), Is.True);
            Assert.That(_cache.Contains(hash), Is.False);
        }
    }

    [Test]
    public void Clear_RemovesAllScripts()
    {
        _cache.Cache("script1", _mockScript);
        _cache.Cache("script2", _mockScript);
        
        _cache.Clear();
        Assert.That(_cache.CachedCount,  Is.Zero);
    }
}

/// <summary>
/// Тесты для отладчика скриптов
/// </summary>
[TestFixture]
public class ScriptDebuggerTests
{
    private IScriptDebugger _debugger = null!;

    [SetUp]
    public void SetUp()
    {
        _debugger = new MockScriptDebugger();
    }

    [Test]
    public void IsEnabled_CanBeToggled()
    {
        _debugger.IsEnabled = true;
        Assert.That(_debugger.IsEnabled,  Is.True);
        
        _debugger.IsEnabled = false;
        Assert.That(_debugger.IsEnabled,  Is.False);
    }

    [Test]
    public void LastError_IsNullInitially()
    {
        Assert.That(_debugger.LastError, Is.Null);
    }

    [Test]
    public void ErrorHistory_IsEmptyInitially()
    {
        Assert.That(_debugger.ErrorHistory.Count, Is.Zero);
    }

    [Test]
    public void ClearHistory_RemovesAllErrors()
    {
        _debugger.LogDebugInfo("test");
        _debugger.ClearHistory();
        Assert.That(_debugger.ErrorHistory.Count, Is.Zero);
    }
}

/// <summary>
/// Тесты для валидатора типов
/// </summary>
[TestFixture]
public class TypeValidatorTests
{
    private ITypeValidator _validator = null!;

    [SetUp]
    public void SetUp()
    {
        _validator = new DefaultTypeValidator();
    }

    [Test]
    public void ValidateType_AcceptsPrimitiveTypes()
    {
        var result = _validator.ValidateType(typeof(int));
        Assert.That(result.IsValid, Is.True);
    }

    [Test]
    public void ValidateType_AcceptsString()
    {
        var result = _validator.ValidateType(typeof(string));
        Assert.That(result.IsValid, Is.True);
    }

    [Test]
    public void ValidateType_RejectNull()
    {
        var result = _validator.ValidateType(null!);
        Assert.That(result.IsValid, Is.False);
    }

    [Test]
    public void ValidateReturnType_AcceptsVoid()
    {
        var result = _validator.ValidateReturnType(typeof(void));
        Assert.That(result.IsValid, Is.True);
    }

    [Test]
    public void ValidateFunctionParameters_AcceptsSimpleDelegates()
    {
        Func<int, string> func = x => x.ToString();
        var result = _validator.ValidateFunctionParameters(func);
        Assert.That(result.IsValid, Is.True);
    }
}

/// <summary>
/// Тесты для исключений скриптинга
/// </summary>
[TestFixture]
public class ScriptExceptionTests
{
    [Test]
    public void ScriptCompilationException_FormatsMessageWithLineNumber()
    {
        var ex = new ScriptCompilationException("Syntax error", lineNumber: 10);
        Assert.That(ex.Message, Does.Contain("line 10"));
    }

    [Test]
    public void ScriptCompilationException_StoresSourceCode()
    {
        var source = "var x = 1;";
        var ex = new ScriptCompilationException("Error", scriptSource: source);
        Assert.That(source, Is.EqualTo(ex.ScriptSource));
    }

    [Test]
    public void ScriptExecutionException_FormatsMessageWithLineNumber()
    {
        var ex = new ScriptExecutionException("Runtime error", lineNumber: 5);
        Assert.That(ex.Message, Does.Contain("line 5"));
    }
}

/// <summary>
/// Тесты для контекста выполнения
/// </summary>
[TestFixture]
public class ScriptContextTests
{
    private IScriptContext _context = null!;

    [SetUp]
    public void SetUp()
    {
        _context = new MockScriptContext();
    }

    [TearDown]
    public void TearDown()
    {
        _context.Dispose();
    }

    [Test]
    public void SetValue_StoresValue()
    {
        _context.SetValue("key", 42);
        Assert.That(_context.ContainsKey("key"), Is.True);
    }

    [Test]
    public void GetValue_RetrievesValue()
    {
        _context.SetValue("x", 100);
        var value = _context.GetValue<int>("x");
        Assert.That(value,  Is.EqualTo(100));
    }

    [Test]
    public void RemoveValue_DeletesValue()
    {
        _context.SetValue("key", "value");
        _context.RemoveValue("key");
        Assert.That(_context.ContainsKey("key"),  Is.False);
    }

    [Test]
    public void Clear_RemovesAllValues()
    {
        _context.SetValue("a", 1);
        _context.SetValue("b", 2);
        _context.Clear();
        Assert.That(_context.Keys.Count(), Is.Zero);
    }
}

// Mock implementations for testing
internal class MockScriptEngineProfiler : IScriptEngineProfiler
{
    private readonly Dictionary<string, CompilationStatistics> _compilationStats = new();
    private readonly Dictionary<string, ExecutionStatistics> _executionStats = new();

    public CompilationStatistics? GetCompilationStats(string scriptHash) =>
        _compilationStats.TryGetValue(scriptHash, out var stats) ? stats : null;

    public ExecutionStatistics? GetExecutionStats(string scriptHash) =>
        _executionStats.TryGetValue(scriptHash, out var stats) ? stats : null;

    public ProfilerStatistics GetTotalStats() => new();

    public void Reset()
    {
        _compilationStats.Clear();
        _executionStats.Clear();
    }
}

internal class MockScriptCache<TResult> : IScriptCache<TResult>
{
    private readonly Dictionary<string, IScript<TResult>> _cache = new();

    public bool TryGetCached(string scriptHash, out IScript<TResult>? script) =>
        _cache.TryGetValue(scriptHash, out script);

    public void Cache(string scriptHash, IScript<TResult> script) =>
        _cache[scriptHash] = script;

    public bool Remove(string scriptHash) => _cache.Remove(scriptHash);

    public bool Contains(string scriptHash) => _cache.ContainsKey(scriptHash);

    public void Clear() => _cache.Clear();

    public int CachedCount => _cache.Count;
}

internal class MockScript<TResult> : IScript<TResult>
{
    public void Execute() { }
    public TResult Evaluate() => default!;
    public void SetValue<T>(string key, T value) { }
    public void DeleteValue<T>(string key) { }
    public T? GetValue<T>(string name) => default;
    public bool TryGetValue<T>(string name, out T? value)
    {
        value = default;
        return false;
    }
    public Task ExecuteAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
    public Task<TResult> EvaluateAsync(CancellationToken cancellationToken = default) => Task.FromResult(default(TResult)!);
    public void Dispose() { }
}

internal class MockScriptDebugger : IScriptDebugger
{
    public bool IsEnabled { get; set; }
    public ScriptError? LastError { get; private set; }
    public IReadOnlyList<ScriptError> ErrorHistory { get; } = new List<ScriptError>();
    public event EventHandler<ScriptErrorEventArgs>? OnScriptError;

    public void LogDebugInfo(string message) { }
    public void ClearHistory() { }
}

internal class MockScriptContext : IScriptContext
{
    private readonly Dictionary<string, object?> _values = new();

    public string ContextId => "mock_context";

    public T? GetValue<T>(string key) =>
        _values.TryGetValue(key, out var value) ? (T?)value : default;

    public void SetValue<T>(string key, T value) =>
        _values[key] = value;

    public bool RemoveValue(string key) => _values.Remove(key);

    public bool ContainsKey(string key) => _values.ContainsKey(key);

    public void Clear() => _values.Clear();

    public IEnumerable<string> Keys => _values.Keys;

    public void Dispose() { }
}
