namespace IgdrasilEngine.Engine.AI.Neural.Core;

/// <summary>
/// Интерфейс оптимизатора для обучения нейросетей.
/// </summary>
public interface IOptimizer
{
    /// <summary>
    /// Имя оптимизатора (Adam, SGD, AdamW и т.д.).
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Текущий learning rate.
    /// </summary>
    float LearningRate { get; set; }

    /// <summary>
    /// Дополнительные гиперпараметры.
    /// </summary>
    IReadOnlyDictionary<string, object> Hyperparameters { get; }

    /// <summary>
    /// Инициализация оптимизатора.
    /// </summary>
    Task InitializeAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Применить градиенты к параметрам.
    /// </summary>
    Task ApplyGradientsAsync(
        INeuralTensor parameters,
        INeuralTensor gradients,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Сбросить внутреннее состояние оптимизатора.
    /// </summary>
    Task ResetStateAsync(CancellationToken cancellationToken = default);
}

/// <summary>
/// Базовая конфигурация оптимизатора.
/// </summary>
public record OptimizerConfig(
    string Name,
    float LearningRate,
    IReadOnlyDictionary<string, object>? Hyperparameters = null
)
{
    public IReadOnlyDictionary<string, object> Hyperparameters { get; init; } =
        Hyperparameters ?? new Dictionary<string, object>();
}
