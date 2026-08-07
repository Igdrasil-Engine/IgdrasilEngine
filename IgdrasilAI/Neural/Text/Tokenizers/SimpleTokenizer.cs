using IgdrasilEngine.Engine.AI.Neural.Core;

namespace IgdrasilEngine.Engine.AI.Neural.Text.Tokenizers;

/// <summary>
/// Простой токенизатор по пробелам (минимальная рабочая реализация).
/// </summary>
public class SimpleTokenizer : ITokenizer
{
    private readonly Dictionary<string, int> _tokenToId = new(StringComparer.Ordinal);
    private readonly List<string> _idToToken = new();
    private readonly ITokenizerSpecialTokens _specialTokens;

    public string ComponentId { get; } = Guid.NewGuid().ToString();
    public string ComponentType => "Tokenizer";
    public NeuralComponentState State { get; private set; } = NeuralComponentState.Uninitialized;
    public INeuralComponentInfo ComponentInfo { get; }

    public int VocabularySize => _tokenToId.Count;
    public ITokenizerSpecialTokens SpecialTokens => _specialTokens;

    public SimpleTokenizer(ITokenizerSpecialTokens? specialTokens = null)
    {
        _specialTokens = specialTokens ?? new TokenizerSpecialTokens(1, 2, 0, 3);
        ComponentInfo = new TokenizerInfo("SimpleTokenizer", "1.0.0", 0, "Simple");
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
        if (string.IsNullOrWhiteSpace(text))
            return Task.FromResult(Array.Empty<int>());

        var tokens = text.Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
        var ids = new int[tokens.Length];

        for (int i = 0; i < tokens.Length; i++)
        {
            var token = tokens[i];
            if (!_tokenToId.TryGetValue(token, out var id))
            {
                id = _idToToken.Count;
                _tokenToId[token] = id;
                _idToToken.Add(token);
            }
            ids[i] = id;
        }

        return Task.FromResult(ids);
    }

    public Task<string> DecodeAsync(int[] tokenIds, CancellationToken cancellationToken = default)
    {
        if (tokenIds.Length == 0)
            return Task.FromResult(string.Empty);

        var tokens = tokenIds.Select(id => id >= 0 && id < _idToToken.Count ? _idToToken[id] : "<UNK>");
        return Task.FromResult(string.Join(' ', tokens));
    }

    public Task<int> CountTokensAsync(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return Task.FromResult(0);

        var tokens = text.Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
        return Task.FromResult(tokens.Length);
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
}
