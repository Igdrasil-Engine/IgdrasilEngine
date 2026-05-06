using System.Runtime.CompilerServices;
using IgdrasilEngine.Engine.AI.Neural.Core;
using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;
using CoreModelMetadata = IgdrasilEngine.Engine.AI.Neural.Core.ModelMetadata;

namespace IgdrasilEngine.Engine.AI.Neural.Backends;

/// <summary>
/// ONNX Runtime backend
/// </summary>
public class OnnxBackend : INeuralBackend, IGpuMathOps
{
    private bool _disposed;
    private InferenceSession? _currentSession;
    
    public string ComponentId { get; } = Guid.NewGuid().ToString();
    public string ComponentType => "Backend_ONNX";
    public NeuralComponentState State { get; private set; } = NeuralComponentState.Uninitialized;
    public INeuralComponentInfo ComponentInfo { get; }
    
    public IReadOnlyList<IComputeDevice> AvailableDevices { get; private set; } = new List<IComputeDevice>();
    public IComputeDevice ActiveDevice { get; set; } = null!;
    
    public bool SupportsAsyncInference => false;
    public string BackendVersion => "ONNX Runtime 1.23.2";
    
    private static readonly NeuralComponentInfo DefaultInfo = new(
        Name: "ONNX Runtime Backend",
        Description: "ONNX Runtime inference for any framework",
        Version: new Version(1, 0, 0),
        MemoryRequirementsMB: 256,
        SupportsGPU: true
    );

    public OnnxBackend()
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
            var devices = new List<IComputeDevice>();
            
            // CPU
            devices.Add(new OnnxComputeDevice(
                "cpu",
                ComputeDeviceType.CPU,
                "CPU",
                0,
                GC.GetTotalMemory(false) / (1024 * 1024)
            ));
            
            // CUDA если доступна
            try
            {
                var sessionOptions = new SessionOptions();
                sessionOptions.AppendExecutionProvider_CUDA();
                devices.Add(new OnnxComputeDevice(
                    "cuda:0",
                    ComputeDeviceType.CUDA,
                    "NVIDIA GPU",
                    4096, // примерно
                    4096
                ));
            }
            catch { /* CUDA не доступна */ }
            
            AvailableDevices = devices;
            ActiveDevice = devices[0];
            
