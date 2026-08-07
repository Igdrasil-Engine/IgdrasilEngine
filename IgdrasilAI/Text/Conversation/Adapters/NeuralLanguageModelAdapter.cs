using CoreGenerationConfig = IgdrasilEngine.Engine.AI.Neural.Text.GenerationConfig;
using CoreLanguageModel = IgdrasilEngine.Engine.AI.Neural.Text.ILanguageModel;

namespace IgdrasilEngine.Engine.AI.Text.Conversation.Adapters;

/// <summary>
/// Адаптер, позволяющий использовать нейросетевой ILanguageModel в агентном интерфейсе.
/// </summary>
public class NeuralLanguageModelAdapter : ILanguageModel<string>
{
    private readonly CoreLanguageModel _model;
    private readonly Func<int, string> _tokenDecoder;
    private readonly int _maxTokens;
    private readonly CoreGenerationConfig? _config;

    public NeuralLanguageModelAdapter(
        CoreLanguageModel model,
        Func<int, string>? tokenDecoder = null,
        int maxTokens = 256,
        CoreGenerationConfig? config = null)
    {
        _model = model;
        _tokenDecoder = tokenDecoder ?? (id => $"[{id}]");
        _maxTokens = maxTokens;
        _config = config;
    }

    public event Action<string>? OnNextToken;

    public async Task StartGenerationAsync(IEnumerable<string> input)
    {
        var prompt = string.Join("\n", input);

        await foreach (var tokenId in _model.GenerateAsync(prompt, _maxTokens, _config))
        {
            var delta = _tokenDecoder(tokenId);
            OnNextToken?.Invoke(delta);
        }
    }
}