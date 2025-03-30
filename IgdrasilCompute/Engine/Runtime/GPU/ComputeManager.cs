using Silk.NET.OpenCL;

namespace IgdrasilEngine.Engine.Runtime.GPU;

internal static class ComputeManager
{
    internal static readonly CL Cl;
    internal static nint Context;
    internal static nint CommandQueue;
    internal static nint Device;
    static ComputeManager()
    {
        Cl = CL.GetApi();
        CreateContext();
        if (Context == IntPtr.Zero)
            throw new Exception("Failed to create OpenCL context.");
        
        CreateCommandQueue();
        if (CommandQueue == IntPtr.Zero)
            throw new Exception("Failed to create OpenCL command queue.");
    }

    private static unsafe void CreateContext()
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
            var context = Cl.CreateContextFromType(p, DeviceType.Gpu, null, null, out errNum);
            if (errNum != (int) ErrorCodes.Success)
            {
                Console.WriteLine("Could not create GPU context, trying CPU...");

                context = Cl.CreateContextFromType(p, DeviceType.Cpu, null, null, out errNum);

                if (errNum != (int) ErrorCodes.Success)
                {
                    Console.WriteLine("Failed to create an OpenCL GPU or CPU context.");
                    Context = IntPtr.Zero;
                }

                Context = context;
            }

            Context = context;
        }
    }

    private static unsafe void CreateCommandQueue()
    {
        int errNum = Cl.GetContextInfo(Context, ContextInfo.Devices, 0, null, out nuint deviceBufferSize);
        if (errNum != (int) ErrorCodes.Success)
        {
            Console.WriteLine("Failed call to clGetContextInfo(...,GL_CONTEXT_DEVICES,...)");
            CommandQueue = IntPtr.Zero;
        }

        if (deviceBufferSize <= 0)
        {
            Console.WriteLine("No devices available.");
            CommandQueue = IntPtr.Zero;
        }

        nint[] devices = new nint[deviceBufferSize / (nuint) sizeof(nuint)];
        fixed (void* pValue = devices)
        {
            int er = Cl.GetContextInfo(Context, ContextInfo.Devices, deviceBufferSize, pValue, null);

        }
        if (errNum != (int) ErrorCodes.Success)
        {
            devices = null;
            Console.WriteLine("Failed to get device IDs");
            CommandQueue =  IntPtr.Zero;
        }

        // In this example, we just choose the first available device.  In a
        // real program, you would likely use all available devices or choose
        // the highest performance device based on OpenCL device queries
        var commandQueue = Cl.CreateCommandQueue(Context, devices[0], CommandQueueProperties.None, null);
        if (commandQueue == IntPtr.Zero)
        {
            Console.WriteLine("Failed to create commandQueue for device 0");
            CommandQueue =  IntPtr.Zero;
        }

        Device = devices[0];
        CommandQueue =  commandQueue;
    }
}