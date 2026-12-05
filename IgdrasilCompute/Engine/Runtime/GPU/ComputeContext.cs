using IgdrasilEngine.Engine.Exceptions;
using Silk.NET.OpenCL;

namespace IgdrasilEngine.Engine.Runtime.GPU;

/// <summary>
/// Контекст OpenCL для выполнения вычислений
/// </summary>
public class ComputeContext : IDisposable, IPointable<nint>
{
    /// <summary>
    /// Указатель на контекст OpenCL
    /// </summary>
    private nint Pointer { get; set; }

    private bool _disposed = false;

    /// <summary>Creates a context containing exactly the selected physical device, without fallback to another GPU.</summary>
    /// <param name="device">A descriptor returned by device enumeration, typically matched to a Vulkan UUID.</param>
    public unsafe ComputeContext(ComputeDeviceDescriptor device)
    {
        ArgumentNullException.ThrowIfNull(device);
        nint* properties = stackalloc nint[] { (nint)ContextProperties.Platform, device.Platform, 0 };
        var target = device.Device;
        Pointer = ComputeManager.Cl.CreateContext(properties, 1, &target, null, null, out var error);
        if (error == 0 && Pointer != 0) return;
        if (Pointer != 0) ComputeManager.Cl.ReleaseContext(Pointer);
        Pointer = 0;
        throw new ComputeException((ErrorCodes)(error == 0 ? (int)ErrorCodes.InvalidContext : error), "CreateSelectedDeviceContext");
    }
    
    /// <summary>
    /// Создает новый контекст OpenCL, выбирая предпочтительное устройство (GPU или CPU)
    /// </summary>
    /// <param name="preferredType">Предпочтительный тип устройства для выполнения вычислений (по умолчанию GPU)</param>
    /// <param name="secondaryType">Вторичный тип устройства для выполнения вычислений, если предпочтительный недоступен (по умолчанию CPU)</param>
    /// <exception cref="ComputeException">Ошибка создания очереди команд</exception>
    public ComputeContext(DeviceType preferredType = DeviceType.Gpu, DeviceType secondaryType = DeviceType.Cpu)
        : this(preferredType, secondaryType, requireDoublePrecision: false)
    {
    }

    /// <summary>Creates a context on a device satisfying the required floating-point precision.</summary>
    /// <param name="preferredType">Preferred device type, tried across all platforms first.</param>
    /// <param name="secondaryType">Fallback device type when no suitable preferred device can create a context.</param>
    /// <param name="requireDoublePrecision">Requires nonzero double-precision capabilities; incompatible devices are skipped.</param>
    /// <exception cref="ComputeException">No suitable device can create a context.</exception>
    public ComputeContext(DeviceType preferredType, DeviceType secondaryType, bool requireDoublePrecision)
    {
        Pointer = ComputeManager.CreateContext(preferredType, secondaryType, requireDoublePrecision);
        if (Pointer == IntPtr.Zero)
            throw new ComputeException(ErrorCodes.InvalidContext, requireDoublePrecision ? "CreateContext(FP64 required)" : "CreateContext");
    }
    /// <summary>
    /// Проверяет, был ли контекст OpenCL освобожден
    /// </summary>
    private void ThrowIfDisposed() => 
        ObjectDisposedException.ThrowIf(_disposed, nameof(ComputeContext));
    
    /// <summary>
    /// Освобождает ресурсы, связанные с контекстом OpenCL, и предотвращает дальнейшее использование объекта после вызова Dispose
    /// </summary>
    public void Dispose()
    {
        if (_disposed) return;
        ProgramCache.ReleaseContext(this);

        if (Pointer != IntPtr.Zero)
            ComputeManager.Cl.ReleaseContext(Pointer);
        
        Pointer = IntPtr.Zero;
        _disposed = true;
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Деструктор для освобождения контекста OpenCL, если он не был явно освобожден через Dispose
    /// </summary>
    ~ComputeContext() => Dispose();

    nint IPointable<nint>.Pointer
    {
        get
        {
            ThrowIfDisposed();
            return Pointer;
        }
    }
}
