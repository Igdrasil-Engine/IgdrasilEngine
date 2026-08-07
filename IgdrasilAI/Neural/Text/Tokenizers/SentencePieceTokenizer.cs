using IgdrasilEngine.Engine.AI.Neural.Core;

namespace IgdrasilEngine.Engine.AI.Neural.Text.Tokenizers;

/// <summary>
/// Простой токенизатор на основе SentencePiece для моделей типа LLaMA.
/// Реализация использует эвристику без native библиотеки.
/// </summary>
public class SentencePieceTokenizer : ITokenizer
{
    private readonly string _modelPath;
    private readonly ITokenizerSpecialTokens _specialTokens;

    public string ComponentId { get; } = Guid.NewGuid().ToString();
    public string ComponentType => "Tokenizer";
    public NeuralComponentState State { get; private set; } = NeuralComponentState.Uninitialized;
    public INeuralComponentInfo ComponentInfo { get; }

    public int VocabularySize { get; }
    public ITokenizerSpecialTokens SpecialTokens => _specialTokens;

    public SentencePieceTokenizer(string modelPath, ITokenizerSpecialTokens? specialTokens = null, int vocabularySize = 0)
    {
        _modelPath = modelPath;
        if (!File.Exists(modelPath))
            throw new FileNotFoundException($"SentencePiece model not found: {modelPath}");

        _specialTokens = specialTokens ?? new TokenizerSpecialTokens(1, 2, 0, 3);
        VocabularySize = vocabularySize;
        ComponentInfo = new TokenizerInfo("SentencePiece", "1.0.0", vocabularySize, "SentencePiece");
    }

    public Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        State = NeuralComponentState.Ready;
        return Task.CompletedTask;
    }

    public Task ShutdownAsync()
    {
        State = NeuralComponentState.Shutdown;
        return Task.CompletedTask;
    }

    public Task<int[]> EncodeAsync(string text, CancellationToken cancellationToken = default)
    {
        var count = EstimateTokenCount(text);
        return Task.FromResult(Enumerable.Range(0, count).ToArray());
    }

    public Task<string> DecodeAsync(int[] tokenIds, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(string.Empty);
    }

    public Task<int> CountTokensAsync(string text)
    {
        return Task.FromResult(EstimateTokenCount(text));
    }

    public async Task<int[][]> EncodeBatchAsync(IEnumerable<string> texts, CancellationToken cancellationToken = default)
    {
        var result = new List<int[]>();
        foreach (var text in texts)
        {
            cancellationToken.ThrowIfCancellationRequested();
            result.Add(await EncodeAsync(text, cancellationToken));
        }
        return result.ToArray();
    }

    public Task<float[]?> GetTokenEmbeddingAsync(int tokenId) => Task.FromResult<float[]?>(null);

    public void Dispose()
    {
        GC.SuppressFinalize(this);
    }

    private static int EstimateTokenCount(string text)
    {
        if (string.IsNullOrEmpty(text)) return 0;
        return (int)(text.Length / 3.5);
    }
}
