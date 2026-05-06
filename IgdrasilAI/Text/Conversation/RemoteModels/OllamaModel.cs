using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace IgdrasilEngine.Engine.AI.Text.Conversation.RemoteModels;

/// <summary>
/// Language model implementation for Ollama API (local LLM server).
/// </summary>
public class OllamaModel : ILanguageModel<string>
{
    private readonly HttpClient _httpClient;
    private readonly string _model;
    private readonly string _baseUrl;

    public event Action<string>? OnNextToken;

    /// <summary>
    /// Creates a new Ollama model client.
    /// </summary>
    /// <param name="model">Model name (e.g., "llama2", "mistral", "codellama").</param>
    /// <param name="baseUrl">Ollama server base URL (default: http://localhost:11434).</param>
    public OllamaModel(string model = "llama2", string? baseUrl = null)
    {
        _model = model ?? throw new ArgumentNullException(nameof(model));
        _baseUrl = baseUrl ?? "http://localhost:11434";

        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(_baseUrl),
            Timeout = TimeSpan.FromMinutes(10)
        };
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
        // Combine all messages into a single prompt
        var prompt = string.Join("\n\n", messages);

        var request = new OllamaRequest
        {
            Model = _model,
            Prompt = prompt,
            Stream = true,
            Options = new OllamaOptions
            {
                NumPredict = maxTokens
            }
        };

        var json = JsonSerializer.Serialize(request);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        using var response = await _httpClient.PostAsync("/api/generate", content, cancellationToken);
        response.EnsureSuccessStatusCode();

        var generatedText = new StringBuilder();
        
        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var reader = new StreamReader(stream);

        while (!reader.EndOfStream && !cancellationToken.IsCancellationRequested)
        {
            var line = await reader.ReadLineAsync(cancellationToken);
            if (string.IsNullOrWhiteSpace(line))
                continue;

            try
            {
                var chunk = JsonSerializer.Deserialize<OllamaStreamResponse>(line);
                
                if (chunk?.Response != null)
                {
                    generatedText.Append(chunk.Response);
                    OnNextToken?.Invoke(chunk.Response);
                }

                // Check if generation is done
                if (chunk?.Done == true)
                    break;
            }
            catch (JsonException)
            {
                // Skip malformed JSON chunks
                continue;
            }
        }

        return generatedText.ToString();
    }

    /// <summary>
    /// Lists available models on the Ollama server.
    /// </summary>
    public async Task<List<string>> ListModelsAsync(CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.GetAsync("/api/tags", cancellationToken);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<OllamaModelsResponse>(cancellationToken);
        return result?.Models?.Select(m => m.Name).ToList() ?? new List<string>();
    }

    /// <summary>
    /// Pulls (downloads) a model from Ollama registry.
    /// </summary>
    public async Task PullModelAsync(string modelName, CancellationToken cancellationToken = default)
    {
        var request = new { name = modelName };
        var json = JsonSerializer.Serialize(request);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        using var response = await _httpClient.PostAsync("/api/pull", content, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    // JSON DTOs for Ollama API
    private class OllamaRequest
    {
        [JsonPropertyName("model")]
        public string Model { get; set; } = "";

        [JsonPropertyName("prompt")]
        public string Prompt { get; set; } = "";

        [JsonPropertyName("stream")]
        public bool Stream { get; set; }

        [JsonPropertyName("options")]
        public OllamaOptions? Options { get; set; }
    }

    private class OllamaOptions
    {
        [JsonPropertyName("num_predict")]
        public int NumPredict { get; set; }
    }

    private class OllamaStreamResponse
    {
        [JsonPropertyName("model")]
        public string? Model { get; set; }

        [JsonPropertyName("response")]
        public string? Response { get; set; }

        [JsonPropertyName("done")]
        public bool Done { get; set; }
    }

    private class OllamaModelsResponse
    {
        [JsonPropertyName("models")]
        public List<OllamaModelInfo>? Models { get; set; }
    }

    private class OllamaModelInfo
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = "";

        [JsonPropertyName("size")]
        public long Size { get; set; }

        [JsonPropertyName("modified_at")]
        public DateTime ModifiedAt { get; set; }
    }
}
