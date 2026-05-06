using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text.Json;
using IgdrasilEngine.Engine.AI.Neural.Core;

namespace IgdrasilEngine.Engine.AI.Neural.Backends;

/// <summary>
/// PyTorch backend через Python subprocess
/// </summary>
public class PyTorchBackend : INeuralBackend
{
    private bool _disposed;
    private string? _pythonPath;
    
    public string ComponentId { get; } = Guid.NewGuid().ToString();
    public string ComponentType => "Backend_PyTorch";
    public NeuralComponentState State { get; private set; } = NeuralComponentState.Uninitialized;
    public INeuralComponentInfo ComponentInfo { get; }
    
    public IReadOnlyList<IComputeDevice> AvailableDevices { get; private set; } = new List<IComputeDevice>();
    public IComputeDevice ActiveDevice { get; set; } = null!;
    
    public bool SupportsAsyncInference => true;
    public string BackendVersion => "PyTorch (Python subprocess)";
    
    private static readonly NeuralComponentInfo DefaultInfo = new(
        Name: "PyTorch Backend",
        Description: "PyTorch inference via Python subprocess",
        Version: new Version(1, 0, 0),
        MemoryRequirementsMB: 1024,
        SupportsGPU: true
    );

    public PyTorchBackend()
    {
        ComponentInfo = DefaultInfo;
    }

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        if (State != NeuralComponentState.Uninitialized)
            throw new InvalidOperationException($"Cannot initialize backend in {State} state");

        State = NeuralComponentState.Initializing;

