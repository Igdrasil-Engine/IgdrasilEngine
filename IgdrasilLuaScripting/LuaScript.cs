using System.Diagnostics.CodeAnalysis;
using NLua;

namespace IgdrasilEngine.Engine.Scripting.Lua;

public class LuaScript : IScript<object[]>
{
    private readonly NLua.Lua _lua;
    private readonly LuaFunction _func;
    public LuaScript(string script, KeraLua.Lua global)
    {
        _lua = new NLua.Lua(global);
        _func = _lua.LoadString(script, "script");
    }
    public object[] Evaluate() => _func.Call();
    public void Execute() => Evaluate();

    public void SetValue<T>(string name, T value) => _lua[name] = value;

    public void DeleteValue<T>(string name) => _lua[name] = null;

    public T? GetValue<T>(string name) => _lua[name] is T ? (T)_lua[name] : default;

    public bool TryGetValue<T>(string name, [NotNullWhen(true)] out T? value)
    {
        if (_lua[name] is T val)
        {
            value = val;
            return true;
        }
        value = default;
        return false;
    }

    public void Dispose()
    {
        _lua.Dispose();
        _func.Dispose();
    }
}