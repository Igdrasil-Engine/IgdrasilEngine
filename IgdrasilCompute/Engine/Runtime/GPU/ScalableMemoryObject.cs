using IgdrasilEngine.Engine.Utils.Structures;
using IgdrasilEngine.Engine.Exceptions;
using Silk.NET.OpenCL;

namespace IgdrasilEngine.Engine.Runtime.GPU;

/// <summary>
/// Масштабируемый объект памяти OpenCL, автоматически изменяющий размер при изменении размера связанного массива
/// </summary>
/// <typeparam name="T">Тип элементов массива</typeparam>
public class ScalableMemoryObject<T> : IDisposable, IPointable<nint> where T : unmanaged
{
    /// <summary>
    /// Связанный масштабируемый массив данных
    /// </summary>
    public ScalableArray<T> Data { get; }
    
    /// <summary>
    /// Указатель на объект памяти OpenCL
    /// </summary>
    private nint _pointer;
    private readonly CommandQueue _queue;
    private bool _disposed = false;

    /// <summary>
    /// Инициализирует масштабируемый объект памяти OpenCL с заданным массивом и флагами памяти
    /// </summary>
    /// <param name="queue">Очередь команд OpenCL</param>
    /// <param name="array">Связанный масштабируемый массив данных</param>
    /// <param name="flags">Флаги памяти OpenCL</param>
    /// <exception cref="ComputeException">Ошибка создания объекта памяти</exception>
    public ScalableMemoryObject(CommandQueue queue, ScalableArray<T> array, MemFlags flags)
    {
        Data = array;
        _queue = queue;
        Data.OnResize += OnArrayResize;
        Resize(flags | MemFlags.CopyHostPtr);
    }

    /// <summary>
    /// Инициализирует масштабируемый объект памяти OpenCL с заданным начальным размером и флагами памяти
    /// </summary>
    /// <param name="queue">Очередь команд OpenCL</param>
    /// <param name="startBatch">Начальный размер массива</param>
    /// <param name="flags">Флаги памяти OpenCL</param>
    /// <param name="scalingFactor">Коэффициент масштабирования массива</param>
    /// <exception cref="ComputeException">Ошибка создания объекта памяти</exception>
    public ScalableMemoryObject(CommandQueue queue, int startBatch, MemFlags flags, float scalingFactor = 2)
    {
        Data = new ScalableArray<T>(startBatch, scalingFactor);
        _queue = queue;
        Data.OnResize += OnArrayResize;
        Resize(flags | MemFlags.CopyHostPtr);
    }

    private void OnArrayResize()
    {
        if (_disposed) return;
        Resize(MemFlags.ReadWrite | MemFlags.CopyHostPtr);
    }
    /// <summary>
    /// Проверяет, был ли объект памяти освобожден
    /// </summary>
    private void ThrowIfDisposed() => 
        ObjectDisposedException.ThrowIf(_disposed, nameof(ScalableMemoryObject<T>));

    /// <summary>
    /// Изменяет размер объекта памяти OpenCL в соответствии с размером связанного массива
    /// </summary>
    /// <param name="flags">Флаги памяти OpenCL</param>
    /// <exception cref="ComputeException">Ошибка изменения размера объекта памяти</exception>
    private unsafe void Resize(MemFlags flags)
    {
        if (_pointer != IntPtr.Zero)
        {
            ComputeManager.Cl.Finish(((IPointable<nint>)_queue).Pointer);
            ComputeManager.Cl.ReleaseMemObject(_pointer);
        }
        fixed (void* ptr = Data.Buffer)
        {
            _pointer = ComputeManager.Cl.CreateBuffer(
                ((IPointable<nint>)_queue.Device.Context).Pointer,
                flags,
                (nuint)(System.Runtime.InteropServices.Marshal.SizeOf<T>() * Data.Buffer.Length),
                ptr,
                null
            );
        }
        if (_pointer == IntPtr.Zero)
            throw new ComputeException(ErrorCodes.MemObjectAllocationFailure, "CreateBuffer");
    }

