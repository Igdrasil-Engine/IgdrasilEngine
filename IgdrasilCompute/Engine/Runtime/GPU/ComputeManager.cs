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
    /// Статический конструктор для инициализации OpenCL API и создания контекста и очереди команд
    /// </summary>
    static ComputeManager()
    {
        Cl = BundledOpenClRuntime.CreateApi();
        
    }
    /// <summary>
    /// Создает контекст OpenCL с указанными типами устройств
    /// </summary>
    /// <param name="preferredType">Предпочитаемый тип устройства</param>
    /// <param name="secondaryType">Вторичный тип устройства</param>
    /// <param name="requireDoublePrecision">Skip devices without double-precision arithmetic.</param>
    internal static unsafe nint CreateContext(DeviceType preferredType = DeviceType.Gpu, DeviceType secondaryType = DeviceType.Cpu,
        bool requireDoublePrecision = false)
    {
        var errNum = Cl.GetPlatformIDs(0, null, out var numPlatforms);
        if (errNum != (int) ErrorCodes.Success || numPlatforms <= 0)
        {
            Console.WriteLine("Failed to find any OpenCL platforms.");
            return IntPtr.Zero;
        }

        var platformIds = new nint[numPlatforms];
        fixed (nint* pPlatforms = platformIds)
        {
            errNum = Cl.GetPlatformIDs(numPlatforms, pPlatforms, out _);
        }

        if (errNum != (int)ErrorCodes.Success)
        {
            Console.WriteLine($"Failed to enumerate OpenCL platforms. Code: {(ErrorCodes)errNum}");
            return IntPtr.Zero;
        }

        if (requireDoublePrecision)
            return CreateDoublePrecisionContext(platformIds, preferredType, secondaryType);

        foreach (var platformId in platformIds)
        {
            nint[] contextProperties = [
                (nint)ContextProperties.Platform,
                platformId,
                0
            ];

            fixed (nint* p = contextProperties)
            {
                var context = Cl.CreateContextFromType(p, preferredType, null, null, out errNum);
                if (errNum == (int)ErrorCodes.Success) return context;
                Console.WriteLine($"Could not create preferred type context on platform {platformId} (code: {(ErrorCodes)errNum}).");
            }
        }

        foreach (var platformId in platformIds)
        {
            nint[] contextProperties = [
                (nint)ContextProperties.Platform,
                platformId,
                0
            ];

            fixed (nint* p = contextProperties)
            {
                var context = Cl.CreateContextFromType(p, secondaryType, null, null, out errNum);
                if (errNum == (int)ErrorCodes.Success) return context;
                Console.WriteLine($"Could not create secondary type context on platform {platformId} (code: {(ErrorCodes)errNum}).");
            }
        }

        Console.WriteLine($"Failed to create an OpenCL preferred or secondary type context on any platform. Last code: {(ErrorCodes)errNum}");
        return IntPtr.Zero;
    }

    private static unsafe nint CreateDoublePrecisionContext(nint[] platforms, DeviceType preferredType, DeviceType secondaryType)
    {
        nint* properties = stackalloc nint[] { (nint)ContextProperties.Platform, 0, 0 };
        foreach (var type in new[] { preferredType, secondaryType }.Distinct())
        foreach (var platform in platforms)
        {
            var error = Cl.GetDeviceIDs(platform, type, 0, null, out var count);
            if (error == (int)ErrorCodes.DeviceNotFound || count == 0) continue;
            if (error != (int)ErrorCodes.Success)
            {
                Console.WriteLine($"Failed to enumerate OpenCL {type} devices: {(ErrorCodes)error}.");
                continue;
            }
            var devices = new nint[count];
            fixed (nint* data = devices) error = Cl.GetDeviceIDs(platform, type, count, data, null);
            if (error != (int)ErrorCodes.Success) continue;
            foreach (var pointer in devices)
            {
                var device = new ComputeDeviceDescriptor(pointer, platform);
                if (!device.SupportsDoublePrecision)
                {
                    Console.WriteLine($"Skipping OpenCL device '{device.Name}': FP64 is required but not supported.");
                    continue;
                }
                properties[1] = platform;
                var selected = pointer;
                var context = Cl.CreateContext(properties, 1, &selected, null, null, out error);
                if (error == (int)ErrorCodes.Success && context != 0) return context;
                if (context != 0) Cl.ReleaseContext(context);
                Console.WriteLine($"Could not create FP64 context for '{device.Name}': {(ErrorCodes)error}.");
            }
        }
        Console.WriteLine("No OpenCL device with FP64 support could create a context. Enable bundled PoCL for a CPU fallback.");
        return IntPtr.Zero;
    }
    
    
    /// <summary>
    /// Создает очередь команд OpenCL для контекста
    /// </summary>
    internal static unsafe nint CreateDevice(ComputeContext context, int index = 0)
    {
        var contextPtr = ((IPointable<nint>)context).Pointer;
        var errNum = Cl.GetContextInfo(contextPtr, ContextInfo.Devices, 0, null, out var deviceBufferSize);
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

        var deviceCount = deviceBufferSize / (nuint)sizeof(nuint);
        if (index >= (int)deviceCount)
        {
            Console.WriteLine($"Invalid device index {index} (there are only {deviceCount} devices available). Defaulting to device 0.");
            index = 0;
        }
        var devices = new nint[deviceCount];
        fixed (void* pValue = devices)
        {
            errNum = Cl.GetContextInfo(contextPtr, ContextInfo.Devices, deviceBufferSize, pValue, null);
        }

        if (errNum == (int)ErrorCodes.Success) return devices[index];
        Console.WriteLine($"Failed to get device IDs. Code: {(ErrorCodes) errNum}");
        return  IntPtr.Zero;
    }
    
    /// <summary>
    /// Создает очередь команд OpenCL для контекста
    /// </summary>
    internal static unsafe nint CreateCommandQueue(ComputeDevice device)
    {
        var contextPtr = ((IPointable<nint>)device.Context).Pointer;
        var devicePtr = ((IPointable<nint>)device).Pointer;
        var commandQueue = Cl.CreateCommandQueue(contextPtr, devicePtr, CommandQueueProperties.None, null);
        if (commandQueue != IntPtr.Zero) return commandQueue;
        Console.WriteLine("Failed to create commandQueue for device 0.");
        return IntPtr.Zero;
    }
}
