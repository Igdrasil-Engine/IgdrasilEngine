using Silk.NET.OpenCL;
using IgdrasilEngine.Engine.Exceptions;

namespace IgdrasilEngine.Engine.Runtime.GPU;

/// <summary>
/// Класс для работы с изображениями в OpenCL
/// </summary>
/// <typeparam name="T">Тип элементов изображения</typeparam>
public class ComputeImage<T> : IDisposable, IPointable<nint> where T : unmanaged
{
    /// <summary>
    /// Указатель на объект изображения в OpenCL
    /// </summary>
    private nint Pointer { get; set; }
    
    private bool _disposed = false;

    /// <summary>
    /// Инициализирует изображение в OpenCL
    /// </summary>
    /// <param name="context">Контекст OpenCL для выполнения вычислений</param>
    /// <param name="flags">Флаги памяти для изображения</param>
    /// <param name="format">Формат изображения</param>
    /// <param name="description">Описание изображения</param>
    /// <exception cref="ComputeException">Ошибка создания изображения</exception>
    public unsafe ComputeImage(ComputeContext context, MemFlags flags, in ImageFormat format, in ImageDesc description)
    {
        Pointer = ComputeManager.Cl.CreateImage(
            ((IPointable<nint>)context).Pointer, 
            flags, 
            in format, 
            in description, 
            null,
            null);
        if (Pointer == IntPtr.Zero)
            throw new ComputeException(ErrorCodes.InvalidImageFormatDescriptor, "CreateImage");
    }

    /// <summary>
    /// Инициализирует изображение в OpenCL с данными из массива
    /// </summary>
    /// <param name="context">Контекст OpenCL для выполнения вычислений</param>
    /// <param name="data">Массив данных для инициализации изображения</param>
    /// <param name="flags">Флаги памяти для изображения</param>
    /// <param name="format">Формат изображения</param>
    /// <param name="description">Описание изображения</param>
    /// <exception cref="ComputeException">Ошибка создания изображения</exception>
    public unsafe ComputeImage(ComputeContext context, T[] data, MemFlags flags,  in ImageFormat format, in ImageDesc description)
    {
        fixed (T* ptr = data)
        {
            Pointer = ComputeManager.Cl.CreateImage(
                ((IPointable<nint>)context).Pointer,
                flags | MemFlags.CopyHostPtr,
                in format,
                in description,
                ptr,
                null);
        }
        if (Pointer == IntPtr.Zero)
            throw new ComputeException(ErrorCodes.InvalidImageFormatDescriptor, "CreateImage");
    }
    /// <summary>
    /// Проверяет, был ли объект изображения освобожден
    /// </summary>
    private void ThrowIfDisposed() => 
        ObjectDisposedException.ThrowIf(_disposed, nameof(ComputeImage<T>));

    /// <summary>
    /// Читает данные из изображения в массив
    /// </summary>
    /// <param name="queue">Очередь команд для выполнения операции чтения</param>
    /// <param name="buffer">Массив для чтения данных</param>
    /// <param name="origin">Начальная точка чтения</param>
    /// <param name="region">Размер области для чтения</param>
    /// <param name="rowSize">Размер строки в байтах</param>
    /// <param name="sliceSize">Размер среза в байтах</param>
    /// <exception cref="ComputeException">Ошибка чтения изображения</exception>
    public unsafe void Read(CommandQueue queue, T[] buffer, nuint[] origin, nuint[] region, nuint rowSize, nuint sliceSize)
    {
        ThrowIfDisposed();
        fixed (void* ptr = buffer)
        {
            var errNum = ComputeManager.Cl.EnqueueReadImage(
                ((IPointable<nint>)queue).Pointer, 
                Pointer, 
                true, 
                origin, 
                region, 
                rowSize,
                sliceSize,
                ptr, 
                0, 
                (ReadOnlySpan<IntPtr>)null, 
                (Span<IntPtr>)null
            );
            if (errNum != (int)ErrorCodes.Success)
                throw new ComputeException((ErrorCodes)errNum, "EnqueueReadImage");
        }
    }

    /// <summary>
    /// Читает данные из 2D изображения с удобными параметрами
    /// </summary>
    /// <param name="queue">Очередь команд</param>
    /// <param name="buffer">Буфер для чтения</param>
    /// <param name="origin">Начало области (опционально)</param>
    /// <param name="region">Размер области (опционально)</param>
    /// <exception cref="ComputeException">Ошибка чтения изображения</exception>
    public void Read2D(CommandQueue queue, T[] buffer, ImageOrigin? origin = null, ImageRegion? region = null)
    {
        ThrowIfDisposed();
        var o = origin ?? ImageOrigin.Zero;
        var r = region ?? new ImageRegion((nuint)buffer.Length, 1);
        Read(queue, buffer, o.ToArray(), r.ToArray(), 0, 0);
    }

