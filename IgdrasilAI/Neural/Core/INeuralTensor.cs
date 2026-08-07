namespace IgdrasilEngine.Engine.AI.Neural.Core;

/// <summary>
/// Унифицированный тензор для работы со всеми бэкендами
/// </summary>
public interface INeuralTensor : IDisposable
{
    /// <summary>
    /// Форма тензора
    /// </summary>
    int[] Shape { get; }
    
    /// <summary>
    /// Тип данных
    /// </summary>
    NeuralDataType DataType { get; }
    
    /// <summary>
    /// Устройство, на котором находится тензор
    /// </summary>
    IComputeDevice Device { get; }
    
    /// <summary>
    /// Получить данные как массив float
    /// </summary>
    Task<float[]> GetDataAsFloatAsync();
    
    /// <summary>
    /// Получить данные как массив int
    /// </summary>
    Task<int[]> GetDataAsIntAsync();
    
    /// <summary>
    /// Установить данные
    /// </summary>
    Task SetDataAsync(Array data);
    
    /// <summary>
    /// Переместить тензор на другое устройство
    /// </summary>
    Task<INeuralTensor> MoveToDeviceAsync(IComputeDevice device);
    
    /// <summary>
    /// Клонировать тензор
    /// </summary>
    INeuralTensor Clone();
    
    /// <summary>
    /// Нормализовать значения (mean=0, std=1)
    /// </summary>
    Task<INeuralTensor> NormalizeAsync();
    
    /// <summary>
    /// Применить функцию активации
    /// </summary>
    Task<INeuralTensor> ApplyActivationAsync(ActivationFunction activation);
}

/// <summary>
/// Функция активации
/// </summary>
public enum ActivationFunction
{
    ReLU,
    Sigmoid,
    Tanh,
    Softmax,
    SoftPlus,
    ELU,
    GELU,
    Identity
}

/// <summary>
/// Простая реализация тензора (для CPU)
/// </summary>
public class SimpleTensor : INeuralTensor
{
    private bool _disposed;

    public int[] Shape { get; }
    public NeuralDataType DataType { get; }
    public IComputeDevice Device { get; }
    
    private float[]? _floatData;
    private int[]? _intData;

    public SimpleTensor(int[] shape, NeuralDataType dataType, IComputeDevice device, float[]? data = null)
    {
        Shape = shape;
        DataType = dataType;
        Device = device;
        
        if (data != null)
        {
            _floatData = data;
        }
        else
        {
            var totalSize = shape.Aggregate(1, (a, b) => a * b);
            _floatData = new float[totalSize];
        }
    }

    public Task<float[]> GetDataAsFloatAsync()
    {
        if (DataType != NeuralDataType.Float32)
            throw new InvalidOperationException("Cannot get as float when data type is not Float32");
        
        return Task.FromResult(_floatData ?? Array.Empty<float>());
    }

    public Task<int[]> GetDataAsIntAsync()
    {
        if (DataType != NeuralDataType.Int32 && DataType != NeuralDataType.Int64)
            throw new InvalidOperationException("Cannot get as int when data type is not Int");
        
        return Task.FromResult(_intData ?? Array.Empty<int>());
    }

    public Task SetDataAsync(Array data)
    {
        if (DataType == NeuralDataType.Float32 || DataType == NeuralDataType.Float64)
        {
            _floatData = (float[])data;
        }
        else if (DataType == NeuralDataType.Int32 || DataType == NeuralDataType.Int64)
        {
            _intData = (int[])data;
        }
        
        return Task.CompletedTask;
    }

    public async Task<INeuralTensor> MoveToDeviceAsync(IComputeDevice device)
    {
        // В простой реализации все на CPU
        if (device.DeviceType != ComputeDeviceType.CPU)
            throw new NotSupportedException("SimpleTensor only supports CPU");
        
        return await Task.FromResult(this);
    }

    public INeuralTensor Clone()
    {
        var clonedData = _floatData?.ToArray();
        return new SimpleTensor(Shape, DataType, Device, clonedData);
    }

    public async Task<INeuralTensor> NormalizeAsync()
    {
        if (_floatData == null)
            return this;
        
        var data = _floatData.ToArray();
        var mean = data.Average();
        var variance = data.Average(x => (x - mean) * (x - mean));
        var std = MathF.Sqrt((float)variance);
        
        for (int i = 0; i < data.Length; i++)
        {
            data[i] = (data[i] - (float)mean) / (std + 1e-8f);
        }
        
        return await Task.FromResult(new SimpleTensor(Shape, DataType, Device, data));
    }

    public async Task<INeuralTensor> ApplyActivationAsync(ActivationFunction activation)
    {
        if (_floatData == null)
            return this;
        
        var data = _floatData.ToArray();
        
        for (int i = 0; i < data.Length; i++)
        {
            data[i] = activation switch
            {
                ActivationFunction.ReLU => MathF.Max(0, data[i]),
                ActivationFunction.Sigmoid => 1 / (1 + MathF.Exp(-data[i])),
                ActivationFunction.Tanh => MathF.Tanh(data[i]),
                ActivationFunction.SoftPlus => MathF.Log(1 + MathF.Exp(data[i])),
                ActivationFunction.GELU => data[i] * 0.5f * (1 + MathF.Tanh(MathF.Sqrt(2 / MathF.PI) * (data[i] + 0.044715f * data[i] * data[i] * data[i]))),
                ActivationFunction.Identity => data[i],
                _ => data[i]
            };
        }
        
        return await Task.FromResult(new SimpleTensor(Shape, DataType, Device, data));
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            _floatData = null;
            _intData = null;
            _disposed = true;
        }
    }
}
