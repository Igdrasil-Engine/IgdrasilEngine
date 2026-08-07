
namespace IgdrasilEngine.Engine.Scripting.Java;

public class JavaModuleInterface(Func<Type, object> toHostTypeConverter, ITypeValidator? typeValidator = null) : IModuleInterface
{
    private readonly Dictionary<string, object?> _entries = new(StringComparer.Ordinal);

    internal IReadOnlyDictionary<string, object?> Entries => _entries;

    public bool RegisterFunction(string path, Delegate function)
    {
        ArgumentException.ThrowIfNullOrEmpty(path);
        ArgumentNullException.ThrowIfNull(function);

        var validation = typeValidator?.ValidateMethod(function);
        if (validation is { IsValid: false })
        {
            return false;
        }

        _entries[path] = function;
        return true;
    }

    public bool RegisterValue<T>(string path, T value)
    {
        ArgumentException.ThrowIfNullOrEmpty(path);
        _entries[path] = value;
        return true;
    }

    public bool RegisterClass(string path, Type @class)
    {
        ArgumentException.ThrowIfNullOrEmpty(path);
        ArgumentNullException.ThrowIfNull(@class);

        var validation = typeValidator?.ValidateType(@class);
        if (validation is { IsValid: false })
        {
            return false;
        }

        _entries[path] = toHostTypeConverter(@class);
        return true;
    }

    public bool Unregister(string path)
    {
        ArgumentException.ThrowIfNullOrEmpty(path);
        return _entries.Remove(path);
    }

    public bool Has(string path)
    {
        ArgumentException.ThrowIfNullOrEmpty(path);
        return _entries.ContainsKey(path);
    }

    public bool RegisterEnum(string path, Type enumType)
    {
        ArgumentException.ThrowIfNullOrEmpty(path);
        ArgumentNullException.ThrowIfNull(enumType);

        if (!enumType.IsEnum)
        {
            return false;
        }

        _entries[path] = toHostTypeConverter(enumType);
        return true;
    }

    public ITypeValidator? GetTypeValidator() => typeValidator;
}
