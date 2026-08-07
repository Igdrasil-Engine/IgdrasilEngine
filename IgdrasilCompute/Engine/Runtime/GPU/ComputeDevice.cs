using IgdrasilEngine.Engine.Exceptions;
using Silk.NET.OpenCL;

namespace IgdrasilEngine.Engine.Runtime.GPU;


/// <summary>
/// Устройство OpenCL для выполнения вычислений на GPU
/// </summary>
public class ComputeDevice : IDisposable, IPointable<nint>
{
    /// <summary>
    /// Указатель на устройство OpenCL
    /// </summary>
    private nint Pointer { get; set; }
    
    /// <summary>
    /// Контекст OpenCL для выполнения вычислений
    /// </summary>
    public ComputeContext Context { get; private init; }

    private bool _disposed = false;
    
    /// <summary>
    /// Создает новое устройство OpenCL, связанное с данным контекстом
    /// </summary>
    /// <param name="context">Контекст OpenCL для выполнения вычислений</param>
    /// <param name="index">Индекс устройства в контексте, если имеется несколько устройств. По умолчанию 0</param>
    /// <exception cref="ComputeException">Ошибка создания очереди команд</exception>
    public ComputeDevice(ComputeContext context, int index = 0)
    {
        Context = context;
        Pointer = ComputeManager.CreateDevice(context, index);
        if (Pointer == IntPtr.Zero)
            throw new ComputeException(ErrorCodes.InvalidDevice, "CreateDevice");
    }
    /// <summary>
    /// Проверяет, было ли устройство OpenCL освобождено
    /// </summary>
    private void ThrowIfDisposed() => 
        ObjectDisposedException.ThrowIf(_disposed, nameof(ComputeDevice));
    
    /// <summary>
    /// Освобождает ресурсы, связанные с устройством OpenCL, и предотвращает дальнейшее использование объекта после вызова Dispose
    /// </summary>
    public void Dispose()
    {
        if (_disposed) return;

        if (Pointer != IntPtr.Zero)
            ComputeManager.Cl.ReleaseDevice(Pointer);
        
        Pointer = IntPtr.Zero;
        _disposed = true;
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Деструктор для освобождения ресурсов, если Dispose не был вызван явно. Вызывает Dispose для очистки ресурсов, связанных с устройством OpenCL, и предотвращает утечки памяти
    /// </summary>
    ~ComputeDevice() => Dispose();

    nint IPointable<nint>.Pointer
    {
        get
        {
            ThrowIfDisposed();
            return Pointer;
        }
    }
}