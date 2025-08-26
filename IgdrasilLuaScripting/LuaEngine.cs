using System.Diagnostics.CodeAnalysis;

namespace IgdrasilEngine.Engine.Scripting.Lua;

public class LuaEngine : IScriptEngine<object[], LuaModuleInterface>
{
    private readonly NLua.Lua _lua = new();
    private readonly ResourceRequire _require = new();

    public LuaEngine() => _require.Register(_lua);

    public object[] Evaluate(string script) => _lua.DoString(script);
    public void Execute(string script) => Evaluate(script);

    public void RegisterModule(Module<LuaModuleInterface> module) => 
        _require.RegisterModule(_lua, module);

    public void UnregisterModule(Module<LuaModuleInterface> module) =>
        _require.UnregisterModule(_lua, module);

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

    public IScript<object[]> Compile(string script) => new LuaScript(script, _lua.State);

    public void Dispose() => _lua.Dispose();
}