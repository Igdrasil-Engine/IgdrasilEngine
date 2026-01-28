namespace IgdrasilEngine.Engine.Scripting;

/// <summary>
/// Интерфейс модуля скриптинга
/// </summary>
public interface IModuleInterface
{
    /// <summary>
    /// Регистрирует функцию в скриптинговом модуле
    /// </summary>
    /// <param name="path">Путь к функции</param>
    /// <param name="function">Делегат функции</param>
    /// <returns>Успешность регистрации</returns>
    public bool RegisterFunction(string path, Delegate function);
    /// <summary>
    /// Регистрирует значение в скриптинговом модуле
    /// </summary>
    /// <typeparam name="T">Тип значения</typeparam>
    /// <param name="path">Путь к значению</param>
    /// <param name="value">Значение</param>
    /// <returns>Успешность регистрации</returns>
    public bool RegisterValue<T>(string path, T value);
    /// <summary>
    /// Регистрирует класс в скриптинговом модуле
    /// </summary>
    /// <param name="path">Путь к классу</param>
    /// <param name="class">Тип класса</param>
    /// <returns>Успешность регистрации</returns>
    public bool RegisterClass(string path, Type @class);
    
    /// <summary>
    /// Удаляет регистрацию по пути
    /// </summary>
    /// <param name="path">Путь к регистрации</param>
    /// <returns>Успешность удаления</returns>
    public bool Unregister(string path);
    /// <summary>
    /// Проверяет наличие регистрации по пути
    /// </summary>
    /// <param name="path">Путь к регистрации</param>
    /// <returns>Наличие регистрации</returns>
    public bool Has(string path);
    
    /// <summary>
    /// Регистрирует перечисление в скриптинговом модуле
    /// </summary>
    /// <param name="path">Путь к перечислению</param>
    /// <param name="enumType">Тип перечисления</param>
    /// <returns>Успешность регистрации</returns>
    public bool RegisterEnum(string path, Type enumType);
    
    /// <summary>
    /// Получает валидатор типов для модуля
    /// </summary>
    /// <returns>Валидатор типов или null если валидация отключена</returns>
    public ITypeValidator? GetTypeValidator();
}