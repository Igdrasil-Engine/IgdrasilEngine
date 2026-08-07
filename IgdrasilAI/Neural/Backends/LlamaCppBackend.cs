using System.Diagnostics;
using System.Runtime.CompilerServices;
using IgdrasilEngine.Engine.AI.Neural.Core;

namespace IgdrasilEngine.Engine.AI.Neural.Backends;

/// <summary>
/// llama.cpp backend для оптимизированного выполнения LLM
/// </summary>
public class LlamaCppBackend : INeuralBackend
{
    private bool _disposed;
    private string? _llamaCppPath;
    
    public string ComponentId { get; } = Guid.NewGuid().ToString();
    public string ComponentType => "Backend_LlamaCpp";
    public NeuralComponentState State { get; private set; } = NeuralComponentState.Uninitialized;
    public INeuralComponentInfo ComponentInfo { get; }
    
    public IReadOnlyList<IComputeDevice> AvailableDevices { get; private set; } = new List<IComputeDevice>();
    public IComputeDevice ActiveDevice { get; set; } = null!;
    
    public bool SupportsAsyncInference => true;
    public string BackendVersion => "llama.cpp";
    
    private static readonly NeuralComponentInfo DefaultInfo = new(
        Name: "llama.cpp Backend",
        Description: "Optimized LLM inference with quantization",
        Version: new Version(1, 0, 0),
        MemoryRequirementsMB: 2048,
        SupportsGPU: true
    );

    public LlamaCppBackend(string? llamaCppPath = null)
    {
        ComponentInfo = DefaultInfo;
        _llamaCppPath = llamaCppPath;
    }

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        if (State != NeuralComponentState.Uninitialized)
            throw new InvalidOperationException($"Cannot initialize backend in {State} state");

        State = NeuralComponentState.Initializing;

