using IgdrasilEngine.Engine.Mathematics.Matrices;
using IgdrasilEngine.Engine.Mathematics.Vectors;
using System.Runtime.InteropServices;

namespace IgdrasilEngine.Engine.Bifrost.Forge.Interop;

internal static unsafe class ForgeNative
{
    private const string Library = "Bifrost";
    private const CallingConvention Convention = CallingConvention.Cdecl;
    [DllImport(Library, EntryPoint = "bfForgeCreateInstanceBufferWithIds", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int CreateInstanceBufferWithIds(ForgeSafeHandle context, ForgeNativeInstance* instances, uint* ids, ulong count, out ulong result);
    [DllImport(Library, EntryPoint = "bfForgeSetIdTexture", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int SetIdTexture(ForgeSafeHandle material, ForgeSafeHandle texture);
    [DllImport(Library, EntryPoint = "bfForgeDispatchWithIds", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int DispatchWithIds(ForgeSafeHandle frame, ForgeSafeHandle program, ForgeSafeHandle target, uint x, uint y, uint z, uint colorIndex, ulong color, ulong depth, ulong ids);
    [DllImport(Library, EntryPoint = "bfForgeSetDrawIdentity", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int SetDrawIdentity(ForgeSafeHandle frame, uint objectId, uint materialId);
    [DllImport(Library, EntryPoint = "bfForgeTextureColorFormat", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int TextureColorFormat(ForgeSafeHandle texture, out uint format);
    [DllImport(Library, EntryPoint = "bfForgeReadRenderTargetColorUint32", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int ReadRenderTargetColorUint32(ForgeSafeHandle target, uint index, byte* destination, ulong length);
    [DllImport(Library, EntryPoint = "bfForgeCreateStorageTarget", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int CreateStorageTarget(ForgeSafeHandle context, uint width, uint height, uint* colors, uint colorCount, uint depthFormat, uint samples, out ulong result);
    [DllImport(Library, EntryPoint = "bfForgeCreateComputeProgram", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int CreateComputeProgram(ForgeSafeHandle context, [MarshalAs(UnmanagedType.LPUTF8Str)] string format, byte* code, ulong length, uint outputFormat, out ulong result);
    [DllImport(Library, EntryPoint = "bfForgeDispatch", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int Dispatch(ForgeSafeHandle frame, ForgeSafeHandle program, ForgeSafeHandle target, uint x, uint y, uint z, uint colorIndex, ulong inputColor, ulong inputDepth);

    [DllImport(Library, EntryPoint = "bfForgeCreateRenderTargetMulti", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int CreateRenderTargetMulti(ForgeSafeHandle context, uint width, uint height, uint* colors, uint colorCount, uint depthFormat, uint samples, out ulong result);
    [DllImport(Library, EntryPoint = "bfForgeRenderTargetColorTexture", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int RenderTargetColorTexture(ForgeSafeHandle target, uint index, out ulong result);
    [DllImport(Library, EntryPoint = "bfForgeReadRenderTargetColorRgba8", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int ReadRenderTargetColorRgba8(ForgeSafeHandle target, uint index, byte* destination, ulong length);
    [DllImport(Library, EntryPoint = "bfForgeCreateMaterialForTargets", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int CreateMaterialForTargets(ForgeSafeHandle context, [MarshalAs(UnmanagedType.LPUTF8Str)] string vertexFormat, byte* vertex, ulong vertexLength,
        [MarshalAs(UnmanagedType.LPUTF8Str)] string fragmentFormat, byte* fragment, ulong fragmentLength, in ForgeNativeDepthStencil state, int blend, int instanced, uint colorCount, uint samples, out ulong result);

    [DllImport(Library, EntryPoint = "bfForgeCreateRenderTarget", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int CreateRenderTarget(ForgeSafeHandle context, uint width, uint height, uint colorFormat, uint depthFormat, out ulong result);
    [DllImport(Library, EntryPoint = "bfForgeRenderTargetTexture", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int RenderTargetTexture(ForgeSafeHandle target, uint depth, out ulong result);
    [DllImport(Library, EntryPoint = "bfForgeReadRenderTargetRgba8", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int ReadRenderTargetRgba8(ForgeSafeHandle target, byte* destination, ulong length);
    [DllImport(Library, EntryPoint = "bfForgeBeginPass", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int BeginPass(ForgeSafeHandle frame, ulong target, in ForgeNativePassOptions options);
    [DllImport(Library, EntryPoint = "bfForgeEndPass", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int EndPass(ForgeSafeHandle frame);
    [DllImport(Library, EntryPoint = "bfForgeSetDepthTexture", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int SetDepthTexture(ForgeSafeHandle material, ForgeSafeHandle texture);
    [DllImport(Library, EntryPoint = "bfForgeCreateMaterialDepthStencil", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int CreateMaterialDepthStencil(ForgeSafeHandle context, [MarshalAs(UnmanagedType.LPUTF8Str)] string vertexFormat, byte* vertex, ulong vertexLength,
        [MarshalAs(UnmanagedType.LPUTF8Str)] string fragmentFormat, byte* fragment, ulong fragmentLength, in ForgeNativeDepthStencil state, int blend, int instanced, out ulong result);

    internal static void Check(int status)
    {
        if (status != 0)
            throw new ForgeException(Marshal.PtrToStringUTF8(LastError()) ?? "Native Forge operation failed.");
    }

    [DllImport(Library, EntryPoint = "bfForgeAbiVersion", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern uint AbiVersion();
    [DllImport(Library, EntryPoint = "bfForgeLastError", CallingConvention = Convention, ExactSpelling = true)]
    private static extern nint LastError();
    [DllImport(Library, EntryPoint = "bfForgeGetDeviceInteropInfo", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int GetDeviceInteropInfo(ForgeSafeHandle context, byte* deviceUuid, byte* driverUuid, out uint flags);
    [DllImport(Library, EntryPoint = "bfForgeRelease", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern void Release(ulong handle);
    [DllImport(Library, EntryPoint = "bfForgeDrainReleases", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int DrainReleases();
    [DllImport(Library, EntryPoint = "bfForgeCreateContext", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int CreateContext(uint backend, int validation, out ulong result);
    [DllImport(Library, EntryPoint = "bfForgeCreateContextWithDevice", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int CreateContextWithDevice(uint backend, int validation, [MarshalAs(UnmanagedType.LPUTF8Str)] string deviceName, out ulong result);
    [DllImport(Library, EntryPoint = "bfForgeOpenWindow", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int OpenWindow(ForgeSafeHandle context, [MarshalAs(UnmanagedType.LPUTF8Str)] string title,
        uint width, uint height, uint slots, int resizable, int vsync, out ulong result);
    [DllImport(Library, EntryPoint = "bfForgeOpenWindowConfigured", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int OpenWindowConfigured(ForgeSafeHandle context, [MarshalAs(UnmanagedType.LPUTF8Str)] string title,
        uint width, uint height, uint slots, int resizable, int vsync, int presentMode, uint imageCount, out ulong result);
    [DllImport(Library, EntryPoint = "bfForgeOpenWindowAppearance", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int OpenWindowAppearance(ForgeSafeHandle context, [MarshalAs(UnmanagedType.LPUTF8Str)] string title, uint width, uint height, uint slots, int resizable, int vsync, int presentMode, uint imageCount, int mode, int border, int state, int x, int y, int monitor, int refreshRate, out ulong result);
    [DllImport(Library, EntryPoint = "bfForgeUpdateWindow", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int UpdateWindow(ForgeSafeHandle window, out int open);
    [DllImport(Library, EntryPoint = "bfForgeSetCursorCaptured", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int SetCursorCaptured(ForgeSafeHandle window, int captured);
    [DllImport(Library, EntryPoint = "bfForgeGetCursorCaptured", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int GetCursorCaptured(ForgeSafeHandle window, out int captured);
    [DllImport(Library, EntryPoint = "bfForgeCloseWindow", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int CloseWindow(ForgeSafeHandle window);
    [DllImport(Library, EntryPoint = "bfForgeResizeWindow", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int ResizeWindow(ForgeSafeHandle window, uint width, uint height);
    [DllImport(Library, EntryPoint = "bfForgeMinimizeWindow", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int MinimizeWindow(ForgeSafeHandle window, int minimized);
    [DllImport(Library, EntryPoint = "bfForgeDrainWindowInput", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int DrainWindowInput(ForgeSafeHandle window, ForgeNativeInputEvent* events, uint capacity, out uint count);
    [DllImport(Library, EntryPoint = "bfForgeBeginFrame", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int BeginFrame(ForgeSafeHandle window, out ulong result);
    [DllImport(Library, EntryPoint = "bfForgeCreateMesh", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int CreateMesh(ForgeSafeHandle context, ForgeVertex* vertices, ulong vertexCount, uint* indices, ulong indexCount, out ulong result);
    [DllImport(Library, EntryPoint = "bfForgeCreateTexture", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int CreateTexture(ForgeSafeHandle context, uint width, uint height, int srgb, byte* pixels, ulong length, out ulong result);
    [DllImport(Library, EntryPoint = "bfForgeUpdateTexture", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int UpdateTexture(ForgeSafeHandle texture, uint width, uint height, int srgb, byte* pixels, ulong length);
    [DllImport(Library, EntryPoint = "bfForgeCreateExternalTexture", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int CreateExternalTexture(ForgeSafeHandle context, uint width, uint height, out ulong texture);
    [DllImport(Library, EntryPoint = "bfForgeRetainTexture", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int RetainTexture(ForgeSafeHandle texture, out ulong retained);
    [DllImport(Library, EntryPoint = "bfForgeExportExternalTexture", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int ExportExternalTexture(ForgeSafeHandle texture, out nint memory, out nint toCompute, out nint toGraphics, out uint width, out uint height);
    [DllImport(Library, EntryPoint = "bfForgePublishExternalTexture", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int PublishExternalTexture(ForgeSafeHandle texture);
    [DllImport(Library, EntryPoint = "bfForgeCreateMaterial", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int CreateMaterial(ForgeSafeHandle context, [MarshalAs(UnmanagedType.LPUTF8Str)] string vertexFormat, byte* vertexCode,
        ulong vertexLength, [MarshalAs(UnmanagedType.LPUTF8Str)] string fragmentFormat, byte* fragmentCode, ulong fragmentLength, out ulong result);
    [DllImport(Library, EntryPoint = "bfForgeCreateMaterialConfigured", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int CreateMaterialConfigured(ForgeSafeHandle context, [MarshalAs(UnmanagedType.LPUTF8Str)] string vertexFormat, byte* vertexCode,
        ulong vertexLength, [MarshalAs(UnmanagedType.LPUTF8Str)] string fragmentFormat, byte* fragmentCode, ulong fragmentLength,
        int depthTest, int depthWrite, int premultipliedAlphaBlend, int instanced, out ulong result);
    [DllImport(Library, EntryPoint = "bfForgeCreateInstanceBuffer", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int CreateInstanceBuffer(ForgeSafeHandle context, ForgeNativeInstance* instances, ulong count, out ulong result);
    [DllImport(Library, EntryPoint = "bfForgeSetTexture", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int SetTexture(ForgeSafeHandle material, ForgeSafeHandle texture);
    [DllImport(Library, EntryPoint = "bfForgeSetMaterialParameters", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int SetMaterialParameters(ForgeSafeHandle owner, byte* data, uint length);
    [DllImport(Library, EntryPoint = "bfForgeSetComputeParameters", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int SetComputeParameters(ForgeSafeHandle owner, byte* data, uint length);
    [DllImport(Library, EntryPoint = "bfForgeSetMaterialTextureParameter", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int SetMaterialTextureParameter(ForgeSafeHandle owner, uint index, ulong texture);
    [DllImport(Library, EntryPoint = "bfForgeSetComputeTextureParameter", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int SetComputeTextureParameter(ForgeSafeHandle owner, uint index, ulong texture);

    [DllImport(Library, EntryPoint = "bfForgeSetBaseColor", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int SetBaseColor(ForgeSafeHandle material, in FVector4 color);
    [DllImport(Library, EntryPoint = "bfForgeSetView", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int SetView(ForgeSafeHandle frame, in FMatrix4x4 view, float fov, float nearPlane, float farPlane, in FVector4 clear);
    [DllImport(Library, EntryPoint = "bfForgeDraw", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int Draw(ForgeSafeHandle frame, ForgeSafeHandle mesh, ForgeSafeHandle material, in FMatrix4x4 model);
    [DllImport(Library, EntryPoint = "bfForgeDrawWithUv", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int DrawWithUv(ForgeSafeHandle frame, ForgeSafeHandle mesh, ForgeSafeHandle material, in FMatrix4x4 model, in FVector4 uvTransform);
    [DllImport(Library, EntryPoint = "bfForgeDrawInstanced", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int DrawInstanced(ForgeSafeHandle frame, ForgeSafeHandle mesh, ForgeSafeHandle material, ForgeSafeHandle instances);
    [DllImport(Library, EntryPoint = "bfForgeDrawInstancedTransformed", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int DrawInstancedTransformed(ForgeSafeHandle frame, ForgeSafeHandle mesh, ForgeSafeHandle material, ForgeSafeHandle instances, in FMatrix4x4 matrix);
    [DllImport(Library, EntryPoint = "bfForgeDrawInstancedPrefix", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int DrawInstancedPrefix(ForgeSafeHandle frame, ForgeSafeHandle mesh, ForgeSafeHandle material, ForgeSafeHandle instances, in FMatrix4x4 matrix, uint count);
    [DllImport(Library, EntryPoint = "bfForgePresent", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int Present(ForgeSafeHandle frame);
    [DllImport(Library, EntryPoint = "bfForgeCancel", CallingConvention = Convention, ExactSpelling = true)]
    internal static extern int Cancel(ForgeSafeHandle frame);
}