    /// <summary>
    /// Записывает данные из массива в изображение
    /// </summary>
    /// <param name="queue">Очередь команд для выполнения операции записи</param>
    /// <param name="buffer">Массив данных для записи</param>
    /// <param name="origin">Начальная точка записи</param>
    /// <param name="region">Размер области для записи</param>
    /// <param name="rowSize">Размер строки в байтах</param>
    /// <param name="sliceSize">Размер среза в байтах</param>
    /// <exception cref="ComputeException">Ошибка записи изображения</exception>
    public unsafe void Write(CommandQueue queue, T[] buffer, nuint[] origin, nuint[] region, nuint rowSize, nuint sliceSize)
    {
        ThrowIfDisposed();
        fixed (void* ptr = buffer)
        {
            var errNum = ComputeManager.Cl.EnqueueWriteImage(
                ((IPointable<nint>)queue).Pointer, 
                Pointer, 
                true, 
                origin,
                region,
                rowSize,
                sliceSize,
                ptr,
                0,
                (ReadOnlySpan<IntPtr>)null, 
                (Span<IntPtr>)null
            );
            if (errNum != (int)ErrorCodes.Success)
                throw new ComputeException((ErrorCodes)errNum, "EnqueueWriteImage");
        }
    }

    /// <summary>
    /// Записывает данные в 2D изображение с удобными параметрами
    /// </summary>
    /// <param name="queue">Очередь команд</param>
    /// <param name="buffer">Буфер для записи</param>
    /// <param name="origin">Начало области (опционально)</param>
    /// <param name="region">Размер области (опционально)</param>
    /// <exception cref="ComputeException">Ошибка записи изображения</exception>
    public void Write2D(CommandQueue queue, T[] buffer, ImageOrigin? origin = null, ImageRegion? region = null)
    {
        ThrowIfDisposed();
        var o = origin ?? ImageOrigin.Zero;
        var r = region ?? new ImageRegion((nuint)buffer.Length, 1);
        Write(queue, buffer, o.ToArray(), r.ToArray(), 0, 0);
    }

    /// <summary>
    /// Копирует данные из одного изображения в другое
    /// </summary>
    /// <param name="queue">Очередь команд для выполнения операции копирования</param>
    /// <param name="dst">Целевое изображение</param>
    /// <param name="srcOrigin">Начальная точка копирования в исходном изображении</param>
    /// <param name="dstOrigin">Начальная точка копирования в целевом изображении</param>
    /// <param name="region">Размер области для копирования</param>
    /// <exception cref="ComputeException">Ошибка копирования изображения</exception>
    public void CopyTo(CommandQueue queue, ComputeImage<T> dst, nuint[] srcOrigin, nuint[] dstOrigin, nuint[] region)
    {
        ThrowIfDisposed();
        var errNum = ComputeManager.Cl.EnqueueCopyImage(
            ((IPointable<nint>)queue).Pointer, 
            Pointer, 
            dst.Pointer, 
            srcOrigin,
            dstOrigin,
            region,
            0,
            (ReadOnlySpan<IntPtr>)null, 
            (Span<IntPtr>)null
        );
        if (errNum != (int)ErrorCodes.Success)
            throw new ComputeException((ErrorCodes)errNum, "EnqueueCopyImage");
    }

    /// <summary>
    /// Копирует 2D изображение с удобными параметрами
    /// </summary>
    /// <param name="queue">Очередь команд</param>
    /// <param name="dst">Целевое изображение</param>
    /// <param name="srcOrigin">Начало в источнике (опционально)</param>
    /// <param name="dstOrigin">Начало в целевом (опционально)</param>
    /// <param name="region">Размер области (опционально)</param>
    /// <exception cref="ComputeException">Ошибка копирования</exception>
    public void CopyTo2D(CommandQueue queue, ComputeImage<T> dst, ImageOrigin? srcOrigin = null, 
                         ImageOrigin? dstOrigin = null, ImageRegion? region = null)
    {
        ThrowIfDisposed();
        var src = srcOrigin ?? ImageOrigin.Zero;
        var dest = dstOrigin ?? ImageOrigin.Zero;
        var r = region ?? new ImageRegion(1, 1);
        CopyTo(queue, dst, src.ToArray(), dest.ToArray(), r.ToArray());
    }

    /// <summary>
    /// Получает свойство изображения
    /// </summary>
    /// <typeparam name="T1">Тип свойства</typeparam>
    /// <param name="info">Параметр запрашиваемого свойства</param>
    /// <param name="value">Переменная для хранения значения свойства</param>
    /// <exception cref="ComputeException">Ошибка получения свойства</exception>
    public unsafe void GetProperty<T1>(ImageInfo info, out T1 value) where T1 : unmanaged
    {
        ThrowIfDisposed();
        var errNum = ComputeManager.Cl.GetImageInfo(
            Pointer, 
            info, 
            (nuint)sizeof(T1),
            out value, 
            out _
        );
        if (errNum != (int)ErrorCodes.Success)
            throw new ComputeException((ErrorCodes)errNum, "GetImageInfo");
    }

    /// <summary>
    /// Освобождает ресурсы изображения в OpenCL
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
    /// Деструктор для освобождения ресурсов изображения
    /// </summary>
    ~ComputeImage() => Dispose();

    nint IPointable<nint>.Pointer
    {
        get
        {
            ThrowIfDisposed();
            return Pointer;
        }
    }
}