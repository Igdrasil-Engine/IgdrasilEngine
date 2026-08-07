using Silk.NET.OpenCL;
using IgdrasilEngine.Engine.Exceptions;

namespace IgdrasilEngine.Engine.Runtime.GPU;

/// <summary>
/// Ядро OpenCL для выполнения вычислений на GPU
/// </summary>
public class Kernel : IDisposable, IPointable<nint>
{
    /// <summary>
    /// Указатель на ядро OpenCL
    /// </summary>
    private nint Pointer { get; set; }
    
    private bool _disposed = false;

    /// <summary>
    /// Инициализирует новый экземпляр ядра OpenCL
    /// </summary>
    /// <param name="program">Программа OpenCL, содержащая ядро</param>
    /// <param name="kernelName">Имя ядра в программе</param>
    /// <exception cref="ComputeException">Ошибка создания ядра</exception>
    internal unsafe Kernel(Program program, string kernelName)
    {
        Pointer = ComputeManager.Cl.CreateKernel(program.Pointer, kernelName, null);
        if (Pointer != IntPtr.Zero) return;
        throw new ComputeException(ErrorCodes.InvalidKernel, $"CreateKernel({kernelName})");
    }
    /// <summary>
    /// Проверяет, был ли объект ядра освобожден
    /// </summary>
    private void ThrowIfDisposed() => 
        ObjectDisposedException.ThrowIf(_disposed, nameof(Kernel));

    /// <summary>
    /// Устанавливает аргумент ядра по индексу
    /// </summary>
    /// <typeparam name="T">Тип аргумента</typeparam>
    /// <param name="index">Индекс аргумента</param>
    /// <param name="argument">Значение аргумента</param>
    /// <exception cref="ComputeException">Ошибка установки аргумента</exception>
    public unsafe void SetArgument<T>(uint index, T argument) where T : unmanaged 
    {
        ThrowIfDisposed();
        var errNum = ComputeManager.Cl.SetKernelArg(Pointer, index, (nuint)sizeof(T), in argument);
        if (errNum != (int)ErrorCodes.Success)
            throw new ComputeException((ErrorCodes)errNum, $"SetKernelArg({index})");
    }
    
    /// <summary>
    /// Устанавливает массив в качестве аргумента ядра по индексу
    /// </summary>
    /// <typeparam name="T">Тип элементов массива</typeparam>
    /// <param name="index">Индекс аргумента</param>
    /// <param name="argument">Массив значений аргумента</param>
    /// <exception cref="ComputeException">Ошибка установки аргумента</exception>
    public unsafe void SetArgument<T>(uint index, T[] argument) where T : unmanaged
    {
        ThrowIfDisposed();
        fixed (T* ptr = argument)
        {
            var errNum = ComputeManager.Cl.SetKernelArg(Pointer, index, 
                (nuint)(sizeof(T) * argument.Length), ptr);
            if (errNum != (int)ErrorCodes.Success)
                throw new ComputeException((ErrorCodes)errNum, $"SetKernelArg({index})");
        }
    }
    
    /// <summary>
    /// Устанавливает указатель IPointable в качестве аргумента ядра по индексу
    /// </summary>
    /// <param name="index">Индекс аргумента</param>
    /// <param name="objects">Объект, реализующий IPointable</param>
    /// <exception cref="ComputeException">Ошибка установки аргумента</exception>
    public unsafe void SetArgument(uint index, IPointable<nint> objects)
    {
        ThrowIfDisposed();
        var pinter = objects.Pointer;
        var errNum = ComputeManager.Cl.SetKernelArg(Pointer, index, (nuint)sizeof(nint), ref pinter);
        if (errNum != (int)ErrorCodes.Success)
            throw new ComputeException((ErrorCodes)errNum, $"SetKernelArg({index})");
    }

    /// <summary>
    /// Устанавливает несколько аргументов по порядку
    /// </summary>
    /// <param name="args">Аргументы (скаляры, массивы или IPointable)</param>
    /// <exception cref="ComputeException">Ошибка установки аргумента</exception>
    public void SetArgs(params object?[] args)
    {
        ThrowIfDisposed();
        for (uint i = 0; i < args.Length; i++)
        {
            var arg = args[i];
            switch (arg)
            {
                case null:
                    continue;
                case IPointable<nint> pointable:
                    SetArgument(i, pointable);
                    break;
                case Array array:
                    SetArrayArg(i, array);
                    break;
                default:
                    SetScalarArg(i, arg);
                    break;
            }
        }
    }

    /// <summary>
    /// Подключает стандартные debug-аргументы библиотеки к ядру, если они включены на очереди.
    /// </summary>
    /// <param name="queue">Очередь, на которой включен kernel debug</param>
    /// <param name="firstArgumentIndex">Индекс первого debug-аргумента в сигнатуре ядра</param>
    /// <exception cref="InvalidOperationException">Kernel debug не включен для указанной очереди</exception>
    public void SetDebugArguments(CommandQueue queue, uint firstArgumentIndex)
    {
        ThrowIfDisposed();
        var debugSession = queue.KernelDebugSession ??
                           throw new InvalidOperationException("Kernel debug is not enabled for this command queue.");
        
        SetArgument(firstArgumentIndex, 1);
        SetArgument(firstArgumentIndex + 1, debugSession.CountBuffer);
        SetArgument(firstArgumentIndex + 2, debugSession.MessageBuffer);
    }

