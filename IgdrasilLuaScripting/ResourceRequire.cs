using System.Reflection;

namespace IgdrasilEngine.Engine.Scripting.Lua;

public class ResourceRequire(params string[] paths)
{
    private static readonly Assembly Assembly;
    static ResourceRequire() => Assembly = typeof(ResourceRequire).Assembly;

    private readonly Dictionary<string, object> _modules = new();

    public void RegisterModule(NLua.Lua lua, Module<LuaModuleInterface> module)
    {
        var moduleInterface = new LuaModuleInterface();
        module.Initialize(moduleInterface);
        _modules.Add(module.Name, module);
        // Load into cache
        var table = lua.GetTable("__cs_require_cache");
        table[module.Name] = moduleInterface.Module;
    }

    public void UnregisterModule(NLua.Lua lua, Module<LuaModuleInterface> module)
    {
        _modules.Remove(module.Name);
        var table = lua.GetTable("__cs_require_cache");
        table[module.Name] = null;
    }
    
    
    public static string LoadEmbeddedResource(string name, params string[] paths)
    {
        foreach (var path in paths)
        {
            var resourceName = path.Replace("?", name);
            using var stream = Assembly.GetManifestResourceStream(resourceName);
            if (stream == null) continue;
            using var reader = new StreamReader(stream);
            return reader.ReadToEnd();
        }
        return null;
    }
    public string LoadEmbeddedResource(string name) => LoadEmbeddedResource(name, paths);

    public void Register(NLua.Lua lua)
    {
        lua.RegisterFunction("cs_require",
            typeof(ResourceRequire).GetMethod(nameof(LoadEmbeddedResource),
                BindingFlags.Static | BindingFlags.Public)
        );
        lua["__paths"] = paths;
        lua.DoString(
            """
            __cs_require_cache = {}
            __old_require = require
            function require(name)
                if __cs_require_cache[name] then return __cs_require_cache[name] end
                local chunk = cs_require(name, __paths)
                if not chunk then 
                    return __old_require(name) 
                end
                local result = load(chunk)()
                __cs_require_cache[name] = result or true
                return __cs_require_cache[name]
            end
            """,
            "register require"
        );
        ReloadModules(lua);
    }

    public void Unregister(NLua.Lua lua)
    {
        lua.DoString(
            """
            require = __old_require
            __old_require = None
            """,
            "unregister require"
        );
    }

    public void ReloadModules(NLua.Lua lua)
    {
        var table = lua.GetTable("__cs_require_cache");
        foreach (var key in table.Keys) 
            table[key] = null;
        foreach (var (key, value) in _modules) 
            table[key] = value;
    }
}