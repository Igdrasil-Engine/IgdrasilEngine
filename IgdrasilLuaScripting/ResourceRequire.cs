using System.Reflection;

namespace IgdrasilEngine.Engine.Scripting.Lua;

/// <summary>
/// Allows requiring embedded Lua resources from specified paths.
/// </summary>
/// <param name="paths">The paths to search for embedded Lua resources.</param>
public class ResourceRequire(params string[] paths)
{
    /// <summary>
    /// The assembly containing the embedded resources.
    /// </summary>
    private static readonly Assembly Assembly;
    /// <summary>
    /// Static constructor to initialize the assembly field.
    /// </summary>
    static ResourceRequire() => Assembly = typeof(ResourceRequire).Assembly;

    /// <summary>
    /// Cache of registered modules.
    /// </summary>
    private readonly Dictionary<string, object> _modules = new();

    /// <summary>
    /// Registers a module to be available for requiring in Lua scripts.
    /// </summary>
    /// <param name="lua">The Lua state to register the module with.</param>
    /// <param name="module">The module to register.</param>
    public void RegisterModule(NLua.Lua lua, Module<LuaModuleInterface> module)
    {
        var moduleInterface = new LuaModuleInterface();
        module.Initialize(moduleInterface);
        _modules.Add(module.Name, module);
        // Load into cache
        var table = lua.GetTable("__cs_require_cache");
        table[module.Name] = moduleInterface.Module;
    }

    /// <summary>
    /// Unregisters a module, removing it from the Lua require cache.
    /// </summary>
    /// <param name="lua">The Lua state to unregister the module from.</param>
    /// <param name="module">The module to unregister.</param>
    public void UnregisterModule(NLua.Lua lua, Module<LuaModuleInterface> module)
    {
        _modules.Remove(module.Name);
        var table = lua.GetTable("__cs_require_cache");
        table[module.Name] = null;
    }
    
    /// <summary>
    /// Loads an embedded resource by searching through the provided paths.
    /// </summary>
    /// <param name="name">The name of the resource to load.</param>
    /// <param name="paths">The paths to search for the resource.</param>
    /// <returns>The content of the embedded resource, or null if not found.</returns>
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
    /// <summary>
    /// Loads an embedded resource by searching through the instance's paths.
    /// </summary>
    /// <param name="name">The name of the resource to load.</param>
    /// <returns>The content of the embedded resource, or null if not found.</returns>
    public string LoadEmbeddedResource(string name) => LoadEmbeddedResource(name, paths);

    /// <summary>
    /// Registers the custom require function in the given Lua state.
    /// </summary>
    /// <param name="lua">The Lua state to register the require function with.</param>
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

    /// <summary>
    /// Unregisters the custom require function from the given Lua state.
    /// </summary>
    /// <param name="lua">The Lua state to unregister the require function from.</param>
    public void Unregister(NLua.Lua lua)
    {
        lua.DoString(
            """
            require = __old_require
            __old_require = nil
            """,
            "unregister require"
        );
    }

    /// <summary>
    /// Reloads all registered modules into the Lua require cache.
    /// </summary>
    /// <param name="lua">The Lua state to reload the modules into.</param>
    public void ReloadModules(NLua.Lua lua)
    {
        var table = lua.GetTable("__cs_require_cache");
        foreach (var key in table.Keys) 
            table[key] = null;
        foreach (var (key, value) in _modules) 
            table[key] = value;
    }
}