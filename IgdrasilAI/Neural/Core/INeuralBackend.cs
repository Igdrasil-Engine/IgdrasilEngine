namespace IgdrasilEngine.Engine.AI.Neural.Core;

/// <summary>
/// Бэкенд для выполнения нейросетевых операций
/// </summary>
public interface INeuralBackend : INeuralComponent
{
    /// <summary>
    /// Доступные вычислительные устройства
    /// </summary>
    IReadOnlyList<IComputeDevice> AvailableDevices { get; }
    
    /// <summary>
    /// Текущее активное устройство
    /// </summary>
    IComputeDevice ActiveDevice { get; set; }
    
    /// <summary>
    /// Загрузить модель из пути
    /// </summary>
    Task<ILoadedModel> LoadModelAsync(string modelPath, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Поддерживает ли бэкенд асинхронный inference
    /// </summary>
    bool SupportsAsyncInference { get; }
    
    /// <summary>
    /// Информация о версии бэкенда
    /// </summary>
    string BackendVersion { get; }
}

/// <summary>
/// Вычислительное устройство (CPU, GPU и т.д.)
/// </summary>
public interface IComputeDevice
{
    /// <summary>
    /// Уникальный идентификатор
    /// </summary>
    string DeviceId { get; }
    
    /// <summary>
    /// Тип устройства
    /// </summary>
    ComputeDeviceType DeviceType { get; }
    
    /// <summary>
    /// Название (например, "NVIDIA RTX 3090")
    /// </summary>
    string DeviceName { get; }
    
    /// <summary>
    /// Доступная память в MB
    /// </summary>
    long AvailableMemoryMB { get; }
    
    /// <summary>
    /// Всего памяти в MB
    /// </summary>
    long TotalMemoryMB { get; }
}

/// <summary>
/// Тип вычислительного устройства
/// </summary>
public enum ComputeDeviceType
{
    /// <summary>
    /// CPU
    /// </summary>
    CPU,
    
    /// <summary>
    /// NVIDIA GPU
    /// </summary>
    CUDA,
    
    /// <summary>
    /// AMD GPU
    /// </summary>
    HIP,
    
    /// <summary>
    /// Intel GPU / Arc
    /// </summary>
    OneAPI,
    
    /// <summary>
    /// Apple Metal
    /// </summary>
    Metal,
    
    /// <summary>
    /// TPU
    /// </summary>
    TPU,
    
    /// <summary>
    /// Другое
    /// </summary>
    Other
}

/// <summary>
/// Загруженная модель
/// </summary>
public interface ILoadedModel : IDisposable
{
    /// <summary>
    /// ID модели
    /// </summary>
    string ModelId { get; }
    
    /// <summary>
    /// Путь к модели
    /// </summary>
    string ModelPath { get; }
    
    /// <summary>
    /// Метаданные модели
    /// </summary>
    IModelMetadata Metadata { get; }
    
    /// <summary>
    /// Выполнить inference
    /// </summary>
    Task<INeuralTensor> InferenceAsync(INeuralTensor input, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Streaming inference (для генеративных моделей)
    /// </summary>
    IAsyncEnumerable<INeuralTensor> InferenceStreamAsync(INeuralTensor input, CancellationToken cancellationToken = default);
}

/// <summary>
/// Метаданные модели
/// </summary>
public interface IModelMetadata
{
    /// <summary>
    /// Название модели
    /// </summary>
    string Name { get; }
    
    /// <summary>
    /// Версия
    /// </summary>
    string Version { get; }
    
    /// <summary>
    /// Тип (LLM, ImageClassifier, ObjectDetector и т.д.)
    /// </summary>
    string ModelType { get; }
    
    /// <summary>
    /// Входные слои
    /// </summary>
    IReadOnlyList<ITensorShape> InputShapes { get; }
    
    /// <summary>
    /// Выходные слои
    /// </summary>
    IReadOnlyList<ITensorShape> OutputShapes { get; }
    
    /// <summary>
    /// Размер модели в MB
    /// </summary>
    long SizeMB { get; }
    
    /// <summary>
    /// Дополнительные параметры
    /// </summary>
    IReadOnlyDictionary<string, object> Parameters { get; }
}

/// <summary>
/// Реализация метаданных
/// </summary>
public record ModelMetadata(
    string Name,
    string Version,
    string ModelType,
    IReadOnlyList<ITensorShape> InputShapes,
    IReadOnlyList<ITensorShape> OutputShapes,
    long SizeMB = 0,
    IReadOnlyDictionary<string, object>? Parameters = null
) : IModelMetadata
{
    public IReadOnlyDictionary<string, object> Parameters { get; init; } = Parameters ?? new Dictionary<string, object>();
}

/// <summary>
/// Форма тензора
/// </summary>
public interface ITensorShape
{
    /// <summary>
    /// Размеры
    /// </summary>
    int[] Shape { get; }
    
    /// <summary>
    /// Тип данных
    /// </summary>
    NeuralDataType DataType { get; }
    
    /// <summary>
    /// Название слоя
    /// </summary>
    string? LayerName { get; }
    
    /// <summary>
    /// Общее количество элементов
    /// </summary>
    long TotalElements => Shape.Aggregate(1L, (a, b) => a * b);
}

/// <summary>
/// Реализация формы тензора
/// </summary>
public record TensorShape(
    int[] Shape,
    NeuralDataType DataType,
    string? LayerName = null
) : ITensorShape;

/// <summary>
/// Тип данных для тензора
/// </summary>
public enum NeuralDataType
{
    Float32,
    Float64,
    Int32,
    Int64,
    UInt8,
    Bool,
    Complex64,
    BFloat16,
    Float16
}
