namespace IgdrasilEngine.Engine.Scripting;

/// <summary>
/// Базовый класс для модулей скриптинга
/// </summary>
/// <typeparam name="TInterface">Тип интерфейса модуля</typeparam>
public abstract class Module<TInterface> where TInterface : IModuleInterface
{
    /// <summary>
    /// Имя модуля
    /// </summary>
    public abstract string Name { get; }
    
    /// <summary>
    /// Версия модуля
    /// </summary>
    public virtual string Version { get; } = "1.0.0";
    
    /// <summary>
    /// Описание модуля
    /// </summary>
    public virtual string? Description { get; }
    
    /// <summary>
    /// Порядок инициализации (меньшее значение = раньше)
    /// </summary>
    public virtual int InitializationOrder { get; } = 100;
    
    /// <summary>
    /// Инициализирует модуль
    /// </summary>
    /// <param name="moduleInterface">Интерфейс модуля</param>
    public abstract void Initialize(TInterface moduleInterface);
    
    /// <summary>
    /// Выполняется после инициализации модуля
    /// </summary>
    public virtual void OnInitialized() { }
    
    /// <summary>
    /// Выполняется при обновлении движка (если поддерживается)
    /// </summary>
    /// <param name="deltaTime">Время, прошедшее с последнего обновления в секундах</param>
    public virtual void Update(float deltaTime) { }
    
    /// <summary>
    /// Выполняется при завершении работы движка
    /// </summary>
    public virtual void Shutdown() { }
    
    /// <summary>
    /// Проверяет, может ли модуль быть загружен
    /// </summary>
    /// <returns>Результат проверки совместимости</returns>
    public virtual ModuleCompatibilityResult CheckCompatibility()
    {
        return ModuleCompatibilityResult.Compatible;
    }
}

/// <summary>
/// Результат проверки совместимости модуля
/// </summary>
public record ModuleCompatibilityResult
{
    /// <summary>
    /// Совместим ли модуль
    /// </summary>
    public bool IsCompatible { get; init; }
    
    /// <summary>
    /// Причина несовместимости (если применимо)
    /// </summary>
    public string? Reason { get; init; }
    
    /// <summary>
    /// Результат полной совместимости
    /// </summary>
    public static ModuleCompatibilityResult Compatible => new() { IsCompatible = true };
    
    /// <summary>
    /// Создает результат несовместимости
    /// </summary>
    public static ModuleCompatibilityResult Incompatible(string reason) =>
        new() { IsCompatible = false, Reason = reason };
}