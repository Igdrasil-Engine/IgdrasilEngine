using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace IgdrasilEngine.Engine.AI.Text.Conversation.RemoteModels;

/// <summary>
/// Language model implementation for OpenAI API (GPT-3.5, GPT-4, etc.).
/// </summary>
public class OpenAIModel : ILanguageModel<string>
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly string _model;
    private readonly string _baseUrl;

    public event Action<string>? OnNextToken;

    /// <summary>
    /// Creates a new OpenAI model client.
    /// </summary>
    /// <param name="apiKey">OpenAI API key.</param>
    /// <param name="model">Model name (e.g., "gpt-3.5-turbo", "gpt-4").</param>
    /// <param name="baseUrl">Optional custom base URL (default: OpenAI API).</param>
    public OpenAIModel(string apiKey, string model = "gpt-3.5-turbo", string? baseUrl = null)
    {
        _apiKey = apiKey ?? throw new ArgumentNullException(nameof(apiKey));
        _model = model ?? throw new ArgumentNullException(nameof(model));
        _baseUrl = baseUrl ?? "https://api.openai.com/v1";

        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(_baseUrl),
            Timeout = TimeSpan.FromMinutes(5)
        };
        _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");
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
        var request = new OpenAIRequest
        {
            Model = _model,
            Messages = messages.Select(m => new OpenAIMessage { Content = m }).ToList(),
            MaxTokens = maxTokens,
            Stream = true
        };

        var json = JsonSerializer.Serialize(request);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        using var response = await _httpClient.PostAsync("/chat/completions", content, cancellationToken);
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
                var chunk = JsonSerializer.Deserialize<OpenAIStreamResponse>(data);
                var delta = chunk?.Choices?.FirstOrDefault()?.Delta?.Content;

                if (!string.IsNullOrEmpty(delta))
                {
                    generatedText.Append(delta);
                    OnNextToken?.Invoke(delta);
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

    // JSON DTOs for OpenAI API
    private class OpenAIRequest
    {
        [JsonPropertyName("model")]
        public string Model { get; set; } = "";

        [JsonPropertyName("messages")]
        public List<OpenAIMessage> Messages { get; set; } = new();

        [JsonPropertyName("max_tokens")]
        public int MaxTokens { get; set; }

        [JsonPropertyName("stream")]
        public bool Stream { get; set; }
    }

    private class OpenAIMessage
    {
        [JsonPropertyName("role")]
        public string Role { get; set; } = "user";

        [JsonPropertyName("content")]
        public string Content { get; set; } = "";
    }

    private class OpenAIStreamResponse
    {
        [JsonPropertyName("choices")]
        public List<OpenAIChoice>? Choices { get; set; }
    }

    private class OpenAIChoice
    {
        [JsonPropertyName("delta")]
        public OpenAIDelta? Delta { get; set; }
    }

    private class OpenAIDelta
    {
        [JsonPropertyName("content")]
        public string? Content { get; set; }
    }
}
