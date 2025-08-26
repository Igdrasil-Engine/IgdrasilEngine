using System.Diagnostics.CodeAnalysis;

namespace IgdrasilEngine.Engine.Scripting;

public interface IScriptEngine<TResult, TInterface> : IDisposable where TInterface : IModuleInterface
{
    public IScript<TResult> Compile(string script);
    public TResult Evaluate(string script);
    public void Execute(string script);
    
    public void RegisterModule(Module<TInterface> module);
    
    public void SetValue<T>(string key, T value);
    public void DeleteValue<T>(string key);
    
    public T? GetValue<T>(string name);
    public bool TryGetValue<T>(string name, [NotNullWhen(true)] out T? value);
}