        try
        {
            // Находим llama.cpp
            if (string.IsNullOrEmpty(_llamaCppPath))
            {
                _llamaCppPath = ResolveLlamaCppExecutable();
            }
            
            if (string.IsNullOrEmpty(_llamaCppPath))
                throw new InvalidOperationException("llama.cpp not found. Install from: https://github.com/ggerganov/llama.cpp");

            var devices = new List<IComputeDevice>();
            devices.Add(new LlamaCppComputeDevice(
                "cpu",
                ComputeDeviceType.CPU,
                "CPU",
                0,
                GC.GetTotalMemory(false) / (1024 * 1024)
            ));
            
            // Проверяем GPU поддержку
            var infoOutput = await ExecuteLlamaCppAsync("--help");
            if (infoOutput.Contains("gpu"))
            {
                devices.Add(new LlamaCppComputeDevice(
                    "gpu",
                    ComputeDeviceType.CUDA,
                    "GPU (via llama.cpp)",
                    4096,
                    4096
                ));
            }
            
            AvailableDevices = devices;
            ActiveDevice = devices[0];
            
            State = NeuralComponentState.Ready;
            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
            State = NeuralComponentState.Error;
            throw new InvalidOperationException($"Failed to initialize llama.cpp backend: {ex.Message}", ex);
        }
    }

    public async Task ShutdownAsync()
    {
        State = NeuralComponentState.Shutdown;
        await Task.CompletedTask;
    }

    public async Task<ILoadedModel> LoadModelAsync(string modelPath, CancellationToken cancellationToken = default)
    {
        if (State != NeuralComponentState.Ready)
            throw new InvalidOperationException($"Cannot load model in {State} state");

        if (!File.Exists(modelPath))
            throw new FileNotFoundException($"GGUF model not found: {modelPath}");

        try
        {
            // Проверяем, что это GGUF файл
            if (!modelPath.EndsWith(".gguf", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Model must be in GGUF format (.gguf)");
            
            return new LlamaCppLoadedModel(
                modelId: Guid.NewGuid().ToString(),
                modelPath: modelPath,
                metadata: new ModelMetadata(
                    Name: Path.GetFileNameWithoutExtension(modelPath),
                    Version: "1.0",
                    ModelType: "LlamaCpp/GGUF",
                    InputShapes: new[] { new TensorShape(new[] { 1 }, NeuralDataType.Int32) },
                    OutputShapes: new[] { new TensorShape(new[] { 1 }, NeuralDataType.Float32) },
                    SizeMB: new FileInfo(modelPath).Length / (1024 * 1024)
                ),
                llamaCppPath: _llamaCppPath!,
                backend: this
            );
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Failed to load llama.cpp model: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Выполнить llama.cpp команду
    /// </summary>
    public async Task<string> ExecuteLlamaCppAsync(string arguments)
    {
        if (string.IsNullOrEmpty(_llamaCppPath))
            throw new InvalidOperationException("llama.cpp not initialized");

        using var process = new Process
        {
            StartInfo = new ProcessStartInfo
            {
                FileName = _llamaCppPath,
                Arguments = arguments,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            }
        };

        process.Start();
        var output = await process.StandardOutput.ReadToEndAsync();
        var error = await process.StandardError.ReadToEndAsync();
        
        await process.WaitForExitAsync();
        
        if (process.ExitCode != 0 && !string.IsNullOrEmpty(error))
            throw new InvalidOperationException($"llama.cpp error: {error}");
        
        return output;
    }

    /// <summary>
    /// Найти llama.cpp исполняемый
    /// </summary>
    private string? ResolveLlamaCppExecutable()
    {
        // Проверяем PATH
        var pathEnv = Environment.GetEnvironmentVariable("PATH") ?? "";
        var paths = pathEnv.Split(Path.PathSeparator);
        
        var executable = Environment.OSVersion.Platform == PlatformID.Win32NT ? "main.exe" : "main";
        foreach (var path in paths)
        {
            var fullPath = Path.Combine(path, executable);
            if (File.Exists(fullPath))
                return fullPath;
        }
        
        // Проверяем стандартные пути
        var commonPaths = new[]
        {
            "C:\\Program Files\\llama.cpp\\main.exe",
            "/usr/local/bin/main",
            "/opt/llama.cpp/main"
        };
        
        return commonPaths.FirstOrDefault(File.Exists);
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            ShutdownAsync().Wait();
            _disposed = true;
        }
    }
}

/// <summary>
/// Compute device для llama.cpp
/// </summary>
public class LlamaCppComputeDevice : IComputeDevice
{
    public string DeviceId { get; }
    public ComputeDeviceType DeviceType { get; }
    public string DeviceName { get; }
    public long AvailableMemoryMB { get; }
    public long TotalMemoryMB { get; }

    public LlamaCppComputeDevice(
        string deviceId,
        ComputeDeviceType deviceType,
        string deviceName,
        long totalMemoryMB,
        long availableMemoryMB
    )
    {
        DeviceId = deviceId;
        DeviceType = deviceType;
        DeviceName = deviceName;
        TotalMemoryMB = totalMemoryMB;
        AvailableMemoryMB = availableMemoryMB;
    }
}

/// <summary>
/// Загруженная llama.cpp модель
/// </summary>
public class LlamaCppLoadedModel : ILoadedModel
{
    private bool _disposed;
    private readonly string _llamaCppPath;
    private readonly LlamaCppBackend _backend;

    public string ModelId { get; }
    public string ModelPath { get; }
    public IModelMetadata Metadata { get; }

    public LlamaCppLoadedModel(
        string modelId,
        string modelPath,
        IModelMetadata metadata,
        string llamaCppPath,
        LlamaCppBackend backend
    )
    {
        ModelId = modelId;
        ModelPath = modelPath;
        Metadata = metadata;
        _llamaCppPath = llamaCppPath;
        _backend = backend;
    }

    public async Task<INeuralTensor> InferenceAsync(INeuralTensor input, CancellationToken cancellationToken = default)
    {
        var inputData = await input.GetDataAsFloatAsync();
        
        // llama.cpp работает с текстом, поэтому для этого нужна переопределение в подклассах
        // Базовая реализация просто возвращает нули
        var outputSize = Metadata.OutputShapes[0].TotalElements;
        var output = new float[outputSize];
        
        return new SimpleTensor(
            Metadata.OutputShapes[0].Shape,
            NeuralDataType.Float32,
            _backend.ActiveDevice,
            output
        );
    }

    public async IAsyncEnumerable<INeuralTensor> InferenceStreamAsync(
        INeuralTensor input,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        // Streaming для llama.cpp особенно полезно для генерации текста
        yield return await InferenceAsync(input, cancellationToken);
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            _disposed = true;
        }
    }
}
