namespace IgdrasilEngine.Engine.AI.Neural.Core;

/// <summary>
/// Базовый интерфейс для любого нейросетевого модуля
/// </summary>
public interface INeuralComponent : IDisposable
{
    /// <summary>
    /// Уникальный идентификатор компонента
    /// </summary>
    string ComponentId { get; }
    
    /// <summary>
    /// Тип компонента (Encoder, Decoder, Tokenizer, etc)
    /// </summary>
    string ComponentType { get; }
    
    /// <summary>
    /// Текущее состояние
    /// </summary>
    NeuralComponentState State { get; }
    
    /// <summary>
    /// Информация о компоненте
    /// </summary>
    INeuralComponentInfo ComponentInfo { get; }
    
    /// <summary>
    /// Инициализировать компонент
    /// </summary>
    Task InitializeAsync(CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Выгрузить компонент из памяти
    /// </summary>
    Task ShutdownAsync();
}

/// <summary>
/// Состояние компонента
/// </summary>
public enum NeuralComponentState
{
    /// <summary>
    /// Не инициализирован
    /// </summary>
    Uninitialized,
    
    /// <summary>
    /// В процессе инициализации
    /// </summary>
    Initializing,
    
    /// <summary>
    /// Готов к работе
    /// </summary>
    Ready,
    
    /// <summary>
    /// В процессе обработки
    /// </summary>
    Processing,
    
    /// <summary>
    /// Произошла ошибка
    /// </summary>
    Error,
    
    /// <summary>
    /// Выгружен
    /// </summary>
    Shutdown
}

/// <summary>
/// Информация о компоненте
/// </summary>
public interface INeuralComponentInfo
{
    /// <summary>
    /// Название
    /// </summary>
    string Name { get; }
    
    /// <summary>
    /// Описание
    /// </summary>
    string Description { get; }
    
    /// <summary>
    /// Версия
    /// </summary>
    Version Version { get; }
    
    /// <summary>
    /// Требования к памяти (MB)
    /// </summary>
    long MemoryRequirementsMB { get; }
    
    /// <summary>
    /// Поддерживает ли GPU
    /// </summary>
    bool SupportsGPU { get; }
}

/// <summary>
/// Реализация по умолчанию
/// </summary>
public record NeuralComponentInfo(
    string Name,
    string Description,
    Version Version,
    long MemoryRequirementsMB = 0,
    bool SupportsGPU = false
) : INeuralComponentInfo;
