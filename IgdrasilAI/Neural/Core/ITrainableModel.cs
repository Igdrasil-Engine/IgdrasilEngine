namespace IgdrasilEngine.Engine.AI.Neural.Core;

/// <summary>
/// Интерфейс для обучаемых моделей
/// </summary>
public interface ITrainableModel : ILoadedModel
{
    /// <summary>
    /// Конфигурация обучения
    /// </summary>
    ITrainingConfig TrainingConfig { get; }
    
    /// <summary>
    /// Текущая эпоха
    /// </summary>
    int CurrentEpoch { get; }
    
    /// <summary>
    /// Текущий шаг
    /// </summary>
    long CurrentStep { get; }
    
    /// <summary>
    /// Инициализировать обучение
    /// </summary>
    Task InitializeTrainingAsync(ITrainingConfig config, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Один шаг обучения
    /// </summary>
    Task<TrainingStepResult> TrainStepAsync(
        INeuralTensor input,
        INeuralTensor target,
        CancellationToken cancellationToken = default
    );
    
    /// <summary>
    /// Валидация на батче
    /// </summary>
    Task<ValidationResult> ValidateAsync(
        INeuralTensor input,
        INeuralTensor target,
        CancellationToken cancellationToken = default
    );
    
    /// <summary>
    /// Сохранить checkpoint
    /// </summary>
    Task SaveCheckpointAsync(string path, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Загрузить checkpoint
    /// </summary>
    Task LoadCheckpointAsync(string path, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// События
    /// </summary>
    event Action<TrainingStepResult>? OnTrainingStep;
    event Action<ValidationResult>? OnValidation;
    event Action<int>? OnEpochComplete;
}

/// <summary>
/// Конфигурация обучения
/// </summary>
public interface ITrainingConfig
{
    /// <summary>
    /// Learning rate
    /// </summary>
    float LearningRate { get; }
    
    /// <summary>
    /// Размер батча
    /// </summary>
    int BatchSize { get; }
    
    /// <summary>
    /// Количество эпох
    /// </summary>
    int NumEpochs { get; }
    
    /// <summary>
    /// Оптимизатор (Adam, SGD, AdamW, etc)
    /// </summary>
    string Optimizer { get; }
    
    /// <summary>
    /// Loss функция (MSE, CrossEntropy, etc)
    /// </summary>
    string LossFunction { get; }
    
    /// <summary>
    /// Частота валидации (каждые N шагов)
    /// </summary>
    int ValidationFrequency { get; }
    
    /// <summary>
    /// Частота сохранения checkpoint (каждые N шагов)
    /// </summary>
    int CheckpointFrequency { get; }
    
    /// <summary>
    /// Дополнительные гиперпараметры
    /// </summary>
    IReadOnlyDictionary<string, object> Hyperparameters { get; }
}

/// <summary>
/// Результат шага обучения
/// </summary>
public record TrainingStepResult(
    long Step,
    int Epoch,
    float Loss,
    float LearningRate,
    TimeSpan Duration,
    Dictionary<string, float>? Metrics = null
);

/// <summary>
/// Результат валидации
/// </summary>
public record ValidationResult(
    int Epoch,
    long Step,
    float ValidationLoss,
    Dictionary<string, float>? Metrics = null
);

/// <summary>
/// Стандартная конфигурация
/// </summary>
public class TrainingConfig : ITrainingConfig
{
    public float LearningRate { get; set; } = 1e-4f;
    public int BatchSize { get; set; } = 32;
    public int NumEpochs { get; set; } = 10;
    public string Optimizer { get; set; } = "Adam";
    public string LossFunction { get; set; } = "MSE";
    public int ValidationFrequency { get; set; } = 100;
    public int CheckpointFrequency { get; set; } = 1000;
    public IReadOnlyDictionary<string, object> Hyperparameters { get; set; } = new Dictionary<string, object>();
}
