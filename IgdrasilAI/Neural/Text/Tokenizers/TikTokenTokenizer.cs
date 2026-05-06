using System.Collections.Concurrent;
using IgdrasilEngine.Engine.AI.Neural.Core;
using TiktokenSharp;

namespace IgdrasilEngine.Engine.AI.Neural.Text.Tokenizers;

/// <summary>
/// Токенизатор на основе TikToken (используется OpenAI).
/// Требует установки NuGet пакета: TiktokenSharp
/// </summary>
public class TikTokenTokenizer : ITokenizer
{
    private readonly string _modelName;
    private readonly TikToken _encoding;
    private readonly ITokenizerSpecialTokens _specialTokens;
    private static readonly ConcurrentDictionary<string, TikToken> EncodingCache = new();

    public string ComponentId { get; } = Guid.NewGuid().ToString();
    public string ComponentType => "Tokenizer";
    public NeuralComponentState State { get; private set; } = NeuralComponentState.Uninitialized;
    public INeuralComponentInfo ComponentInfo { get; }

    public int VocabularySize { get; }
    public ITokenizerSpecialTokens SpecialTokens => _specialTokens;

    public TikTokenTokenizer(string modelName = "cl100k_base", ITokenizerSpecialTokens? specialTokens = null, int vocabularySize = 0)
    {
        _modelName = modelName;
        _encoding = GetOrCreateEncoding(modelName);
        _specialTokens = specialTokens ?? new TokenizerSpecialTokens(1, 2, 0, 3);
        VocabularySize = vocabularySize;
        ComponentInfo = new TokenizerInfo($"TikToken-{modelName}", "1.0.0", vocabularySize, "BPE");
    }

    /// <summary>
    /// Создает токенизатор для конкретной модели OpenAI.
    /// </summary>
    public static TikTokenTokenizer ForModel(string model)
    {
        var encoding = model.ToLowerInvariant() switch
        {
            var m when m.Contains("gpt-4") => "cl100k_base",
            var m when m.Contains("gpt-3.5-turbo") => "cl100k_base",
            var m when m.Contains("text-davinci-003") => "p50k_base",
            var m when m.Contains("text-davinci-002") => "p50k_base",
            var m when m.Contains("code-") => "p50k_base",
            _ => "cl100k_base"
        };

        return new TikTokenTokenizer(encoding);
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
        try
        {
            var tokens = _encoding.Encode(text, new HashSet<string>());
            return Task.FromResult(tokens.ToArray());
        }
        catch
        {
            return Task.FromResult(Array.Empty<int>());
        }
    }

    public Task<string> DecodeAsync(int[] tokenIds, CancellationToken cancellationToken = default)
    {
        try
        {
            return Task.FromResult(_encoding.Decode(tokenIds.ToList()));
        }
        catch
        {
            return Task.FromResult(string.Empty);
        }
    }

    public Task<int> CountTokensAsync(string text)
    {
        try
        {
            var tokens = _encoding.Encode(text, new HashSet<string>());
            return Task.FromResult(tokens.Count);
        }
        catch
        {
            return Task.FromResult(EstimateTokenCount(text));
        }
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

    private static TikToken GetOrCreateEncoding(string encodingName)
    {
        return EncodingCache.GetOrAdd(encodingName, name =>
        {
            try
            {
                return TikToken.GetEncoding(name);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to initialize TikToken: {ex.Message}");
            }
        });
    }

    private static int EstimateTokenCount(string text)
    {
        if (string.IsNullOrEmpty(text)) return 0;
        var charCount = text.Length;
        var wordCount = text.Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).Length;
        return System.Math.Max(charCount / 4, (int)(wordCount * 1.3));
    }
}
