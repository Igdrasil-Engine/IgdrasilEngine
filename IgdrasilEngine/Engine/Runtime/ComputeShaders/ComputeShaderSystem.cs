using Silk.NET.OpenCL;

namespace IgdrasilEngine.Engine.Runtime.ComputeShaders;

public static class ComputeShaderSystem
{
    private static readonly CL Cl;
    private static nint _platform;
    private static nint Platform => _platform;
    
    static ComputeShaderSystem()
    {
        Cl = CL.GetApi();
        Cl.GetPlatformIDs(1, out _platform, out _);
    }

    public static unsafe ComputeContext CreateContext(DeviceType deviceType, CommandQueueProperties properties)
    {
        Cl.GetDeviceIDs(_platform, deviceType, 1, out var device, out _);
        nint[] contextProperties = {
            (nint)ContextProperties.Platform,
            _platform, 
            0
        };
        var context = Cl.CreateContext(contextProperties, 1, new[] { device }, null, null, Array.Empty<int>());
        return new ComputeContext(Cl, device, context, properties);
    }
    
}