namespace IgdrasilEngine.Engine.AI.Neural.Core;

/// <summary>
/// Interface for backends that support model training
/// </summary>
public interface ITrainableBackend : INeuralBackend
{
    /// <summary>
    /// Check if the backend supports training
    /// </summary>
    bool SupportsTraining { get; }

    /// <summary>
    /// Initialize training for a loaded model
    /// </summary>
    Task<ITrainableModel> CreateTrainableModelAsync(ILoadedModel model, ITrainingConfig config);
}