            State = NeuralComponentState.Ready;
            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
            State = NeuralComponentState.Error;
            throw new InvalidOperationException($"Failed to initialize ONNX backend: {ex.Message}", ex);
        }
    }

    public async Task ShutdownAsync()
    {
        _currentSession?.Dispose();
        _currentSession = null;
        State = NeuralComponentState.Shutdown;
        await Task.CompletedTask;
    }

    public async Task<ILoadedModel> LoadModelAsync(string modelPath, CancellationToken cancellationToken = default)
    {
        if (State != NeuralComponentState.Ready)
            throw new InvalidOperationException($"Cannot load model in {State} state");

        if (!File.Exists(modelPath))
            throw new FileNotFoundException($"Model file not found: {modelPath}");

        try
        {
            var options = new SessionOptions();
            
            // Конфигурируем execution provider
            if (ActiveDevice.DeviceType == ComputeDeviceType.CUDA)
            {
                options.AppendExecutionProvider_CUDA();
            }
            
            options.AppendExecutionProvider_CPU();
            
            var session = new InferenceSession(modelPath, options);
            _currentSession = session;
            
            // Извлекаем метаданные
            var inputShapes = session.InputMetadata
                .Select(x => new TensorShape(
                    x.Value.Dimensions.Select(d => d > 0 ? (int)d : 1).ToArray(),
                    GetDataType(x.Value.ElementType?.Name ?? "float"),
                    x.Key
                ))
                .ToList();
            
            var outputShapes = session.OutputMetadata
                .Select(x => new TensorShape(
                    x.Value.Dimensions.Select(d => d > 0 ? (int)d : 1).ToArray(),
                    GetDataType(x.Value.ElementType?.Name ?? "float"),
                    x.Key
                ))
                .ToList();
            
            var metadata = new CoreModelMetadata(
                Name: Path.GetFileNameWithoutExtension(modelPath),
                Version: "1.0",
                ModelType: "ONNX",
                InputShapes: inputShapes,
                OutputShapes: outputShapes,
                SizeMB: new FileInfo(modelPath).Length / (1024 * 1024)
            );
            
            return new OnnxLoadedModel(
                modelId: Guid.NewGuid().ToString(),
                modelPath: modelPath,
                metadata: metadata,
                session: session,
                backend: this
            );
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Failed to load ONNX model {modelPath}: {ex.Message}", ex);
        }
    }

    private NeuralDataType GetDataType(string elementTypeName)
    {
        return elementTypeName switch
        {
            "float" or "Float" => NeuralDataType.Float32,
            "double" or "Double" => NeuralDataType.Float64,
            "int32" or "Int32" => NeuralDataType.Int32,
            "int64" or "Int64" => NeuralDataType.Int64,
            "uint8" or "UInt8" => NeuralDataType.UInt8,
            "bool" or "Bool" => NeuralDataType.Bool,
            _ => NeuralDataType.Float32
        };
    }

    #region IGpuMathOps Implementation (CPU-based fallback)

    public async Task<INeuralTensor> MatMulAsync(INeuralTensor a, INeuralTensor b, CancellationToken cancellationToken = default)
    {
        // Simple CPU-based matrix multiplication fallback
        var aData = await a.GetDataAsFloatAsync();
        var bData = await b.GetDataAsFloatAsync();
        
        if (a.Shape.Length != 2 || b.Shape.Length != 2)
            throw new ArgumentException("MatMul requires 2D tensors");
        
        int m = a.Shape[0], k = a.Shape[1], n = b.Shape[1];
        if (k != b.Shape[0])
            throw new ArgumentException("Incompatible matrix dimensions");
        
        var result = new float[m * n];
        for (int i = 0; i < m; i++)
        {
            for (int j = 0; j < n; j++)
            {
                float sum = 0;
                for (int p = 0; p < k; p++)
                    sum += aData[i * k + p] * bData[p * n + j];
                result[i * n + j] = sum;
            }
        }
        
        return new SimpleTensor(new[] { m, n }, NeuralDataType.Float32, this.ActiveDevice, result);
    }

    public async Task<INeuralTensor> AddAsync(INeuralTensor a, INeuralTensor b, CancellationToken cancellationToken = default)
    {
        var aData = await a.GetDataAsFloatAsync();
        var bData = await b.GetDataAsFloatAsync();
        var result = aData.Zip(bData, (x, y) => x + y).ToArray();
        return new SimpleTensor(a.Shape, a.DataType, this.ActiveDevice, result);
    }

    public async Task<INeuralTensor> SubtractAsync(INeuralTensor a, INeuralTensor b, CancellationToken cancellationToken = default)
    {
        var aData = await a.GetDataAsFloatAsync();
        var bData = await b.GetDataAsFloatAsync();
        var result = aData.Zip(bData, (x, y) => x - y).ToArray();
        return new SimpleTensor(a.Shape, a.DataType, this.ActiveDevice, result);
    }

    public async Task<INeuralTensor> MultiplyAsync(INeuralTensor a, INeuralTensor b, CancellationToken cancellationToken = default)
    {
        var aData = await a.GetDataAsFloatAsync();
        var bData = await b.GetDataAsFloatAsync();
        var result = aData.Zip(bData, (x, y) => x * y).ToArray();
        return new SimpleTensor(a.Shape, a.DataType, this.ActiveDevice, result);
    }

    public async Task<INeuralTensor> DivideAsync(INeuralTensor a, INeuralTensor b, CancellationToken cancellationToken = default)
    {
        var aData = await a.GetDataAsFloatAsync();
        var bData = await b.GetDataAsFloatAsync();
        var result = aData.Zip(bData, (x, y) => x / y).ToArray();
        return new SimpleTensor(a.Shape, a.DataType, this.ActiveDevice, result);
    }

    public async Task<INeuralTensor> SoftmaxAsync(INeuralTensor tensor, int axis = -1, CancellationToken cancellationToken = default)
    {
        var data = await tensor.GetDataAsFloatAsync();
        var max = data.Max();
        var exps = data.Select(x => MathF.Exp(x - max)).ToArray();
        var sum = exps.Sum();
        var result = exps.Select(x => x / sum).ToArray();
        return new SimpleTensor(tensor.Shape, tensor.DataType, this.ActiveDevice, result);
    }

    public async Task<INeuralTensor> LayerNormAsync(INeuralTensor tensor, int[] normalizedShape, float epsilon = 1e-5f, CancellationToken cancellationToken = default)
    {
        var data = await tensor.GetDataAsFloatAsync();
        var mean = data.Average();
        var variance = data.Select(x => (x - mean) * (x - mean)).Average();
        var std = MathF.Sqrt(variance + epsilon);
        var result = data.Select(x => (x - mean) / std).ToArray();
        return new SimpleTensor(tensor.Shape, tensor.DataType, this.ActiveDevice, result);
    }

    public async Task<INeuralTensor> ReluAsync(INeuralTensor tensor, CancellationToken cancellationToken = default)
    {
        var data = await tensor.GetDataAsFloatAsync();
        var result = data.Select(x => MathF.Max(0, x)).ToArray();
        return new SimpleTensor(tensor.Shape, tensor.DataType, this.ActiveDevice, result);
    }

    public async Task<INeuralTensor> GeluAsync(INeuralTensor tensor, CancellationToken cancellationToken = default)
    {
        var data = await tensor.GetDataAsFloatAsync();
        var result = data.Select(x => x * 0.5f * (1f + MathF.Tanh(MathF.Sqrt(2f / MathF.PI) * (x + 0.044715f * MathF.Pow(x, 3))))).ToArray();
        return new SimpleTensor(tensor.Shape, tensor.DataType, this.ActiveDevice, result);
    }

    public Task<INeuralTensor> TransposeAsync(INeuralTensor tensor, int axis0, int axis1, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException("Transpose not implemented for ONNX backend CPU fallback");
    }

    public async Task<INeuralTensor> ReshapeAsync(INeuralTensor tensor, int[] newShape, CancellationToken cancellationToken = default)
    {
        var data = await tensor.GetDataAsFloatAsync();
        return new SimpleTensor(newShape, tensor.DataType, this.ActiveDevice, data.ToArray());
    }

    public Task<INeuralTensor> ConcatenateAsync(INeuralTensor[] tensors, int axis, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException("Concatenate not implemented for ONNX backend CPU fallback");
    }

    public async Task<INeuralTensor> SumAsync(INeuralTensor tensor, int? axis = null, bool keepDims = false, CancellationToken cancellationToken = default)
    {
        var data = await tensor.GetDataAsFloatAsync();
        var sum = data.Sum();
        return new SimpleTensor(new[] { 1 }, tensor.DataType, this.ActiveDevice, new[] { sum });
    }

    public async Task<INeuralTensor> MeanAsync(INeuralTensor tensor, int? axis = null, bool keepDims = false, CancellationToken cancellationToken = default)
    {
        var data = await tensor.GetDataAsFloatAsync();
        var mean = data.Average();
        return new SimpleTensor(new[] { 1 }, tensor.DataType, this.ActiveDevice, new[] { mean });
    }

    public Task<INeuralTensor> ZerosAsync(int[] shape, NeuralDataType dataType = NeuralDataType.Float32, CancellationToken cancellationToken = default)
    {
        var size = shape.Aggregate(1, (a, b) => a * b);
        return Task.FromResult<INeuralTensor>(new SimpleTensor(shape, dataType, this.ActiveDevice, new float[size]));
    }

    public Task<INeuralTensor> OnesAsync(int[] shape, NeuralDataType dataType = NeuralDataType.Float32, CancellationToken cancellationToken = default)
    {
        var size = shape.Aggregate(1, (a, b) => a * b);
        var data = Enumerable.Repeat(1f, size).ToArray();
        return Task.FromResult<INeuralTensor>(new SimpleTensor(shape, dataType, this.ActiveDevice, data));
    }

    public Task<INeuralTensor> RandnAsync(int[] shape, float mean = 0f, float std = 1f, NeuralDataType dataType = NeuralDataType.Float32, CancellationToken cancellationToken = default)
    {
        var size = shape.Aggregate(1, (a, b) => a * b);
        var random = new Random();
        var data = Enumerable.Range(0, size)
            .Select(_ => (float)(random.NextDouble() * 2 - 1) * std + mean)
            .ToArray();
        return Task.FromResult<INeuralTensor>(new SimpleTensor(shape, dataType, this.ActiveDevice, data));
    }

    public async Task<INeuralTensor> AbsAsync(INeuralTensor tensor, CancellationToken cancellationToken = default)
    {
        var data = await tensor.GetDataAsFloatAsync();
        var result = data.Select(MathF.Abs).ToArray();
        return new SimpleTensor(tensor.Shape, tensor.DataType, this.ActiveDevice, result);
    }

    public async Task<INeuralTensor> WhereAsync(
        INeuralTensor condition,
        INeuralTensor trueVal,
        INeuralTensor falseVal,
        CancellationToken cancellationToken = default)
    {
        // ONNX backend CPU fallback - not ideal for large tensors
        var condData = await condition.GetDataAsFloatAsync();
        var trueData = await trueVal.GetDataAsFloatAsync();
        var falseData = await falseVal.GetDataAsFloatAsync();
        
        var result = new float[condData.Length];
        for (int i = 0; i < condData.Length; i++)
        {
            result[i] = condData[i] != 0f ? trueData[i] : falseData[i];
        }
        return new SimpleTensor(trueVal.Shape, trueVal.DataType, this.ActiveDevice, result);
    }

    public async Task<INeuralTensor> LessEqualAsync(INeuralTensor a, INeuralTensor b, CancellationToken cancellationToken = default)
    {
        var aData = await a.GetDataAsFloatAsync();
        var bData = await b.GetDataAsFloatAsync();
        var result = aData.Zip(bData, (x, y) => x <= y ? 1f : 0f).ToArray();
        return new SimpleTensor(a.Shape, NeuralDataType.Float32, this.ActiveDevice, result);
    }

    public async Task<INeuralTensor> GreaterEqualAsync(INeuralTensor a, INeuralTensor b, CancellationToken cancellationToken = default)
    {
        var aData = await a.GetDataAsFloatAsync();
        var bData = await b.GetDataAsFloatAsync();
        var result = aData.Zip(bData, (x, y) => x >= y ? 1f : 0f).ToArray();
        return new SimpleTensor(a.Shape, NeuralDataType.Float32, this.ActiveDevice, result);
    }

    #endregion

    #region Optimizer Methods (ONNX is inference-only, stubs for interface)

    public async Task<(INeuralTensor Parameters, SgdOptimizerState State)> ApplySgdAsync(
        INeuralTensor parameters,
        INeuralTensor gradients,
        float learningRate,
        SgdOptimizerState? state = null,
        float momentum = 0f,
        CancellationToken cancellationToken = default)
    {
        throw new NotSupportedException("ONNX Backend is inference-only and does not support training");
    }

    public async Task<(INeuralTensor Parameters, AdamOptimizerState State)> ApplyAdamAsync(
        INeuralTensor parameters,
        INeuralTensor gradients,
        float learningRate,
        AdamOptimizerState? state = null,
        float beta1 = 0.9f,
        float beta2 = 0.999f,
        float epsilon = 1e-8f,
        CancellationToken cancellationToken = default)
    {
        throw new NotSupportedException("ONNX Backend is inference-only and does not support training");
    }

    public async Task<(INeuralTensor Parameters, AdamWOptimizerState State)> ApplyAdamWAsync(
        INeuralTensor parameters,
        INeuralTensor gradients,
        float learningRate,
        AdamWOptimizerState? state = null,
        float beta1 = 0.9f,
        float beta2 = 0.999f,
        float epsilon = 1e-8f,
        float weightDecay = 0.01f,
        CancellationToken cancellationToken = default)
    {
        throw new NotSupportedException("ONNX Backend is inference-only and does not support training");
    }

    public async Task<(INeuralTensor Parameters, RmsPropOptimizerState State)> ApplyRmsPropAsync(
        INeuralTensor parameters,
        INeuralTensor gradients,
        float learningRate,
        RmsPropOptimizerState? state = null,
        float alpha = 0.99f,
        float epsilon = 1e-8f,
        CancellationToken cancellationToken = default)
    {
        throw new NotSupportedException("ONNX Backend is inference-only and does not support training");
    }

    #endregion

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
/// Compute device для ONNX
/// </summary>
public class OnnxComputeDevice : IComputeDevice
{
    public string DeviceId { get; }
    public ComputeDeviceType DeviceType { get; }
    public string DeviceName { get; }
    public long AvailableMemoryMB { get; }
    public long TotalMemoryMB { get; }

