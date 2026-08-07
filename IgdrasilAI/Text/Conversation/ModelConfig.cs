using System.IO;

namespace IgdrasilEngine.Engine.AI.Text.Conversation;

/// <summary>
/// Конфигурация модели (локальной или удаленной).
/// </summary>
public record ModelConfig(
    string ModelName,
    string? Endpoint = null,
    string? ApiKey = null,
    int MaxTokens = 4096,
    int TimeoutSeconds = 120,
    int MaxRetries = 3,
    bool EnableStreaming = true,
    string? LocalPath = null,
    long ModelSize = 0,
    ModelQuantization? Quantization = null
)
{
    public static ModelConfig OpenAI(string modelName, string apiKey, int maxTokens = 4096) =>
        new(modelName, "https://api.openai.com/v1", apiKey, maxTokens);

    public static ModelConfig Anthropic(string modelName, string apiKey, int maxTokens = 4096) =>
        new(modelName, "https://api.anthropic.com/v1", apiKey, maxTokens);

    public static ModelConfig Local(string modelPath, int maxTokens = 2048, ModelQuantization? quantization = null) =>
        new(Path.GetFileName(modelPath), null, null, maxTokens, EnableStreaming: true, LocalPath: modelPath, Quantization: quantization);

    public static ModelConfig Torch(string modelName, string localPath, int maxTokens = 2048, ModelQuantization? quantization = null) =>
        new(modelName, null, null, maxTokens, EnableStreaming: true, LocalPath: localPath, Quantization: quantization);
}

/// <summary>
/// Опции генерации текста.
/// </summary>
public record GenerationOptions(
    float Temperature = 0.7f,
    float TopP = 0.9f,
    int TopK = 40,
    int? MaxNewTokens = null,
    string[]? StopSequences = null,
    float PresencePenalty = 0.0f,
    float FrequencyPenalty = 0.0f,
    float RepetitionPenalty = 1.0f,
    int? Seed = null
)
{
    public static GenerationOptions Default => new();
    public static GenerationOptions Greedy => new(Temperature: 0.0f, TopP: 1.0f, TopK: 1);
    public static GenerationOptions Creative => new(Temperature: 1.2f, TopP: 0.95f, TopK: 50);
    public static GenerationOptions Balanced => new(Temperature: 0.7f, TopP: 0.9f, TopK: 40);
}