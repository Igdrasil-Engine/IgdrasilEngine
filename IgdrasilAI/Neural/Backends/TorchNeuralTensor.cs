using IgdrasilEngine.Engine.AI.Neural.Core;
using TorchSharp;
using static TorchSharp.torch;

namespace IgdrasilEngine.Engine.AI.Neural.Backends;

/// <summary>
/// Обертка для Torch Tensor
/// </summary>
internal class TorchNeuralTensor : INeuralTensor
{
    public Tensor UnderlyingTensor { get; }
    private readonly IComputeDevice? _device;

    public TorchNeuralTensor(Tensor tensor, IComputeDevice? device = null)
    {
        UnderlyingTensor = tensor;
        _device = device;
    }

    public int[] Shape => UnderlyingTensor.shape.Select(x => (int)x).ToArray();
    
    public NeuralDataType DataType => UnderlyingTensor.dtype switch
    {
        var dt when dt == ScalarType.Float32 => NeuralDataType.Float32,
        var dt when dt == ScalarType.Float64 => NeuralDataType.Float64,
        var dt when dt == ScalarType.Int32 => NeuralDataType.Int32,
        var dt when dt == ScalarType.Int64 => NeuralDataType.Int64,
        var dt when dt == ScalarType.Byte => NeuralDataType.UInt8,
        _ => NeuralDataType.Float32
    };

    public IComputeDevice Device => _device ?? new TorchComputeDevice("cpu", ComputeDeviceType.CPU, "CPU", 0, 0);

    public Task<float[]> GetDataAsFloatAsync()
    {
        var data = UnderlyingTensor.data<float>().ToArray();
        return Task.FromResult(data);
    }

    public Task<int[]> GetDataAsIntAsync()
    {
        var data = UnderlyingTensor.data<int>().ToArray();
        return Task.FromResult(data);
    }

    public Task SetDataAsync(Array data)
    {
        throw new NotSupportedException("SetData not supported for TorchNeuralTensor. Create new tensor instead.");
    }

    public Task<INeuralTensor> MoveToDeviceAsync(IComputeDevice device)
    {
        var deviceType = device.DeviceType == ComputeDeviceType.CUDA ? CUDA : CPU;
        var movedTensor = UnderlyingTensor.to(deviceType);
        return Task.FromResult<INeuralTensor>(new TorchNeuralTensor(movedTensor, device));
    }

    public INeuralTensor Clone()
    {
        return new TorchNeuralTensor(UnderlyingTensor.clone(), _device);
    }

    public Task<INeuralTensor> NormalizeAsync()
    {
        var mean = UnderlyingTensor.mean();
        var std = UnderlyingTensor.std();
        var normalized = (UnderlyingTensor - mean) / std;
        return Task.FromResult<INeuralTensor>(new TorchNeuralTensor(normalized, _device));
    }

    public Task<INeuralTensor> ApplyActivationAsync(ActivationFunction activation)
    {
        var result = activation switch
        {
            ActivationFunction.ReLU => torch.nn.functional.relu(UnderlyingTensor),
            ActivationFunction.Sigmoid => torch.sigmoid(UnderlyingTensor),
            ActivationFunction.Tanh => torch.tanh(UnderlyingTensor),
            ActivationFunction.Softmax => torch.nn.functional.softmax(UnderlyingTensor, -1),
            ActivationFunction.GELU => torch.nn.functional.gelu(UnderlyingTensor),
            _ => throw new NotSupportedException($"Activation {activation} not supported")
        };
        return Task.FromResult<INeuralTensor>(new TorchNeuralTensor(result, _device));
    }

    public void Dispose()
    {
        UnderlyingTensor?.Dispose();
    }
}
