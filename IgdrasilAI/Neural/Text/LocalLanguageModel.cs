using System.Runtime.CompilerServices;
using IgdrasilEngine.Engine.AI.Neural.Backends;
using IgdrasilEngine.Engine.AI.Neural.Core;

namespace IgdrasilEngine.Engine.AI.Neural.Text;

/// <summary>
/// Локальная Language Model с поддержкой множественных бэкендов
/// </summary>
public class LocalLanguageModel : ILanguageModel
{
    private readonly string _modelPath;
    private readonly string _backendType;
    private readonly ILLMModelInfo _modelInfo;
    private INeuralBackend? _backend;
    private ILoadedModel? _loadedModel;
    private IGpuMathOps? _gpuMath;

    public string ComponentId { get; } = Guid.NewGuid().ToString();
    public string ComponentType => "LanguageModel";
    public NeuralComponentState State { get; private set; } = NeuralComponentState.Uninitialized;
    public INeuralComponentInfo ComponentInfo { get; }
    
    public string Name => _modelInfo.ModelName;
    public ILLMModelInfo ModelInfo => _modelInfo;
    public ILoadedModel? LoadedModel => _loadedModel;
    
    /// <summary>
    /// API для GPU математики (если бэкенд поддерживает)
    /// </summary>
    public IGpuMathOps? GpuMath => _gpuMath;