        try
        {
            // Находим Python
            _pythonPath = ResolvePythonExecutable();
            if (string.IsNullOrEmpty(_pythonPath))
                throw new InvalidOperationException("Python not found");

            // Проверяем torch
            var output = await ExecutePythonAsync("import torch; print(f'PyTorch={torch.__version__},CUDA={torch.cuda.is_available()}')");
            
            var devices = new List<IComputeDevice>();
            devices.Add(new PyTorchComputeDevice(
                "cpu",
                ComputeDeviceType.CPU,
                "CPU",
                0,
                GC.GetTotalMemory(false) / (1024 * 1024)
            ));
            
            // Проверяем CUDA
            if (output.Contains("CUDA=True"))
            {
                var cudaInfo = await ExecutePythonAsync(@"
import torch
if torch.cuda.is_available():
    for i in range(torch.cuda.device_count()):
        name = torch.cuda.get_device_name(i)
        mem = torch.cuda.get_device_properties(i).total_memory
        print(f'{i}:{name}:{mem}')
");
                foreach (var line in cudaInfo.Split('\n').Where(l => !string.IsNullOrEmpty(l)))
                {
                    var parts = line.Split(':');
                    if (parts.Length >= 3 && long.TryParse(parts[2], out var mem))
                    {
                        devices.Add(new PyTorchComputeDevice(
                            $"cuda:{parts[0]}",
                            ComputeDeviceType.CUDA,
                            parts[1],
                            mem / (1024 * 1024),
                            mem / (1024 * 1024)
                        ));
                    }
                }
            }
            
            AvailableDevices = devices;
            ActiveDevice = devices[0];
            
            State = NeuralComponentState.Ready;
            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
            State = NeuralComponentState.Error;
            throw new InvalidOperationException($"Failed to initialize PyTorch backend: {ex.Message}", ex);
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

        if (!File.Exists(modelPath) && !modelPath.Contains("://")) // URL or file
            throw new FileNotFoundException($"Model not found: {modelPath}");

        try
        {
            var escapedPath = modelPath.Replace("\\", "\\\\");
            var pythonCode = $@"
import torch
model = torch.load('{escapedPath}')
model.eval()
print('Model loaded successfully')
";
            
            await ExecutePythonAsync(pythonCode);
            
            return new PyTorchLoadedModel(
                modelId: Guid.NewGuid().ToString(),
                modelPath: modelPath,
                metadata: new ModelMetadata(
                    Name: Path.GetFileNameWithoutExtension(modelPath),
                    Version: "1.0",
                    ModelType: "PyTorch",
                    InputShapes: new[] { new TensorShape(new[] { 1 }, NeuralDataType.Float32) },
                    OutputShapes: new[] { new TensorShape(new[] { 1 }, NeuralDataType.Float32) }
                ),
                pythonPath: _pythonPath!,
                backend: this
            );
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Failed to load PyTorch model: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Выполнить код на Python
    /// </summary>
    public async Task<string> ExecutePythonAsync(string code)
    {
        if (string.IsNullOrEmpty(_pythonPath))
            throw new InvalidOperationException("Python not initialized");

        using var process = new Process
        {
            StartInfo = new ProcessStartInfo
            {
                FileName = _pythonPath,
                Arguments = $"-c \"{code.Replace("\"", "\\\"")}\"",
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
        
        if (process.ExitCode != 0)
            throw new InvalidOperationException($"Python error: {error}");
        
        return output;
    }

    /// <summary>
    /// Найти Python исполняемый
    /// </summary>
    private string? ResolvePythonExecutable()
    {
        // Проверяем переменную окружения
        var envPath = Environment.GetEnvironmentVariable("IGDRASIL_PYTHON");
        if (!string.IsNullOrEmpty(envPath) && File.Exists(envPath))
            return envPath;
        
        // Ищем в PATH
        var pathEnv = Environment.GetEnvironmentVariable("PATH") ?? "";
        var paths = pathEnv.Split(Path.PathSeparator);
        
        var executable = Environment.OSVersion.Platform == PlatformID.Win32NT ? "python.exe" : "python3";
        foreach (var path in paths)
        {
            var fullPath = Path.Combine(path, executable);
            if (File.Exists(fullPath))
                return fullPath;
        }
        
        // Проверяем NuGet пакет Python.Runtime
        var nugetPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            ".nuget/packages/python.runtime/2.7.9/python.exe"
        );
        if (File.Exists(nugetPath))
            return nugetPath;
        
        return null;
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
/// Compute device для PyTorch
/// </summary>
public class PyTorchComputeDevice : IComputeDevice
{
    public string DeviceId { get; }
    public ComputeDeviceType DeviceType { get; }
    public string DeviceName { get; }
    public long AvailableMemoryMB { get; }
    public long TotalMemoryMB { get; }

    public PyTorchComputeDevice(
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
/// Загруженная PyTorch модель
/// </summary>
public class PyTorchLoadedModel : ILoadedModel
{
    private bool _disposed;
    private readonly string _pythonPath;
    private readonly PyTorchBackend _backend;

    public string ModelId { get; }
    public string ModelPath { get; }
    public IModelMetadata Metadata { get; }

    public PyTorchLoadedModel(
        string modelId,
        string modelPath,
        IModelMetadata metadata,
        string pythonPath,
        PyTorchBackend backend
    )
    {
        ModelId = modelId;
        ModelPath = modelPath;
        Metadata = metadata;
        _pythonPath = pythonPath;
        _backend = backend;
    }

    public async Task<INeuralTensor> InferenceAsync(INeuralTensor input, CancellationToken cancellationToken = default)
    {
        var inputData = await input.GetDataAsFloatAsync();
        var inputJson = JsonSerializer.Serialize(inputData);
        
        var pythonCode = $@"
import torch
import json

model = torch.load('{ModelPath.Replace("\\", "\\\\")}'
model.eval()

with torch.no_grad():
    input_data = torch.tensor({inputJson}, dtype=torch.float32).reshape({string.Join(", ", input.Shape)})
    output = model(input_data)
    result = output.detach().cpu().numpy().tolist()
    print(json.dumps(result))
";
        
        var result = await _backend.ExecutePythonAsync(pythonCode);
        var outputData = JsonSerializer.Deserialize<float[]>(result);
        
        return new SimpleTensor(input.Shape, NeuralDataType.Float32, _backend.ActiveDevice, outputData!);
    }

    public async IAsyncEnumerable<INeuralTensor> InferenceStreamAsync(
        INeuralTensor input,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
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
