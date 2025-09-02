using IgdrasilEngine.Engine.Utils.Trees;
using Microsoft.ClearScript;

namespace IgdrasilEngine.Engine.Scripting.JS;

public class JavaScriptModuleInterface(Func<Type, object> toHostTypeConverter) : IModuleInterface
{
    private readonly PropertyBagTree _objects = new(PathSplitter, PathCombiner);

    private static string PathCombiner(IEnumerable<string> keys) => string.Join(".", keys);
    private static IEnumerable<string> PathSplitter(string path) => path.Split('.');

    internal string Generator =>
        string.Join(
            "\n",
            _objects.Branches
                .Select(key => $"export var {key} = import.meta.{key};")
                .Append("export default import.meta;")
        );

    internal PropertyBagTree Context(DocumentInfo info) => _objects;
    

    public bool RegisterFunction(string path, Delegate function) =>
        _objects.TryAdd(path, function);

    public bool RegisterValue<T>(string path, T value) =>
        _objects.TryAdd(path, value);

    public bool RegisterClass(string path, Type @class) =>
        _objects.TryAdd(path, toHostTypeConverter(@class));

    public bool Unregister(string path) => 
        _objects.Remove(path);

    public bool Has(string path) =>
        _objects.ContainsKey(path);
}