    /// <summary>
    /// Конструктор
    /// </summary>
    /// <param name="modelPath">Путь к модели</param>
    /// <param name="backendType">Тип бэкенда: "torchsharp", "onnx", "pytorch", "llama.cpp"</param>
    /// <param name="modelInfo">Информация о модели</param>
    public LocalLanguageModel(string modelPath, string backendType, ILLMModelInfo modelInfo)
    {
        _modelPath = modelPath;
        _backendType = backendType.ToLowerInvariant();
        _modelInfo = modelInfo;
        
        ComponentInfo = new NeuralComponentInfo(
            Name: $"LocalLLM-{backendType}",
            Description: $"Local Language Model using {backendType} backend",
            Version: new Version(1, 0, 0),
            MemoryRequirementsMB: 2048,
            SupportsGPU: true
        );
    }

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        State = NeuralComponentState.Initializing;
        // Backend создается при загрузке модели
        State = NeuralComponentState.Ready;
        await Task.CompletedTask;
    }

    public async Task ShutdownAsync()
    {
        await UnloadModelAsync();
        State = NeuralComponentState.Shutdown;
    }

    public async Task LoadModelAsync(string modelPath, CancellationToken cancellationToken = default)
    {
        if (_loadedModel != null)
            throw new InvalidOperationException("Model already loaded. Unload first.");

        // Создаем бэкенд в зависимости от типа
        _backend = _backendType switch
        {
            "torchsharp" => new TorchSharpBackend(),
            "onnx" => new OnnxBackend(),
            "pytorch" => new PyTorchBackend(),
            "llama.cpp" or "llamacpp" => new LlamaCppBackend(),
            _ => throw new NotSupportedException($"Unknown backend type: {_backendType}")
        };

        // Инициализируем бэкенд
        await _backend.InitializeAsync(cancellationToken);

        // Проверяем поддержку GPU математики
        if (_backend is IGpuMathOps gpuMath)
            _gpuMath = gpuMath;

        // Загружаем модель
        _loadedModel = await _backend.LoadModelAsync(modelPath, cancellationToken);
    }

    public async Task UnloadModelAsync()
    {
        if (_loadedModel != null)
        {
            if (_loadedModel is IDisposable disposable)
                disposable.Dispose();
            _loadedModel = null;
        }

        _backend = null;
        _gpuMath = null;
    }

    public async Task<int[]> PredictNextAsync(
        int[] tokenIds,
        int topK = 40,
        float topP = 0.95f,
        float temperature = 0.8f,
        CancellationToken cancellationToken = default)
    {
        if (_loadedModel == null)
            throw new InvalidOperationException("Model not loaded.");

        // Создаем входной тензор
        var inputShape = new[] { 1, tokenIds.Length };
        var device = _backend?.ActiveDevice ?? throw new InvalidOperationException("Backend not initialized");
        var inputTensor = new SimpleTensor(
            shape: inputShape,
            dataType: NeuralDataType.Int32,
            device: device,
            data: Array.ConvertAll(tokenIds, x => (float)x)
        );

        // Inference - передаем один тензор
        var outputTensor = await _loadedModel.InferenceAsync(inputTensor, cancellationToken);

        // Получаем логиты
        var logits = await outputTensor.GetDataAsFloatAsync();
        if (temperature != 1.0f)
        {
            for (int i = 0; i < logits.Length; i++)
                logits[i] /= temperature;
        }

        // Top-K sampling
        var topKIndices = GetTopKIndices(logits, topK);
        var topKLogits = topKIndices.Select(i => logits[i]).ToArray();

        // Softmax для топ-K
        var probs = await SoftmaxAsync(topKLogits, device);

        // Top-P (nucleus) sampling
        var sortedIndices = probs
            .Select((p, i) => (Prob: p, Index: i))
            .OrderByDescending(x => x.Prob)
            .ToArray();

        float cumProb = 0f;
        var nuclearIndices = new List<int>();
        foreach (var (prob, index) in sortedIndices)
        {
            nuclearIndices.Add(topKIndices[index]);
            cumProb += prob;
            if (cumProb >= topP)
                break;
        }

        // Сэмплируем из nucleus
        var selectedIndex = nuclearIndices[Random.Shared.Next(nuclearIndices.Count)];
        return new[] { selectedIndex };
    }

    public async IAsyncEnumerable<int> GenerateAsync(
        string prompt,
        int maxTokens = 100,
        GenerationConfig? config = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        if (_loadedModel == null)
            throw new InvalidOperationException("Model not loaded.");

        config ??= new GenerationConfig();

        // Токенизация (упрощенная - по словам)
        var tokens = SimpleTokenize(prompt);

        for (int i = 0; i < maxTokens; i++)
        {
            int[]? nextTokens = null;

            try
            {
                // Предсказываем следующий токен
                nextTokens = await PredictNextAsync(
                    tokens.ToArray(),
                    config.TopK,
                    config.TopP,
                    config.Temperature,
                    cancellationToken
                );
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Generation failed at token {i}: {ex.Message}", ex);
            }

            if (nextTokens == null || nextTokens.Length == 0)
                break;

            int nextToken = nextTokens[0];
            tokens.Add(nextToken);

            yield return nextToken;

            // Проверяем stop sequences (если они есть в конфигурации)
            // GenerationConfig может не иметь StopSequences, это опционально
        }
    }

    #region Упрощенная токенизация (временная реализация)

    private List<int> SimpleTokenize(string text)
    {
        // Простая токенизация по словам - для MVP
        // В реальности нужен BPE/WordPiece токенизатор
        var words = text.Split(new[] { ' ', '\n', '\t', '\r' }, StringSplitOptions.RemoveEmptyEntries);
        return words.Select(w => System.Math.Abs(w.GetHashCode()) % 50000).ToList();
    }

    private string SimpleDetokenize(int[] tokens)
    {
        // Заглушка - в реальности нужен словарь
        return string.Join(" ", tokens.Select(t => $"[{t}]"));
    }

    #endregion

    #region Вспомогательные методы

    private int[] GetTopKIndices(float[] array, int k)
    {
        return array
            .Select((value, index) => (Value: value, Index: index))
            .OrderByDescending(x => x.Value)
            .Take(k)
            .Select(x => x.Index)
            .ToArray();
    }

    private float[] Softmax(float[] logits)
    {
        var maxLogit = logits.Max();
        var exps = logits.Select(x => MathF.Exp(x - maxLogit)).ToArray();
        var sumExps = exps.Sum();
        return exps.Select(x => x / sumExps).ToArray();
    }

    private async Task<float[]> SoftmaxAsync(float[] logits, IComputeDevice device)
    {
        // Если у бэкенда есть GPU математика, используем её
        if (_gpuMath != null && _backend != null)
        {
            try
            {
                var inputTensor = new SimpleTensor(
                    shape: new[] { logits.Length },
                    dataType: NeuralDataType.Float32,
                    device: device,
                    data: logits
                );
                
                var resultTensor = await _gpuMath.SoftmaxAsync(inputTensor, axis: 0);
                return await resultTensor.GetDataAsFloatAsync();
            }
            catch
            {
                // Fallback to CPU implementation
            }
        }
        
        // CPU fallback
        return Softmax(logits);
    }

    #endregion

    public void Dispose()
    {
        UnloadModelAsync().Wait();
        GC.SuppressFinalize(this);
    }

    public async ValueTask DisposeAsync()
    {
        await UnloadModelAsync();
        GC.SuppressFinalize(this);
    }
}
