using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace IgdrasilEngine.Engine.AI.Text.Conversation.RemoteModels;

/// <summary>
/// Language model implementation for Anthropic API (Claude models).
/// </summary>
public class AnthropicModel : ILanguageModel<string>
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly string _model;
    private readonly string _baseUrl;

    public event Action<string>? OnNextToken;

    /// <summary>
    /// Creates a new Anthropic model client.
    /// </summary>
    /// <param name="apiKey">Anthropic API key.</param>
    /// <param name="model">Model name (e.g., "claude-3-opus-20240229", "claude-3-sonnet-20240229").</param>
    /// <param name="baseUrl">Optional custom base URL (default: Anthropic API).</param>
    public AnthropicModel(string apiKey, string model = "claude-3-sonnet-20240229", string? baseUrl = null)
    {
        _apiKey = apiKey ?? throw new ArgumentNullException(nameof(apiKey));
        _model = model ?? throw new ArgumentNullException(nameof(model));
        _baseUrl = baseUrl ?? "https://api.anthropic.com/v1";

        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(_baseUrl),
            Timeout = TimeSpan.FromMinutes(5)
        };
        _httpClient.DefaultRequestHeaders.Add("x-api-key", _apiKey);
        _httpClient.DefaultRequestHeaders.Add("anthropic-version", "2023-06-01");
    }

    public Task StartGenerationAsync(IEnumerable<string> input)
    {
        return GenerateAsync(input);
    }

    public async Task<string> GenerateAsync(
        IEnumerable<string> messages, 
        int maxTokens = 512, 
        CancellationToken cancellationToken = default)
    {
        var request = new AnthropicRequest
        {
            Model = _model,
            Messages = messages.Select(m => new AnthropicMessage 
            { 
                Role = "user", 
                Content = m 
            }).ToList(),
            MaxTokens = maxTokens,
            Stream = true
        };

        var json = JsonSerializer.Serialize(request);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        using var response = await _httpClient.PostAsync("/messages", content, cancellationToken);
        response.EnsureSuccessStatusCode();

        var generatedText = new StringBuilder();
        
        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var reader = new StreamReader(stream);

        while (!reader.EndOfStream && !cancellationToken.IsCancellationRequested)
        {
            var line = await reader.ReadLineAsync(cancellationToken);
            if (string.IsNullOrWhiteSpace(line) || !line.StartsWith("data: "))
                continue;

            var data = line.Substring(6).Trim();
            if (data == "[DONE]")
                break;

            try
            {
                var chunk = JsonSerializer.Deserialize<AnthropicStreamResponse>(data);
                
                if (chunk?.Type == "content_block_delta" && chunk?.Delta?.Text != null)
                {
                    var text = chunk.Delta.Text;
                    generatedText.Append(text);
                    OnNextToken?.Invoke(text);
                }
            }
            catch (JsonException)
            {
                // Skip malformed JSON chunks
                continue;
            }
        }

        return generatedText.ToString();
    }

    // JSON DTOs for Anthropic API
    private class AnthropicRequest
    {
        [JsonPropertyName("model")]
        public string Model { get; set; } = "";

        [JsonPropertyName("messages")]
        public List<AnthropicMessage> Messages { get; set; } = new();

        [JsonPropertyName("max_tokens")]
        public int MaxTokens { get; set; }

        [JsonPropertyName("stream")]
        public bool Stream { get; set; }
    }

    private class AnthropicMessage
    {
        [JsonPropertyName("role")]
        public string Role { get; set; } = "user";

        [JsonPropertyName("content")]
        public string Content { get; set; } = "";
    }

    private class AnthropicStreamResponse
    {
        [JsonPropertyName("type")]
        public string? Type { get; set; }

        [JsonPropertyName("delta")]
        public AnthropicDelta? Delta { get; set; }
    }

    private class AnthropicDelta
    {
        [JsonPropertyName("text")]
        public string? Text { get; set; }
    }
}
