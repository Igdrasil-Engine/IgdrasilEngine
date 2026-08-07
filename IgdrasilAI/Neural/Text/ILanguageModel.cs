using IgdrasilEngine.Engine.AI.Neural.Core;

namespace IgdrasilEngine.Engine.AI.Neural.Text;

/// <summary>
/// Интерфейс для Language Model
/// </summary>
public interface ILanguageModel : INeuralComponent
{
    /// <summary>
    /// Информация о модели
    /// </summary>
    ILLMModelInfo ModelInfo { get; }
    
    /// <summary>
    /// Загруженная модель (nullptr, если не загружена)
    /// </summary>
    ILoadedModel? LoadedModel { get; }
    
    /// <summary>
    /// Загрузить модель
    /// </summary>
    Task LoadModelAsync(string modelPath, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Выгрузить модель
    /// </summary>
    Task UnloadModelAsync();
    
    /// <summary>
    /// Предсказать следующий токен
    /// </summary>
    Task<int[]> PredictNextAsync(
        int[] tokenIds,
        int topK = 40,
        float topP = 0.95f,
        float temperature = 0.8f,
        CancellationToken cancellationToken = default
    );
    
    /// <summary>
    /// Streaming генерация текста
    /// </summary>
    IAsyncEnumerable<int> GenerateAsync(
        string prompt,
        int maxTokens = 100,
        GenerationConfig? config = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// Информация о LLM модели
/// </summary>
public interface ILLMModelInfo
{
    /// <summary>
    /// Название модели
    /// </summary>
    string ModelName { get; }
    
    /// <summary>
    /// Версия модели
    /// </summary>
    string ModelVersion { get; }
    
    /// <summary>
    /// Тип модели (GPT, Llama, Mistral, Phi и т.д.)
    /// </summary>
    string ModelType { get; }
    
    /// <summary>
    /// Размер модели (количество параметров)
    /// </summary>
    long ParameterCount { get; }
    
    /// <summary>
    /// Максимальный контекст (токены)
    /// </summary>
    int MaxContextLength { get; }
    
    /// <summary>
    /// Требуемая память (MB)
    /// </summary>
    long MemoryRequirementsMB { get; }
    
    /// <summary>
    /// Поддерживаемые языки
    /// </summary>
    IReadOnlyList<string> SupportedLanguages { get; }
}

/// <summary>
/// Конфигурация генерации текста
/// </summary>
public record GenerationConfig(
    int MaxTokens = 100,
    int TopK = 40,
    float TopP = 0.95f,
    float Temperature = 0.8f,
    float FrequencyPenalty = 0.0f,
    float PresencePenalty = 0.0f,
    int RepeatPenalty = 0,
    bool EarlyStop = false,
    int NumBeams = 1,
    string StopSequence = ""
);

/// <summary>
/// Информация о токене генерации
/// </summary>
public record GeneratedToken(
    int TokenId,
    string Text,
    float Confidence,
    TimeSpan Duration
);

/// <summary>
/// Реализация информации о LLM
/// </summary>
public record LLMModelInfo(
    string ModelName,
    string ModelVersion,
    string ModelType,
    long ParameterCount,
    int MaxContextLength,
    long MemoryRequirementsMB,
    IReadOnlyList<string>? SupportedLanguages = null
) : ILLMModelInfo
{
    public IReadOnlyList<string> SupportedLanguages { get; init; } = SupportedLanguages ?? new[] { "en", "ru" };
}
