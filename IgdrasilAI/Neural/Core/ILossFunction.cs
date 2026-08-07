namespace IgdrasilEngine.Engine.AI.Neural.Core;

/// <summary>
/// Тип редукции loss функции.
/// </summary>
public enum LossReduction
{
    None,
    Mean,
    Sum
}

/// <summary>
/// Интерфейс loss функции для обучения нейросетей.
/// </summary>
public interface ILossFunction
{
    /// <summary>
    /// Имя функции потерь (MSE, CrossEntropy, etc).
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Тип редукции loss.
    /// </summary>
    LossReduction Reduction { get; }

    /// <summary>
    /// Вычислить значение loss.
    /// </summary>
    Task<float> ComputeLossAsync(
        INeuralTensor predictions,
        INeuralTensor targets,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Вычислить градиент loss по предсказаниям.
    /// </summary>
    Task<INeuralTensor> ComputeGradientAsync(
        INeuralTensor predictions,
        INeuralTensor targets,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// Базовая конфигурация функции потерь.
/// </summary>
public record LossFunctionConfig(
    string Name,
    LossReduction Reduction = LossReduction.Mean,
    IReadOnlyDictionary<string, object>? Hyperparameters = null
)
{
    public IReadOnlyDictionary<string, object> Hyperparameters { get; init; } =
        Hyperparameters ?? new Dictionary<string, object>();
}
