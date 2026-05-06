using System.Runtime.InteropServices;
using IgdrasilEngine.Engine.Exceptions;
using Silk.NET.OpenCL;

namespace IgdrasilEngine.Engine.Runtime.GPU;

/// <summary>
/// Объект памяти OpenCL для хранения данных на GPU
/// </summary>
/// <typeparam name="T">Тип данных, хранящихся в объекте памяти</typeparam>
public class MemoryObject<T> : IDisposable, IPointable<nint> where T : unmanaged
{
    /// <summary>
    /// Указатель на объект памяти OpenCL
    /// </summary>
    private nint Pointer { get; set; }

    /// <summary>
    /// Количество элементов в буфере
    /// </summary>
    public uint Count { get; private set; }
    
    /// <summary>
    /// Количество байт у типа
    /// </summary>
    public int TypeBytes { get; } = Marshal.SizeOf(typeof(T));

    /// <summary>
    /// Размер буфера в байтах
    /// </summary>
    public nuint SizeInBytes => (nuint)(Count * TypeBytes);

    /// <summary>
    /// Флаги памяти этого объекта
    /// </summary>
    public MemFlags Flags { get; private set; }

    private bool _disposed = false;

    /// <summary>
    /// Инициализирует объект памяти OpenCL с заданным буфером и флагами
    /// </summary>
    /// <param name="buffer">Массив данных для инициализации объекта памяти</param>
    /// <param name="flags">Флаги памяти OpenCL</param>
    /// <exception cref="ComputeException">Ошибка создания объекта памяти OpenCL</exception>
    public unsafe MemoryObject(ComputeContext context, T[] buffer, MemFlags flags)
    {
        Count = (uint)buffer.Length;
        Flags = flags;
        
        fixed (void* ptr = buffer)
        {
            Pointer = ComputeManager.Cl.CreateBuffer(
                ((IPointable<nint>)context).Pointer,
                flags | MemFlags.CopyHostPtr,
                SizeInBytes,
                ptr,
                null
            );
        }
        if (Pointer == IntPtr.Zero)
            throw new ComputeException(ErrorCodes.MemObjectAllocationFailure, "CreateBuffer");
    }

    /// <summary>
    /// Инициализирует объект памяти OpenCL с заданным размером и флагами
    /// </summary>
    /// <param name="context">Контекст OpenCL для выполнения вычислений</param>
    /// <param name="size">Размер объекта памяти в элементах типа T</param>
    /// <param name="flags">Флаги памяти OpenCL</param>
    /// <exception cref="ComputeException">Ошибка создания объекта памяти OpenCL</exception>
    public unsafe MemoryObject(ComputeContext context, uint size, MemFlags flags)
    {
        Count = size;
        Flags = flags;
        
        Pointer = ComputeManager.Cl.CreateBuffer(
            ((IPointable<nint>)context).Pointer,
            flags,
            SizeInBytes,
            null,
            null
        );
        if (Pointer == IntPtr.Zero)
            throw new ComputeException(ErrorCodes.MemObjectAllocationFailure, "CreateBuffer");
    }

    /// <summary>
    /// Создает буфер только для чтения с данными
    /// </summary>
    public static MemoryObject<T> CreateReadOnly(ComputeContext context, T[] data) => new(context, data, MemFlags.ReadOnly);

    /// <summary>
    /// Создает буфер для чтения и записи
    /// </summary>
    public static MemoryObject<T> CreateReadWrite(ComputeContext context, uint size) => new(context, size, MemFlags.ReadWrite);

    /// <summary>
    /// Создает буфер только для записи
    /// </summary>
    public static MemoryObject<T> CreateWriteOnly(ComputeContext context, uint size) => new(context, size, MemFlags.WriteOnly);
    /// <summary>
    /// Проверяет, был ли объект памяти освобожден
    /// </summary>
    private void ThrowIfDisposed() =>
        ObjectDisposedException.ThrowIf(_disposed, nameof(MemoryObject<T>));

    /// <summary>
    /// Читает данные из объекта памяти в указанный буфер
    /// </summary>
    /// <param name="queue">Очередь команд для выполнения операции чтения</param>
    /// <param name="offset">Смещение в объекте памяти в элементах типа T</param>
    /// <param name="buffer">Буфер для чтения данных</param>
    /// <exception cref="ComputeException">Ошибка чтения данных из объекта памяти</exception>
    public unsafe void Read(CommandQueue queue, uint offset, T[] buffer)
    {
        ThrowIfDisposed();
        fixed (void* ptr = buffer)
        {
            var errNum = ComputeManager.Cl.EnqueueReadBuffer(
                ((IPointable<nint>)queue).Pointer, 
                Pointer, 
                true, 
                (nuint)(offset * TypeBytes), 
                (nuint)(buffer.Length * TypeBytes), 
                ptr, 
                0, 
                null, 
                null
            );
            if (errNum != (int)ErrorCodes.Success)
                throw new ComputeException((ErrorCodes)errNum, "EnqueueReadBuffer");
        }
    }

