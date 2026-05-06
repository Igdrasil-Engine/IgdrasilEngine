using IgdrasilEngine.Engine.AI.Neural.Core;

namespace IgdrasilEngine.Engine.AI.Neural.Text;

/// <summary>
/// Интерфейс для работы с текстовыми токенизаторами
/// </summary>
public interface ITokenizer : INeuralComponent
{
    /// <summary>
    /// Размер словаря (количество уникальных токенов)
    /// </summary>
    int VocabularySize { get; }
    
    /// <summary>
    /// Специальные токены
    /// </summary>
    ITokenizerSpecialTokens SpecialTokens { get; }
    
    /// <summary>
    /// Закодировать текст в токены
    /// </summary>
    Task<int[]> EncodeAsync(string text, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Декодировать токены в текст
    /// </summary>
    Task<string> DecodeAsync(int[] tokenIds, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Получить количество токенов в тексте (без encoding)
    /// </summary>
    Task<int> CountTokensAsync(string text);
    
    /// <summary>
    /// Закодировать несколько текстов (для batch обработки)
    /// </summary>
    Task<int[][]> EncodeBatchAsync(IEnumerable<string> texts, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Получить embedding вектор для токена (если поддерживается)
    /// </summary>
    Task<float[]?> GetTokenEmbeddingAsync(int tokenId);
}

/// <summary>
/// Специальные токены
/// </summary>
public interface ITokenizerSpecialTokens
{
    /// <summary>
    /// Токен начала строки
    /// </summary>
    int BosToken { get; }
    
    /// <summary>
    /// Токен конца строки
    /// </summary>
    int EosToken { get; }
    
    /// <summary>
    /// Токен неизвестного символа
    /// </summary>
    int UnknownToken { get; }
    
    /// <summary>
    /// Токен padding
    /// </summary>
    int PadToken { get; }
    
    /// <summary>
    /// Токен маскирования (для BERT-like моделей)
    /// </summary>
    int? MaskToken { get; }
    
    /// <summary>
    /// Кастомные специальные токены
    /// </summary>
    IReadOnlyDictionary<string, int> CustomTokens { get; }
}

/// <summary>
/// Реализация специальных токенов
/// </summary>
public record TokenizerSpecialTokens(
    int BosToken,
    int EosToken,
    int UnknownToken,
    int PadToken,
    int? MaskToken = null,
    IReadOnlyDictionary<string, int>? CustomTokens = null
) : ITokenizerSpecialTokens
{
    public IReadOnlyDictionary<string, int> CustomTokens { get; init; } = CustomTokens ?? new Dictionary<string, int>();
}

/// <summary>
/// Информация о токенизаторе
/// </summary>
public class TokenizerInfo : INeuralComponentInfo
{
    public string Name { get; }
    public Version Version { get; }
    public int VocabularySize { get; }
    public string Type { get; }  // "BPE", "WordPiece", "SentencePiece", etc
    
    public string Description => $"{Type} tokenizer with {VocabularySize} tokens";
    public long MemoryRequirementsMB => 100;
    public bool SupportsGPU => false;
    
    public TokenizerInfo(string name, string version, int vocabularySize, string type)
    {
        Name = name;
        Version = new Version(version);
        VocabularySize = vocabularySize;
        Type = type;
    }
}

/// <summary>
/// Результат токенизации с метаинформацией
/// </summary>
public record TokenizationResult(
    int[] TokenIds,
    string[] TokenStrings,
    int[][] CharacterOffsets,  // character positions for each token
    float[]? Confidences = null
);