    /// <summary>
    /// Читает данные из объекта памяти OpenCL в связанный массив
    /// </summary>
    /// <param name="offset">Смещение в элементах для чтения</param>
    /// <param name="size">Количество элементов для чтения</param>
    /// <exception cref="ComputeException">Ошибка чтения буфера</exception>
    public unsafe void Read(uint offset, uint size)
    {
        ThrowIfDisposed();
        fixed (void* ptr = Data.Buffer)
        {
            var code = ComputeManager.Cl.EnqueueReadBuffer(
                ((IPointable<nint>)_queue).Pointer, 
                _pointer, 
                true, 
                (nuint)(offset * System.Runtime.InteropServices.Marshal.SizeOf<T>()), 
                (nuint)(size * System.Runtime.InteropServices.Marshal.SizeOf<T>()), 
                ptr, 
                0, 
                null, 
                null
            );
            if (code != (int)ErrorCodes.Success)
                throw new ComputeException((ErrorCodes)code, "EnqueueReadBuffer");
        }
    }

    /// <summary>
    /// Читает все данные из объекта памяти OpenCL в связанный массив
    /// </summary>
    /// <exception cref="ComputeException">Ошибка чтения буфера</exception>
    public void Read() => Read(0, (uint)Data.Buffer.Length);

    /// <summary>
    /// Записывает данные из связанного массива в объект памяти OpenCL
    /// </summary>
    /// <param name="offset">Смещение в элементах для записи</param>
    /// <param name="size">Количество элементов для записи</param>
    /// <exception cref="ComputeException">Ошибка записи буфера</exception>
    public unsafe void Write(uint offset, uint size)
    {
        ThrowIfDisposed();
        fixed (void* ptr = Data.Buffer)
        {
            var code = ComputeManager.Cl.EnqueueWriteBuffer(
                ((IPointable<nint>)_queue).Pointer, 
                _pointer, 
                true, 
                (nuint)(offset * System.Runtime.InteropServices.Marshal.SizeOf<T>()), 
                (nuint)(size * System.Runtime.InteropServices.Marshal.SizeOf<T>()), 
                ptr, 
                0, 
                null, 
                null
            );
            if (code != (int)ErrorCodes.Success)
                throw new ComputeException((ErrorCodes)code, "EnqueueWriteBuffer");
        }
    }

    /// <summary>
    /// Записывает все данные из связанного массива в объект памяти OpenCL
    /// </summary>
    /// <exception cref="ComputeException">Ошибка записи буфера</exception>
    public void Write() => Write(0, (uint)Data.Buffer.Length);

    /// <summary>
    /// Получает свойство объекта памяти OpenCL
    /// </summary>
    /// <typeparam name="T1">Тип свойства</typeparam>
    /// <param name="info">Тип запрашиваемой информации</param>
    /// <param name="value">Переменная для хранения значения свойства</param>
    /// <exception cref="ComputeException">Ошибка получения информации об объекте памяти</exception>
    public unsafe void GetProperty<T1>(MemInfo info, out T1 value) where T1 : unmanaged
    {
        ThrowIfDisposed();
        var code = ComputeManager.Cl.GetMemObjectInfo(
            _pointer,
            info,
            (nuint)sizeof(T1),
            out value,
            out _
        );
        if (code != (int)ErrorCodes.Success)
            throw new ComputeException((ErrorCodes)code, "GetMemObjectInfo");
    }

    /// <summary>
    /// Освобождает ресурсы объекта памяти OpenCL
    /// </summary>
    public void Dispose()
    {
        if (_disposed) return;

        Data.OnResize -= OnArrayResize;
        
        if (_pointer != IntPtr.Zero)
            ComputeManager.Cl.ReleaseMemObject(_pointer);
        
        _pointer = IntPtr.Zero;
        _disposed = true;
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Деструктор для освобождения ресурсов
    /// </summary>
    ~ScalableMemoryObject() => Dispose();

    nint IPointable<nint>.Pointer
    {
        get
        {
            ThrowIfDisposed();
            return _pointer;
        }
    }
}