    /// <summary>
    /// Читает данные из объекта памяти в Span
    /// </summary>
    /// <param name="queue">Очередь команд для выполнения операции чтения</param>
    /// <param name="offset">Смещение в объекте памяти в элементах типа T</param>
    /// <param name="buffer">Span для чтения данных</param>
    /// <exception cref="ComputeException">Ошибка чтения данных из объекта памяти</exception>
    public unsafe void Read(CommandQueue queue, uint offset, Span<T> buffer)
    {
        ThrowIfDisposed();
        fixed (T* ptr = buffer)
        {
            var errNum = ComputeManager.Cl.EnqueueReadBuffer(
                ((IPointable<nint>)queue).Pointer,
                Pointer,
                true,
                (nuint)(offset * TypeBytes),
                (nuint)(buffer.Length * TypeBytes),
                ptr,
                0,
                null,
                null
            );
            if (errNum != (int)ErrorCodes.Success)
                throw new ComputeException((ErrorCodes)errNum, "EnqueueReadBuffer");
        }
    }

    /// <summary>
    /// Записывает данные из указанного буфера в объект памяти
    /// </summary>
    /// <param name="queue">Очередь команд для выполнения операции записи</param>
    /// <param name="offset">Смещение в объекте памяти в элементах типа T</param>
    /// <param name="buffer">Буфер с данными для записи</param>
    /// <exception cref="ComputeException">Ошибка записи данных в объект памяти</exception>
    public unsafe void Write(CommandQueue queue, uint offset, T[] buffer)
    {
        ThrowIfDisposed();
        fixed (void* ptr = buffer)
        {
            var errNum = ComputeManager.Cl.EnqueueWriteBuffer(
                ((IPointable<nint>)queue).Pointer, 
                Pointer, 
                true, 
                (nuint)(offset * TypeBytes), 
                (nuint)(buffer.Length * TypeBytes), 
                ptr, 
                0, 
                null, 
                null
            );
            if (errNum != (int)ErrorCodes.Success)
                throw new ComputeException((ErrorCodes)errNum, "EnqueueWriteBuffer");
        }
    }

    /// <summary>
    /// Записывает данные из ReadOnlySpan в объект памяти
    /// </summary>
    /// <param name="queue">Очередь команд для выполнения операции записи</param>
    /// <param name="offset">Смещение в объекте памяти в элементах типа T</param>
    /// <param name="data">Данные для записи</param>
    /// <exception cref="ComputeException">Ошибка записи данных в объект памяти</exception>
    public unsafe void Write(CommandQueue queue, uint offset, ReadOnlySpan<T> data)
    {
        ThrowIfDisposed();
        fixed (T* ptr = data)
        {
            var errNum = ComputeManager.Cl.EnqueueWriteBuffer(
                ((IPointable<nint>)queue).Pointer,
                Pointer,
                true,
                (nuint)(offset * TypeBytes),
                (nuint)(data.Length * TypeBytes),
                ptr,
                0,
                null,
                null
            );
            if (errNum != (int)ErrorCodes.Success)
                throw new ComputeException((ErrorCodes)errNum, "EnqueueWriteBuffer");
        }
    }

    public unsafe void CopyTo(CommandQueue queue, MemoryObject<T> destination, nint srcOffset, nint dstOffset, uint size)
    {
        ThrowIfDisposed();
        ComputeManager.Cl.EnqueueCopyBuffer(
            ((IPointable<nint>)queue).Pointer,
            Pointer,
            ((IPointable<nint>)destination).Pointer,
            (nuint)(srcOffset * TypeBytes),
            (nuint)(dstOffset * TypeBytes),
            (nuint)(size * TypeBytes),
            0,
            null,
            null
        );
    }

    /// <summary>
    /// Получает свойство объекта памяти OpenCL
    /// </summary>
    /// <typeparam name="T1">Тип свойства</typeparam>
    /// <param name="info">Параметр запрашиваемого свойства</param>
    /// <param name="value">Переменная для хранения значения свойства</param>
    /// <exception cref="ComputeException">Ошибка получения свойства</exception>
    public unsafe void GetProperty<T1>(MemInfo info, out T1 value) where T1 : unmanaged
    {
        ThrowIfDisposed();
        var errNum = ComputeManager.Cl.GetMemObjectInfo(
            Pointer, 
            info, 
            (nuint)sizeof(T1),
            out value, 
            out _
        );
        if (errNum != (int)ErrorCodes.Success)
            throw new ComputeException((ErrorCodes)errNum, "GetMemObjectInfo");
    }

    private void ThrowIfDisposedForPointer()
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(MemoryObject<T>));
    }

    /// <summary>
    /// Освобождает объект памяти OpenCL
    /// </summary>
    public void Dispose()
    {
        if (_disposed) return;

        if (Pointer != IntPtr.Zero)
            ComputeManager.Cl.ReleaseMemObject(Pointer);
        
        Pointer = IntPtr.Zero;
        _disposed = true;
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Деструктор для освобождения объекта памяти
    /// </summary>
    ~MemoryObject() => Dispose();

    nint IPointable<nint>.Pointer
    {
        get
        {
            ThrowIfDisposedForPointer();
            return Pointer;
        }
    }
}