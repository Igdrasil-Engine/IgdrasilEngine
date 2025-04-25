using System.Diagnostics.CodeAnalysis;

namespace IgdrasilEngine.Engine.Scripting;

public interface IScript<TResult> : IDisposable
{
    public void Execute();
    public TResult Evaluate();
    
    public void SetValue<T>(string key, T value);
    public void DeleteValue<T>(string key);
    
    public T? GetValue<T>(string name);
    public bool TryGetValue<T>(string name, [NotNullWhen(true)] out T? value);
}