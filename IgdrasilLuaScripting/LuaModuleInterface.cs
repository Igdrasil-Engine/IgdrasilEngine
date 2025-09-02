using IgdrasilEngine.Engine.Utils.Trees;

namespace IgdrasilEngine.Engine.Scripting.Lua;

public class LuaModuleInterface : IModuleInterface
{
    private readonly Tree<string, object?> _objects = new(PathSplitter, PathCombiner);
    private static string PathCombiner(IEnumerable<string> keys) => string.Join(".", keys);
    private static IEnumerable<string> PathSplitter(string path) => path.Split('.');
    
    internal Tree<string, object?> Module => _objects;


    public bool RegisterFunction(string path, Delegate function) =>
        _objects.TryAdd(path, function);

    public bool RegisterValue<T>(string path, T value) =>
        _objects.TryAdd(path, value);

    public bool RegisterClass(string path, Type @class) =>
        _objects.TryAdd(path, @class);

    public bool Unregister(string path) => 
        _objects.Remove(path);

    public bool Has(string path) => 
        _objects.ContainsKey(path);
    
}