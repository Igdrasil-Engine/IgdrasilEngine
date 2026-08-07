using System.Text;
using IgdrasilEngine.Engine.Exceptions;
using Silk.NET.OpenCL;

namespace IgdrasilEngine.Engine.Runtime.GPU;

/// <summary>
/// OpenCL программа для выполнения на GPU
/// </summary>
public class Program : IDisposable, IPointable<nint>
{
    /// <summary>
    /// Указатель на OpenCL программу
    /// </summary>
    internal nint Pointer { get; private set; }
    
    private bool _disposed = false;

    /// <summary>
    /// Создает OpenCL программу из исходного кода
    /// </summary>
    /// <param name="device">Устройство OpenCL, на котором будет выполняться программа</param>
    /// <param name="code">Исходный код программы</param>
    /// <param name="buildOptions">Параметры сборки (опционально)</param>
    /// <exception cref="ComputeException">Ошибка создания или сборки программы OpenCL</exception>
    public Program(ComputeDevice device, string code, ProgramBuildOptions? buildOptions = null) : this(device, [code], buildOptions) { }
    
    /// <summary>
    /// Создает OpenCL программу из массива строк исходного кода
    /// </summary>
    /// <param name="device">Устройство OpenCL, на котором будет выполняться программа</param>
    /// <param name="code">Массив строк исходного кода программы</param>
    /// <param name="buildOptions">Параметры сборки (опционально)</param>
    /// <exception cref="ComputeException">Ошибка создания или сборки программы OpenCL</exception>
    public Program(ComputeDevice device, string[] code, ProgramBuildOptions? buildOptions = null)
    {
        buildOptions ??= ProgramBuildOptions.Default;
        BuildProgram(device, code, buildOptions);
    }

    /// <summary>
    /// Создает OpenCL программу из файла
    /// </summary>
    /// <param name="device">Устройство OpenCL, на котором будет выполняться программа</param>
    /// <param name="filePath">Путь к файлу с исходным кодом</param>
    /// <param name="buildOptions">Параметры сборки (опционально)</param>
    /// <exception cref="ComputeException">Ошибка чтения файла или сборки программы</exception>
    public static Program FromFile(ComputeDevice device, string filePath, ProgramBuildOptions? buildOptions = null)
    {
        try
        {
            var code = File.ReadAllText(filePath);
            return new Program(device, code, buildOptions);
        }
        catch (Exception ex) when (!(ex is ComputeException))
        {
            throw new ComputeException(ErrorCodes.BuildProgramFailure, $"LoadProgram({filePath})", ex);
        }
    }

    /// <summary>
    /// Создает OpenCL программу из нескольких файлов
    /// </summary>
    /// <param name="device">Устройство OpenCL, на котором будет выполняться программа</param>
    /// <param name="filePaths">Пути к файлам с исходным кодом</param>
    /// <param name="buildOptions">Параметры сборки (опционально)</param>
    /// <exception cref="ComputeException">Ошибка чтения файлов или сборки программы</exception>
    public static Program FromFiles(ComputeDevice device, string[] filePaths, ProgramBuildOptions? buildOptions = null)
    {
        try
        {
            var codes = filePaths.Select(File.ReadAllText).ToArray();
            return new Program(device, codes, buildOptions);
        }
        catch (Exception ex) when (!(ex is ComputeException))
        {
            throw new ComputeException(ErrorCodes.BuildProgramFailure, $"LoadProgram({string.Join(", ", filePaths)})", ex);
        }
    }

    private unsafe void BuildProgram(ComputeDevice device, string[] code, ProgramBuildOptions buildOptions)
    {
        var contextPtr = ((IPointable<nint>)device.Context).Pointer;
        var devicePtr = ((IPointable<nint>)device).Pointer;
        Pointer = ComputeManager.Cl.CreateProgramWithSource(contextPtr, (uint)code.Length, code, null, null);
        if (Pointer == IntPtr.Zero)
            throw new ComputeException(ErrorCodes.InvalidValue, "CreateProgramWithSource");

        var optionsStr = buildOptions.ToString();
        var optionsBytes = Encoding.UTF8.GetBytes(optionsStr);
        
        int errNum;
        if (string.IsNullOrEmpty(optionsStr))
        {
            errNum = ComputeManager.Cl.BuildProgram(Pointer, 1,[devicePtr], (byte*)null, null, null);
        }
        else
        {
            fixed (byte* pOptions = optionsBytes)
            {
                errNum = ComputeManager.Cl.BuildProgram(Pointer, 1, [devicePtr], pOptions, null, null);
            }
        }

        if (errNum == (int)ErrorCodes.Success) return;

        var buildLog = GetBuildLog(devicePtr);
        Dispose();
        throw new ComputeException((ErrorCodes)errNum, "BuildProgram", buildLog);
    }

    private unsafe string GetBuildLog(nint device)
    {
        _ = ComputeManager.Cl.GetProgramBuildInfo(Pointer, device, ProgramBuildInfo.BuildLog, 0, null, out var buildLogSize);
        if (buildLogSize <= 0) return "(empty build log)";
        
        var log = new byte[buildLogSize];
        fixed (void* pValue = log)
            ComputeManager.Cl.GetProgramBuildInfo(Pointer, device, ProgramBuildInfo.BuildLog, buildLogSize, pValue, null);
        
        return Encoding.UTF8.GetString(log).TrimEnd('\0');
    }
    /// <summary>
    /// Создает ядро OpenCL из программы по имени ядра
    /// </summary>
    /// <param name="kernelName">Имя ядра OpenCL</param>
    /// <returns>Созданное ядро OpenCL</returns>
    /// <exception cref="ObjectDisposedException">Программа уже освобождена</exception>
    public Kernel CreateKernel(string kernelName)
    {
        ThrowIfDisposed();
        return new(this, kernelName);
    }

    /// <summary>
    /// Получает скомпилированный двоичный файл программы
    /// </summary>
    /// <returns>Массив байтов скомпилированной программы</returns>
    /// <exception cref="ObjectDisposedException">Программа уже освобождена</exception>
    public unsafe byte[] GetBinary()
    {
        ThrowIfDisposed();
        
        var errNum = ComputeManager.Cl.GetProgramInfo(Pointer, ProgramInfo.BinarySizes, (nuint)sizeof(nuint), out nuint binarySize, out _);
        if (errNum != (int)ErrorCodes.Success)
            throw new ComputeException((ErrorCodes)errNum, "GetProgramBinary");

        var binary = new byte[binarySize];
        fixed (byte* pBinary = binary)
        {
            errNum = ComputeManager.Cl.GetProgramInfo(Pointer, ProgramInfo.Binaries, binarySize, pBinary, out _);
        }

        if (errNum != (int)ErrorCodes.Success)
            throw new ComputeException((ErrorCodes)errNum, "GetProgramBinary");

        return binary;
    }
    /// <summary>
    /// Проверяет, была ли программа освобождена
    /// </summary>
    private void ThrowIfDisposed() => ObjectDisposedException.ThrowIf(_disposed, nameof(Program));

    /// <summary>
    /// Освобождает ресурсы OpenCL программы
    /// </summary>
    public void Dispose()
    {
        if (_disposed) return;
        
        if (Pointer != IntPtr.Zero)
            ComputeManager.Cl.ReleaseProgram(Pointer);
        
        Pointer = IntPtr.Zero;
        _disposed = true;
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Деструктор для освобождения ресурсов OpenCL программы
    /// </summary>
    ~Program() => Dispose();

    IntPtr IPointable<IntPtr>.Pointer
    {
        get
        {
            ThrowIfDisposed();
            return Pointer;
        }
    }
}