    public OnnxComputeDevice(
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
/// Загруженная ONNX модель
/// </summary>
public class OnnxLoadedModel : ILoadedModel
{
    private bool _disposed;
    private readonly InferenceSession _session;
    private readonly OnnxBackend _backend;

    public string ModelId { get; }
    public string ModelPath { get; }
    public IModelMetadata Metadata { get; }

    public OnnxLoadedModel(
        string modelId,
        string modelPath,
        IModelMetadata metadata,
        InferenceSession session,
        OnnxBackend backend
    )
    {
        ModelId = modelId;
        ModelPath = modelPath;
        Metadata = metadata;
        _session = session;
        _backend = backend;
    }

    public async Task<INeuralTensor> InferenceAsync(INeuralTensor input, CancellationToken cancellationToken = default)
    {
        if (_session == null)
            throw new ObjectDisposedException("Model has been disposed");

        try
        {
            var inputData = await input.GetDataAsFloatAsync();
            var inputTensor = new DenseTensor<float>(inputData, input.Shape);
            
            var inputName = _session.InputMetadata.Keys.First();
            var inputs = new List<NamedOnnxValue>
            {
                NamedOnnxValue.CreateFromTensor<float>(inputName, inputTensor)
            };
            
            using var results = _session.Run(inputs);
            var output = results.First();
            
            var outputTensor = output.AsTensor<float>();
            var outputData = outputTensor.ToArray();
            var outputShape = outputTensor.Dimensions.ToArray();
            
            return new SimpleTensor(outputShape, NeuralDataType.Float32, _backend.ActiveDevice, outputData);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"ONNX inference failed: {ex.Message}", ex);
        }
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
            _session?.Dispose();
            _disposed = true;
        }
    }
}