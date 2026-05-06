using IgdrasilEngine.Engine.Exceptions;
using IgdrasilLogging.Engine.Logging;
using Silk.NET.OpenCL;

namespace IgdrasilEngine.Engine.Runtime.GPU;

/// <summary>
/// Очередь команд OpenCL для выполнения вычислений на GPU
/// </summary>
public class CommandQueue : IDisposable, IPointable<nint>
{
    /// <summary>
    /// Указатель на очередь команд OpenCL
    /// </summary>
    private nint Pointer { get; set; }
    
    /// <summary>
    /// Устройство, на котором выполняется очередь
    /// </summary>
    public ComputeDevice Device { get; private init; }
    internal KernelDebugSession? KernelDebugSession { get; private set; }

    private bool _disposed = false;

    /// <summary>
    /// Создает новую очередь команд OpenCL
    /// </summary>
    /// <param name="device">Устройство OpenCL, на котором будет выполняться очередь команд</param>
    /// <exception cref="ComputeException">Ошибка создания очереди команд</exception>
    public CommandQueue(ComputeDevice device)
    {
        var ptr = ComputeManager.CreateCommandQueue(device);
        Device = device;
        Pointer = ptr;
        if (Pointer == IntPtr.Zero)
            throw new ComputeException(ErrorCodes.InvalidCommandQueue, "CreateCommandQueue");
    }
    /// <summary>
    /// Проверяет, была ли очередь команд освобождена
    /// </summary>
    private void ThrowIfDisposed() => 
        ObjectDisposedException.ThrowIf(_disposed, nameof(CommandQueue));

    /// <summary>
    /// Ожидает завершения всех команд в очереди OpenCL
    /// </summary>
    /// <exception cref="ComputeException">Ошибка ожидания завершения команд</exception>
    public void Wait()
    {
        ThrowIfDisposed();
        var errNum = ComputeManager.Cl.Finish(Pointer); 
        if (errNum != (int)ErrorCodes.Success)
            throw new ComputeException((ErrorCodes)errNum, "Finish");
        KernelDebugSession?.FlushToLogger();
    }

    /// <summary>
    /// Сбрасывает все команды в очереди (но не ждет завершения)
    /// </summary>
    /// <exception cref="ComputeException">Ошибка сброса команд</exception>
    public void Flush()
    {
        ThrowIfDisposed();
        var errNum = ComputeManager.Cl.Flush(Pointer);
        if (errNum != (int)ErrorCodes.Success)
            throw new ComputeException((ErrorCodes)errNum, "Flush");
    }

    /// <summary>
    /// Включает автоматический сбор GPU debug-сообщений из пользовательского буфера ядра.
    /// </summary>
    /// <param name="logger">Логгер, в который будут сливаться сообщения после Wait()</param>
    /// <param name="maxMessages">Максимальное число сообщений за один проход</param>
    /// <param name="messageBytes">Размер одного сообщения в байтах</param>
    /// <param name="messagePrefix">Префикс для сообщений в логе</param>
    public void EnableKernelDebug(ILogger logger, uint maxMessages = 256, uint messageBytes = 160)
    {
        ThrowIfDisposed();
        DisableKernelDebug();
        KernelDebugSession = new KernelDebugSession(this, logger, maxMessages, messageBytes);
    }

    /// <summary>
    /// Отключает автоматический сбор GPU debug-сообщений.
    /// </summary>
    public void DisableKernelDebug()
    {
        if (KernelDebugSession == null)
            return;

        KernelDebugSession.Dispose();
        KernelDebugSession = null;
    }

    /// <summary>
    /// Освобождает ресурсы, связанные с очередью команд OpenCL
    /// </summary>
    public void Dispose()
    {
        if (_disposed) return;

        DisableKernelDebug();

        if (Pointer != IntPtr.Zero)
            ComputeManager.Cl.ReleaseCommandQueue(Pointer);
        
        Pointer = IntPtr.Zero;
        _disposed = true;
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Деструктор для освобождения очереди команд
    /// </summary>
    ~CommandQueue() => Dispose();

    nint IPointable<nint>.Pointer
    {
        get
        {
            ThrowIfDisposed();
            return Pointer;
        }
    }
}
