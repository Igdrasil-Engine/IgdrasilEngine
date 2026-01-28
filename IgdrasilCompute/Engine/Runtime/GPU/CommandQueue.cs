using IgdrasilEngine.Engine.Exceptions;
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
    public nint Device => ComputeManager.Device;
    
    /// <summary>
    /// Контекст OpenCL
    /// </summary>
    public nint Context => ComputeManager.Context;

    private bool _disposed = false;

    /// <summary>
    /// Создает новую очередь команд OpenCL
    /// </summary>
    /// <exception cref="ComputeException">Ошибка создания очереди команд</exception>
    public CommandQueue()
    {
        Pointer = ComputeManager.CreateCommandQueue();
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
    /// Освобождает ресурсы, связанные с очередью команд OpenCL
    /// </summary>
    public void Dispose()
    {
        if (_disposed) return;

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