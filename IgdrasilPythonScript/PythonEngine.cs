using System.Diagnostics.CodeAnalysis;
using IgdrasilEngine.Engine.Scripting;
using IgdrasilEngine.Engine.Scripting.Contexts;
using IronPython.Hosting;
using Microsoft.Scripting.Hosting;

namespace IgdrasilPythonScript;

public class PythonEngine : IScriptEngine<object, string, PythonModuleInterface>
{
    private readonly ScriptEngine _engine;

    internal event Action<string, bool, object?>? OnScopeChanged;
    internal ScriptScope Scope { get; }

    public PythonEngine()
    {
        _engine = Python.CreateEngine();
        Scope = _engine.CreateScope();
    }

    public string LanguageName => "Python";
    public IScript<object> Compile(string script) => new PythonScript(_engine.CreateScriptSourceFromString(script), this);

    public object Evaluate(string script) => _engine.Execute(script, Scope);

    public void Execute(string script) => Evaluate(script);

    public void RegisterModule(Module<PythonModuleInterface> module)
    {
        var moduleInterface = new PythonModuleInterface(_engine.CreateModule(module.Name));
        module.Initialize(moduleInterface);
    }

    public void SetValue<T>(string key, T value)
    {
        Scope.SetVariable(key, value);
        OnScopeChanged?.Invoke(key, false, value);
    }

    public void DeleteValue<T>(string key)
    {
        Scope.RemoveVariable(key);
        OnScopeChanged?.Invoke(key, true, null);
    }

    public T? GetValue<T>(string name) => Scope.GetVariable<T>(name);

    public bool TryGetValue<T>(string name, [NotNullWhen(true)] out T? value) => Scope.TryGetVariable(name, out value);

    public Task<IScript<object>> CompileAsync(string script, CancellationToken cancellationToken = default) =>
        Task.FromResult(Compile(script));

    public Task<object> EvaluateAsync(string script, CancellationToken cancellationToken = default) =>
        Task.FromResult(Evaluate(script));

    public Task ExecuteAsync(string script, CancellationToken cancellationToken = default)
    {
        Execute(script);
        return Task.CompletedTask;
    }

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
            var result = await EvaluateAsync(script, cancellationToken);
            return (true, result);
        }
        catch
        {
            return (false, null);
        }
    }

    public IScriptEngineProfiler? Profiler => null;
    public IScriptCache<object>? Cache => null;
    public IScriptDebugger? Debugger => null;
    
    public void Update(float deltaTime) { }

    public IScriptContext CreateContext() => new DefaultScriptContext();

    public bool RemoveContext(string contextId) => true;

    public IScriptContext? GetContext(string contextId) => null;

    public void Dispose() {}
}