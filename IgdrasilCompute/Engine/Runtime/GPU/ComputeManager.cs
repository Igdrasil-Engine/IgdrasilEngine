using Silk.NET.OpenCL;

namespace IgdrasilEngine.Engine.Runtime.GPU;

/// <summary>
/// Менеджер вычислений на GPU с использованием OpenCL
/// </summary>
public static class ComputeManager
{
    /// <summary>
    /// API OpenCL для управления контекстом и командами
    /// </summary>
    internal static readonly CL Cl;
    /// <summary>
    /// Контекст OpenCL для выполнения вычислений
    /// </summary>
    internal static nint Context;
    /// <summary>
    /// Устройство OpenCL для выполнения вычислений
    /// </summary>
    internal static nint Device;
    /// <summary>
    /// Статический конструктор для инициализации OpenCL API и создания контекста и очереди команд
    /// </summary>
    static ComputeManager()
    {
        Cl = CL.GetApi();
        Initialize();
    }

    /// <summary>
    /// Инициализирует контекст и очередь команд OpenCL
    /// </summary>
    /// <param name="preferredType">Предпочитаемый тип устройства</param>
    /// <param name="secondaryType">Вторичный тип устройства</param>
    /// <exception cref="Exception">Ошибка инициализации OpenCL</exception>
    public static void Initialize(DeviceType preferredType = DeviceType.Gpu, DeviceType secondaryType = DeviceType.Cpu)
    {
        if (Context != IntPtr.Zero)
        {
            Cl.ReleaseContext(Context);
            Context = IntPtr.Zero;
        }
        CreateContext(preferredType, secondaryType);
        if (Context == IntPtr.Zero)
            throw new Exception("Failed to create OpenCL context.");
    }
    /// <summary>
    /// Создает контекст OpenCL с указанными типами устройств
    /// </summary>
    /// <param name="preferredType">Предпочитаемый тип устройства</param>
    /// <param name="secondaryType">Вторичный тип устройства</param>
    private static unsafe void CreateContext(DeviceType preferredType = DeviceType.Gpu, DeviceType secondaryType = DeviceType.Cpu)
    {
        var errNum = Cl.GetPlatformIDs(1, out nint firstPlatformId, out uint numPlatforms);
        if (errNum != (int) ErrorCodes.Success || numPlatforms <= 0)
        {
            Console.WriteLine("Failed to find any OpenCL platforms.");
            Context = IntPtr.Zero;
        }

        // Next, create an OpenCL context on the platform.  Attempt to
        // create a GPU-based context, and if that fails, try to create
        // a CPU-based context.
        nint[] contextProperties = [
            (nint)ContextProperties.Platform,
            firstPlatformId,
            0
        ];

        fixed (nint* p = contextProperties)
        {
            var context = Cl.CreateContextFromType(p, preferredType, null, null, out errNum);
            if (errNum != (int) ErrorCodes.Success)
            {
                Console.WriteLine($"Could not create preferred type context(code: {(ErrorCodes) errNum}), trying secondary type...");

                context = Cl.CreateContextFromType(p, secondaryType, null, null, out errNum);

                if (errNum != (int) ErrorCodes.Success)
                {
                    Console.WriteLine($"Failed to create an OpenCL preferred or secondary type context. Code: {(ErrorCodes) errNum}");
                    Context = IntPtr.Zero;
                }

                Context = context;
            }

            Context = context;
        }
    }
    /// <summary>
    /// Создает очередь команд OpenCL для контекста
    /// </summary>
    internal static unsafe nint CreateCommandQueue()
    {
        int errNum = Cl.GetContextInfo(Context, ContextInfo.Devices, 0, null, out nuint deviceBufferSize);
        if (errNum != (int) ErrorCodes.Success)
        {
            Console.WriteLine($"Failed call to clGetContextInfo(...,GL_CONTEXT_DEVICES,...) Code: {(ErrorCodes) errNum}");
            return IntPtr.Zero;
        }

        if (deviceBufferSize <= 0)
        {
            Console.WriteLine("No devices available.");
            return IntPtr.Zero;
        }

        nint[] devices = new nint[deviceBufferSize / (nuint) sizeof(nuint)];
        fixed (void* pValue = devices)
        {
            errNum = Cl.GetContextInfo(Context, ContextInfo.Devices, deviceBufferSize, pValue, null);
        }
        if (errNum != (int) ErrorCodes.Success)
        {
            devices = null;
            Console.WriteLine($"Failed to get device IDs. Code: {(ErrorCodes) errNum}");
            return IntPtr.Zero;
        }

        // In this example, we just choose the first available device.  In a
        // real program, you would likely use all available devices or choose
        // the highest performance device based on OpenCL device queries
        var commandQueue = Cl.CreateCommandQueue(Context, devices[0], CommandQueueProperties.None, null);
        if (commandQueue == IntPtr.Zero)
        {
            Console.WriteLine("Failed to create commandQueue for device 0.");
            return IntPtr.Zero;
        }

        Device = devices[0];
        return commandQueue;
    }
}