using IgdrasilEngine.Engine.Exceptions;
using Silk.NET.OpenCL;
namespace IgdrasilEngine.Engine.Runtime.GPU;

internal unsafe sealed class ExternalObjectFunctions
{
    internal readonly delegate* unmanaged[Stdcall]<nint, uint, nint*, uint, nint*, nint*, int> AcquireMemory;
    internal readonly delegate* unmanaged[Stdcall]<nint, uint, nint*, uint, nint*, nint*, int> ReleaseMemory;
    internal readonly delegate* unmanaged[Stdcall]<nint, nint*, int*, nint> CreateSemaphore;
    internal readonly delegate* unmanaged[Stdcall]<nint, uint, nint*, ulong*, uint, nint*, nint*, int> WaitSemaphore;
    internal readonly delegate* unmanaged[Stdcall]<nint, uint, nint*, ulong*, uint, nint*, nint*, int> SignalSemaphore;
    internal readonly delegate* unmanaged[Stdcall]<nint, int> ReleaseSemaphore;

    internal ExternalObjectFunctions(ComputeDeviceDescriptor device)
    {
        if (!device.AdvertisesWin32Interop) throw new PlatformNotSupportedException("OpenCL Win32 external image/semaphore extensions are unavailable.");
        RequireHandle(device.Device, 0x204F, 0x2061); // memory import / opaque Win32
        RequireHandle(device.Device, 0x204D, 0x2056); // semaphore import / opaque Win32
        nint Address(string name)
        {
            var value = (nint)ComputeManager.Cl.GetExtensionFunctionAddressForPlatform(device.Platform, name);
            return value != 0 ? value : throw new PlatformNotSupportedException($"Missing OpenCL extension function '{name}'.");
        }
        AcquireMemory = (delegate* unmanaged[Stdcall]<nint, uint, nint*, uint, nint*, nint*, int>)Address("clEnqueueAcquireExternalMemObjectsKHR");
        ReleaseMemory = (delegate* unmanaged[Stdcall]<nint, uint, nint*, uint, nint*, nint*, int>)Address("clEnqueueReleaseExternalMemObjectsKHR");
        CreateSemaphore = (delegate* unmanaged[Stdcall]<nint, nint*, int*, nint>)Address("clCreateSemaphoreWithPropertiesKHR");
        WaitSemaphore = (delegate* unmanaged[Stdcall]<nint, uint, nint*, ulong*, uint, nint*, nint*, int>)Address("clEnqueueWaitSemaphoresKHR");
        SignalSemaphore = (delegate* unmanaged[Stdcall]<nint, uint, nint*, ulong*, uint, nint*, nint*, int>)Address("clEnqueueSignalSemaphoresKHR");
        ReleaseSemaphore = (delegate* unmanaged[Stdcall]<nint, int>)Address("clReleaseSemaphoreKHR");
    }

    private static void RequireHandle(nint device, uint property, uint expected)
    {
        Check(ComputeManager.Cl.GetDeviceInfo(device, (DeviceInfo)property, 0, null, out var size), "QueryExternalHandleTypes");
        if (size % sizeof(uint) != 0) throw new InvalidOperationException("Invalid OpenCL external handle list.");
        var types = new uint[checked((int)(size / sizeof(uint)))];
        fixed (uint* data = types)
            Check(ComputeManager.Cl.GetDeviceInfo(device, (DeviceInfo)property, size, data, null), "QueryExternalHandleTypes");
        if (!types.Contains(expected)) throw new PlatformNotSupportedException($"OpenCL cannot import opaque Win32 handles for property 0x{property:X}.");
    }

    internal static void Check(int error, string operation)
    {
        if (error != 0) throw new ComputeException((ErrorCodes)error, operation);
    }
}
