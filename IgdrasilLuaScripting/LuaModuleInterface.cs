using IgdrasilEngine.Engine.Utils.Trees;

namespace IgdrasilEngine.Engine.Scripting.Lua;

/// <summary>
/// Интерфейс модуля для Lua скриптового движка.
/// </summary>
public class LuaModuleInterface : IModuleInterface
{
    /// <summary>
    /// Дерево объектов модуля.
    /// </summary>
    private readonly Tree<string, object?> _objects = new(PathSplitter, PathCombiner);
    /// <summary>
    /// Комбинирует ключи в путь.
    /// </summary>
    /// <param name="keys">Ключи для комбинирования.</param>
    /// <returns>Объединенный путь.</returns>
    private static string PathCombiner(IEnumerable<string> keys) => string.Join(".", keys);
    /// <summary>
    /// Разделяет путь на ключи.
    /// </summary>
    /// <param name="path">Путь для разделения.</param>
    /// <returns>Ключи, полученные из пути.</returns>
    private static IEnumerable<string> PathSplitter(string path) => path.Split('.');
    /// <summary>
    /// Дерево объектов модуля.
    /// </summary>
    internal Tree<string, object?> Module => _objects;

    /// <summary>
    /// Регистрирует функцию в модуле.
    /// </summary>
    /// <param name="path">Путь для регистрации функции.</param>
    /// <param name="function">Делегат функции для регистрации.</param>
    /// <returns>Возвращает <c>true</c>, если функция успешно зарегистрирована, иначе <c>false</c>.</returns>
    public bool RegisterFunction(string path, Delegate function) =>
        _objects.TryAdd(path, function);

    /// <summary>
    /// Регистрирует значение в модуле.
    /// </summary>
    /// <typeparam name="T">Тип значения.</typeparam>
    /// <param name="path">Путь для регистрации значения.</param>
    /// <param name="value">Значение для регистрации.</param>
    /// <returns>Возвращает <c>true</c>, если значение успешно зарегистрировано, иначе <c>false</c>.</returns>
    public bool RegisterValue<T>(string path, T value) =>
        _objects.TryAdd(path, value);

    /// <summary>
    /// Регистрирует класс в модуле.
    /// </summary>
    /// <param name="path">Путь для регистрации класса.</param>
    /// <param name="class">Тип класса для регистрации.</param>
    /// <returns>Возвращает <c>true</c>, если класс успешно зарегистрирован, иначе <c>false</c>.</returns>
    public bool RegisterClass(string path, Type @class) =>
        _objects.TryAdd(path, @class);

    /// <summary>
    /// Удаляет зарегистрированный объект из модуля.
    /// </summary>
    /// <param name="path">Путь зарегистрированного объекта для удаления.</param>
    /// <returns>Возвращает <c>true</c>, если объект успешно удален, иначе <c>false</c>.</returns>
    public bool Unregister(string path) => 
        _objects.Remove(path);
    /// <summary>
    /// Проверяет наличие зарегистрированного объекта в модуле.
    /// </summary>
    /// <param name="path">Путь зарегистрированного объекта для проверки.</param>
    /// <returns>Возвращает <c>true</c>, если объект зарегистрирован, иначе <c>false</c>.</returns>
    public bool Has(string path) => 
        _objects.ContainsKey(path);

    /// <summary>
    /// Регистрирует перечисление в модуле.
    /// </summary>
    /// <param name="path">Путь для регистрации перечисления.</param>
    /// <param name="enumType">Тип перечисления для регистрации.</param>
    /// <returns>Возвращает <c>true</c>, если перечисление успешно зарегистрировано, иначе <c>false</c>.</returns>
    public bool RegisterEnum(string path, Type enumType) =>
        _objects.TryAdd(path, enumType);
    /// <summary>
    /// Получает валидатор типов для модуля.
    /// </summary>
    /// <returns>Возвращает валидатор типов для модуля или <c>null</c>, если валидатор не установлен.</returns>
    public ITypeValidator? GetTypeValidator() => null;
}