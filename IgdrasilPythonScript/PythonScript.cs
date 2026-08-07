using System.Diagnostics.CodeAnalysis;
using IgdrasilEngine.Engine.Scripting;
using Microsoft.Scripting.Hosting;

namespace IgdrasilPythonScript;

public class PythonScript : IScript<object>
{
    private readonly ScriptSource _source;
    private readonly ScriptScope _scope;

    internal PythonScript(ScriptSource source, PythonEngine engine)
    {
        _source = source;
        _scope = source.Engine.CreateScope();
        foreach (var name in engine.Scope.GetVariableNames())
            _scope.SetVariable(name, engine.Scope.GetVariable(name));
        engine.OnScopeChanged += (name, removed, value) =>
        {
            if (removed) _scope.RemoveVariable(name);
            else _scope.SetVariable(name, value);
        };
    }

    public void Dispose() { }
    
    public object Evaluate() => _source.Execute(_scope);
    public void Execute() => Evaluate();

    public void SetValue<T>(string key, T value) => _scope.SetVariable(key, value);

    public void DeleteValue<T>(string key) => _scope.RemoveVariable(key);

    public T? GetValue<T>(string name) => _scope.GetVariable<T>(name);

    public bool TryGetValue<T>(string name, [NotNullWhen(true)] out T? value) => _scope.TryGetVariable(name, out value);

    public Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        Execute();
        return Task.CompletedTask;
    }

    public Task<object> EvaluateAsync(CancellationToken cancellationToken = default) => 
        Task.FromResult(Evaluate());
}