using IgdrasilEngine.Engine.Utils.Trees;
using Microsoft.ClearScript;

namespace IgdrasilEngine.Engine.Scripting.JS;

/// <summary>
/// JavaScript module interface for registering functions, values, classes, and enums to be used in JavaScript scripts.
/// </summary>
/// <param name="toHostTypeConverter">Function to convert a Type to a host object.</param>
public class JavaScriptModuleInterface(Func<Type, object> toHostTypeConverter) : IModuleInterface
{
    /// <summary>
    /// Tree structure to hold registered objects.
    /// </summary>
    private readonly PropertyBagTree _objects = new(PathSplitter, PathCombiner);

    /// <summary>
    /// Combines a collection of keys into a single path string.
    /// </summary>
    /// <param name="keys">Collection of keys to combine.</param>
    /// <returns>Combined path string.</returns>
    private static string PathCombiner(IEnumerable<string> keys) => string.Join(".", keys);
    /// <summary>
    /// Splits a path string into its constituent parts.
    /// </summary>
    /// <param name="path">Path string to split.</param>
    /// <returns>Enumerable of path parts.</returns>
    private static IEnumerable<string> PathSplitter(string path) => path.Split('.');
    /// <summary>
    /// Generates JavaScript code to export registered objects.
    /// </summary>
    internal string Generator =>
        string.Join(
            "\n",
            _objects.Branches
                .Select(key => $"export var {key} = import.meta.{key};")
                .Append("export default import.meta;")
        );
    /// <summary>
    /// Gets the context for the module interface.
    /// </summary>
    /// <param name="info">Document information.</param>
    /// <returns>Property bag tree representing the context.</returns>
    internal PropertyBagTree Context(DocumentInfo info) => _objects;
    
    /// <summary>
    /// Registers a function at the specified path.
    /// </summary>
    /// <param name="path">The path where the function will be registered.</param>
    /// <param name="function">The function delegate to register.</param>
    /// <returns>True if the function was successfully registered; otherwise, false.</returns>
    public bool RegisterFunction(string path, Delegate function) =>
        _objects.TryAdd(path, function);
    /// <summary>
    /// Registers a value at the specified path.
    /// </summary>
    /// <typeparam name="T">The type of the value to register.</typeparam>
    /// <param name="path">The path where the value will be registered.</param>
    /// <param name="value">The value to register.</param>
    /// <returns>True if the value was successfully registered; otherwise, false.</returns>
    public bool RegisterValue<T>(string path, T value) =>
        _objects.TryAdd(path, value);
    /// <summary>
    /// Registers a class at the specified path.
    /// </summary>
    /// <param name="path">The path where the class will be registered.</param>
    /// <param name="class">The class type to register.</param>
    /// <returns>True if the class was successfully registered; otherwise, false.</returns>
    public bool RegisterClass(string path, Type @class) =>
        _objects.TryAdd(path, toHostTypeConverter(@class));
    /// <summary>
    /// Unregisters an object at the specified path.
    /// </summary>
    /// <param name="path">The path of the object to unregister.</param>
    /// <returns>True if the object was successfully unregistered; otherwise, false.</returns>
    public bool Unregister(string path) => 
        _objects.Remove(path);
    /// <summary>
    /// Checks if an object exists at the specified path.
    /// </summary>
    /// <param name="path">The path to check for existence.</param>
    /// <returns>True if an object exists at the specified path; otherwise, false.</returns>
    public bool Has(string path) =>
        _objects.ContainsKey(path);
    /// <summary>
    /// Registers an enum at the specified path.
    /// </summary>
    /// <param name="path">The path where the enum will be registered.</param>
    /// <param name="enumType">The enum type to register.</param>
    /// <returns>True if the enum was successfully registered; otherwise, false.</returns>
    public bool RegisterEnum(string path, Type enumType) =>
        _objects.TryAdd(path, toHostTypeConverter(enumType));
    /// <summary>
    /// Gets the type validator for this module interface.
    /// </summary>
    /// <returns>Type validator instance if available; otherwise, null.</returns>
    public ITypeValidator? GetTypeValidator() => null;
}