    private unsafe void SetArrayArg(uint index, Array array)
    {
        var elementType = array.GetType().GetElementType();
        if (elementType == null || !elementType.IsValueType)
            throw new ComputeException(ErrorCodes.InvalidValue, $"SetKernelArg({index}): not a value-type array");

        var handle = System.Runtime.InteropServices.GCHandle.Alloc(array, System.Runtime.InteropServices.GCHandleType.Pinned);
        try
        {
            var ptr = handle.AddrOfPinnedObject();
            var size = (nuint)(System.Runtime.InteropServices.Marshal.SizeOf(elementType) * array.Length);
            var errNum = ComputeManager.Cl.SetKernelArg(Pointer, index, size, (void*)ptr);
            if (errNum != (int)ErrorCodes.Success)
                throw new ComputeException((ErrorCodes)errNum, $"SetKernelArg({index})");
        }
        finally
        {
            handle.Free();
        }
    }

    private unsafe void SetScalarArg(uint index, object arg)
    {
        var type = arg.GetType();
        if (!type.IsValueType)
            throw new ComputeException(ErrorCodes.InvalidValue, $"SetKernelArg({index}): must be value-type");

        var handle = System.Runtime.InteropServices.GCHandle.Alloc(arg, System.Runtime.InteropServices.GCHandleType.Pinned);
        try
        {
            var ptr = handle.AddrOfPinnedObject();
            var size = (nuint)System.Runtime.InteropServices.Marshal.SizeOf(type);
            var errNum = ComputeManager.Cl.SetKernelArg(Pointer, index, size, (void*)ptr);
            if (errNum != (int)ErrorCodes.Success)
                throw new ComputeException((ErrorCodes)errNum, $"SetKernelArg({index})");
        }
        finally
        {
            handle.Free();
        }
    }
    
    /// <summary>
    /// Запускает ядро для 1D сетки работы
    /// </summary>
    /// <param name="queue">Очередь команд</param>
    /// <param name="globalSize">Общее количество work-items</param>
    /// <param name="localSize">Размер work-group (опционально, по умолчанию 64)</param>
    /// <exception cref="ComputeException">Ошибка запуска ядра</exception>
    public void Run1D(CommandQueue queue, nuint globalSize, nuint localSize = 64)
    {
        ThrowIfDisposed();
        Run(queue, [globalSize], [localSize]);
    }

    /// <summary>
    /// Запускает ядро для 2D сетки работы
    /// </summary>
    /// <param name="queue">Очередь команд</param>
    /// <param name="globalWidth">Ширина глобальной сетки</param>
    /// <param name="globalHeight">Высота глобальной сетки</param>
    /// <param name="localWidth">Ширина work-group (опционально)</param>
    /// <param name="localHeight">Высота work-group (опционально)</param>
    /// <exception cref="ComputeException">Ошибка запуска ядра</exception>
    public void Run2D(CommandQueue queue, nuint globalWidth, nuint globalHeight, nuint localWidth = 16, nuint localHeight = 16)
    {
        ThrowIfDisposed();
        Run(queue, [globalWidth, globalHeight], [localWidth, localHeight]);
    }

    /// <summary>
    /// Запускает ядро для 3D сетки работы
    /// </summary>
    /// <param name="queue">Очередь команд</param>
    /// <param name="globalWidth">Ширина глобальной сетки</param>
    /// <param name="globalHeight">Высота глобальной сетки</param>
    /// <param name="globalDepth">Глубина глобальной сетки</param>
    /// <param name="localWidth">Ширина work-group (опционально)</param>
    /// <param name="localHeight">Высота work-group (опционально)</param>
    /// <param name="localDepth">Глубина work-group (опционально)</param>
    /// <exception cref="ComputeException">Ошибка запуска ядра</exception>
    public void Run3D(CommandQueue queue, nuint globalWidth, nuint globalHeight, nuint globalDepth, 
                      nuint localWidth = 8, nuint localHeight = 8, nuint localDepth = 1)
    {
        ThrowIfDisposed();
        Run(queue, [globalWidth, globalHeight, globalDepth], [localWidth, localHeight, localDepth]);
    }

    /// <summary>
    /// Запускает ядро с указанными глобальными и локальными размерами
    /// </summary>
    /// <param name="queue">Очередь команд</param>
    /// <param name="globalSize">Глобальные размеры</param>
    /// <param name="localSize">Локальные размеры</param>
    /// <exception cref="ComputeException">Ошибка запуска ядра</exception>
    public unsafe void Run(CommandQueue queue, nuint[] globalSize, nuint[] localSize)
    {
        ThrowIfDisposed();
        if (localSize.Length != globalSize.Length) 
            throw new ComputeException(ErrorCodes.InvalidWorkGroupSize, "Run", "Local size and global size have different dimensions!");
        var errNum = ComputeManager.Cl.EnqueueNdrangeKernel(
            ((IPointable<nint>)queue).Pointer, 
            Pointer, 
            (uint) localSize.Length, 
            (nuint*) null, 
            globalSize, 
            localSize, 
            0, 
            (nint*) null, 
            (nint*) null
        );
        if (errNum != (int)ErrorCodes.Success)
            throw new ComputeException((ErrorCodes)errNum, "EnqueueNdrangeKernel");
    }

    /// <summary>
    /// Освобождает ресурсы ядра OpenCL
    /// </summary>
    public void Dispose()
    {
        if (_disposed) return;
        
        if (Pointer != IntPtr.Zero)
            ComputeManager.Cl.ReleaseKernel(Pointer);
        
        Pointer = IntPtr.Zero;
        _disposed = true;
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Деструктор для освобождения ресурсов ядра OpenCL
    /// </summary>
    ~Kernel() => Dispose();
    
    /// <summary>
    /// Указатель на ядро OpenCL
    /// </summary>
    IntPtr IPointable<IntPtr>.Pointer
    {
        get
        {
            ThrowIfDisposed();
            return Pointer;
        }
    }
}
