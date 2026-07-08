using IgdrasilEngine.Engine.Scripting;
using Microsoft.Scripting.Hosting;

namespace IgdrasilPythonScript;

/// <summary>
/// Интерфейс модуля для Python скриптового движка.
/// </summary>
public class PythonModuleInterface : IModuleInterface
{
    private readonly ScriptScope _module;

    internal PythonModuleInterface(ScriptScope module) => _module = module;

    /// <summary>
    /// Регистрирует функцию в модуле.
    /// </summary>
    /// <param name="path">Путь для регистрации функции.</param>
    /// <param name="function">Делегат функции для регистрации.</param>
    /// <returns>Возвращает <c>true</c>, если функция успешно зарегистрирована, иначе <c>false</c>.</returns>
    public bool RegisterFunction(string path, Delegate function)
    {
        if (_module.ContainsVariable(path)) return false;
        _module.SetVariable(path, function);
        return true;
    }

    /// <summary>
    /// Регистрирует значение в модуле.
    /// </summary>
    /// <typeparam name="T">Тип значения.</typeparam>
    /// <param name="path">Путь для регистрации значения.</param>
    /// <param name="value">Значение для регистрации.</param>
    /// <returns>Возвращает <c>true</c>, если значение успешно зарегистрировано, иначе <c>false</c>.</returns>
    public bool RegisterValue<T>(string path, T value)
    {
        if (_module.ContainsVariable(path)) return false;
        _module.SetVariable(path, value);
        return true;
    }

    /// <summary>
    /// Регистрирует класс в модуле.
    /// </summary>
    /// <param name="path">Путь для регистрации класса.</param>
    /// <param name="class">Тип класса для регистрации.</param>
    /// <returns>Возвращает <c>true</c>, если класс успешно зарегистрирован, иначе <c>false</c>.</returns>
    public bool RegisterClass(string path, Type @class)
    {
        if (_module.ContainsVariable(path)) return false;
        _module.SetVariable(path, @class);
        return true;
    }

    /// <summary>
    /// Удаляет зарегистрированный объект из модуля.
    /// </summary>
    /// <param name="path">Путь зарегистрированного объекта для удаления.</param>
    /// <returns>Возвращает <c>true</c>, если объект успешно удален, иначе <c>false</c>.</returns>
    public bool Unregister(string path) => _module.RemoveVariable(path);

    /// <summary>
    /// Проверяет наличие зарегистрированного объекта в модуле.
    /// </summary>
    /// <param name="path">Путь зарегистрированного объекта для проверки.</param>
    /// <returns>Возвращает <c>true</c>, если объект зарегистрирован, иначе <c>false</c>.</returns>
    public bool Has(string path) => _module.ContainsVariable(path);

    /// <summary>
    /// Регистрирует перечисление в модуле.
    /// </summary>
    /// <param name="path">Путь для регистрации перечисления.</param>
    /// <param name="enumType">Тип перечисления для регистрации.</param>
    /// <returns>Возвращает <c>true</c>, если перечисление успешно зарегистрировано, иначе <c>false</c>.</returns>
    public bool RegisterEnum(string path, Type enumType)
    {
        if (_module.ContainsVariable(path)) return false;
        _module.SetVariable(path, enumType);
        return true;
    }
    /// <summary>
    /// Получает валидатор типов для модуля.
    /// </summary>
    /// <returns>Возвращает валидатор типов для модуля или <c>null</c>, если валидатор не установлен.</returns>
    public ITypeValidator? GetTypeValidator() => null;
}