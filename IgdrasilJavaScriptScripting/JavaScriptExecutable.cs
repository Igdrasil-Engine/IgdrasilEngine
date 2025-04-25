using System.Diagnostics.CodeAnalysis;
using Microsoft.ClearScript;
using Microsoft.ClearScript.JavaScript;
using Microsoft.ClearScript.V8;

namespace IgdrasilEngine.Engine.Scripting.JS;

internal class JavaScriptExecutable : IScript<object>
{
    private readonly V8ScriptEngine _engine;
    private readonly V8Script _script;

    internal JavaScriptExecutable(V8ScriptEngine engine, string script)
    {
        _engine = engine;
        _script = _engine.Compile(script);
    }
    internal JavaScriptExecutable(V8ScriptEngine engine, DocumentInfo info, string script)
    {
        _engine = engine;
        _script = _engine.Compile(info, script);
    }

    public void Execute() => _engine.Execute(_script);
    public object Evaluate() => _engine.Evaluate(_script);

    public void RegisterModule(string moduleName, IModule module)
    {
        throw new NotImplementedException();
    }

    public void SetValue<T>(string name, T value) => _engine.Script[name] = value;

    public void DeleteValue<T>(string name) => _engine.Script[name] = null;

    public T? GetValue<T>(string name) => _engine.Script[name] is T value ? value : default;

    public bool TryGetValue<T>(string name, [NotNullWhen(true)] out T? value)
    {
        if (_engine.Script[name] is T val)
        {
            value = val;
            return true;
        }
        value = default;
        return false;
    }

    public void Dispose() => _script.Dispose();
}