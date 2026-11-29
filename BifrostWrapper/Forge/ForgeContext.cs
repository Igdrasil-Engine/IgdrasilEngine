using IgdrasilEngine.Engine.Bifrost.Forge.Interop;
using IgdrasilEngine.Engine.Bifrost.Primitives.Shaders;
using System.Runtime.InteropServices;

namespace IgdrasilEngine.Engine.Bifrost.Forge;

/// <summary>Managed owner of a native Forge context. Open a window before creating resources.</summary>
public sealed class ForgeContext : ForgeObject
{
    private ForgeContext(ulong handle) : base(handle, null) { }

    /// <summary>Creates the Vulkan-backed Forge context on the current thread. Validation also enables synchronization validation.</summary>
    public static ForgeContext CreateVulkan(bool validation = false)
    {
        EnsureSupportedPlatform();
        if (ForgeNative.AbiVersion() != 1) throw new NotSupportedException("Unsupported Bifrost Forge native ABI version.");
        ForgeNative.Check(ForgeNative.CreateContext(1, validation ? 1 : 0, out var handle));
        return new ForgeContext(handle);
    }

    /// <summary>Creates a Vulkan context selecting the first compatible GPU containing the case-sensitive name substring.</summary>
    /// <param name="deviceName">GPU name or substring; an unmatched name fails when opening the first window without fallback.</param>
    /// <param name="validation">Whether to enable validation and synchronization validation.</param>
    /// <returns>A context bound to the current thread.</returns>
    public static ForgeContext CreateVulkan(string deviceName, bool validation = false)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(deviceName);
        if (deviceName.Contains('\0')) throw new ArgumentException("GPU name contains a null character.", nameof(deviceName));
        EnsureSupportedPlatform();
        if (ForgeNative.AbiVersion() != 1) throw new NotSupportedException("Unsupported Bifrost Forge native ABI version.");
        ForgeNative.Check(ForgeNative.CreateContextWithDevice(1, validation ? 1 : 0, deviceName, out var handle));
        return new ForgeContext(handle);
    }

    /// <summary>Drains releases queued by finalizers for the current rendering thread.</summary>
    public static void DrainPendingReleases() => ForgeNative.Check(ForgeNative.DrainReleases());

    private static void EnsureSupportedPlatform()
    {
        if ((!OperatingSystem.IsWindows() && !OperatingSystem.IsLinux())
            || RuntimeInformation.ProcessArchitecture != Architecture.X64)
            throw new PlatformNotSupportedException("The current Forge bridge requires Windows x64 or Linux x64.");
    }

    /// <summary>Queries the actual Vulkan device and export support after a window has initialized the context.</summary>
    /// <returns>Raw Khronos identities and Vulkan-only export capabilities, not a promise that OpenCL can import them.</returns>
    public unsafe ForgeDeviceInteropInfo GetDeviceInteropInfo()
    {
        CheckUsable();
        var deviceUuid = new byte[16];
        var driverUuid = new byte[16];
        uint flags;
        fixed (byte* device = deviceUuid)
        fixed (byte* driver = driverUuid)
            ForgeNative.Check(ForgeNative.GetDeviceInteropInfo(Handle, device, driver, out flags));
        return new ForgeDeviceInteropInfo(deviceUuid, driverUuid, flags);
    }

    /// <summary>Creates a native window, surface and frame loop.</summary>
    public ForgeWindow OpenWindow(ForgeWindowOptions? options = null)
    {
        CheckUsable();
        options ??= new ForgeWindowOptions();
        ArgumentNullException.ThrowIfNull(options.Title);
        if (options.Title.Contains('\0')) throw new ArgumentException("Window title contains a null character.", nameof(options));
        if (!Enum.IsDefined(options.PresentMode)) throw new ArgumentOutOfRangeException(nameof(options), "Invalid present mode.");
        if (options.PreferredImageCount is < 1 or > 8) throw new ArgumentOutOfRangeException(nameof(options), "Preferred image count must be 1..8.");
        ulong handle;
        var status = ForgeNative.OpenWindowAppearance(Handle, options.Title, options.Width, options.Height, options.FramesInFlight,
            options.Resizable ? 1 : 0, options.VerticalSync ? 1 : 0, (int)options.PresentMode, options.PreferredImageCount,
            (int)options.Mode, (int)options.Border, (int)options.InitialState, options.X, options.Y, options.MonitorIndex, options.RefreshRate, out handle);
        ForgeNative.Check(status);
        return new ForgeWindow(handle, this);
    }

    /// <summary>Copies indexed triangle geometry into immutable GPU buffers; small meshes prefer host-visible device-local memory.</summary>
    public unsafe ForgeMesh CreateMesh(ReadOnlySpan<ForgeVertex> vertices, ReadOnlySpan<uint> indices)
    {
        CheckUsable();
        fixed (ForgeVertex* v = vertices)
        fixed (uint* i = indices)
        {
            ForgeNative.Check(ForgeNative.CreateMesh(Handle, v, (ulong)vertices.Length, i, (ulong)indices.Length, out var handle));
            return new ForgeMesh(handle, this);
        }
    }

    /// <summary>Copies and uploads tightly packed RGBA8 pixels. Textures use one mip, linear filtering and repeat addressing.</summary>
    public unsafe ForgeTexture CreateTexture(uint width, uint height, ReadOnlySpan<byte> rgba, bool srgb = true)
    {
        CheckUsable();
        fixed (byte* pixels = rgba)
        {
            ForgeNative.Check(ForgeNative.CreateTexture(Handle, width, height, srgb ? 1 : 0, pixels, (ulong)rgba.Length, out var handle));
            return new ForgeTexture(handle, this);
        }
    }

    /// <summary>Creates offscreen color and/or depth/stencil attachments that can be sampled by later passes.</summary>
    /// <param name="options">Immutable dimensions and formats.</param>
    /// <returns>A disposable target. Retrieved texture handles retain their images independently.</returns>
    public ForgeRenderTarget CreateRenderTarget(ForgeRenderTargetOptions options)
    {
        CheckUsable(); ArgumentNullException.ThrowIfNull(options); options.Validate();
        ForgeNative.Check(ForgeNative.CreateRenderTarget(Handle, options.Width, options.Height, (uint)options.ColorFormat, (uint)options.DepthFormat, out var target));
        return new ForgeRenderTarget(target, this, options);
    }

    /// <summary>Creates an optimal-tiling, exportable linear RGBA8 texture for one external compute write.</summary>
    /// <param name="width">Positive texture width.</param>
    /// <param name="height">Positive texture height.</param>
    /// <returns>A texture that cannot be bound until its external write has been published.</returns>
    public ForgeTexture CreateExternalTexture(uint width, uint height)
    {
        CheckUsable();
        if (width == 0 || height == 0) throw new ArgumentOutOfRangeException(nameof(width));
        ForgeNative.Check(ForgeNative.CreateExternalTexture(Handle, width, height, out var texture));
        return new ForgeTexture(texture, this);
    }

    /// <summary>Creates a material instance with immutable shader stages; assign a texture before drawing.</summary>
    public unsafe ForgeMaterial CreateMaterial(ForgeMaterialDescription description)
    {
        CheckUsable();
        ArgumentNullException.ThrowIfNull(description);
        ArgumentNullException.ThrowIfNull(description.Vertex);
        ArgumentNullException.ThrowIfNull(description.Fragment);
        ValidateShader(description.Vertex); ValidateShader(description.Fragment);
        fixed (byte* vertex = description.Vertex.Code)
        fixed (byte* fragment = description.Fragment.Code)
        {
            var options = description.Options ?? new ForgeMaterialOptions();
            var depthStencil = ForgeNativeDepthStencil.From(options);
            ForgeNative.Check(ForgeNative.CreateMaterialDepthStencil(Handle, description.Vertex.Format, vertex, (ulong)description.Vertex.Code.Length,
                description.Fragment.Format, fragment, (ulong)description.Fragment.Code.Length, in depthStencil,
                options.PremultipliedAlphaBlend ? 1 : 0, options.Instanced ? 1 : 0, out var handle));
            return new ForgeMaterial(handle, this);
        }
    }

    /// <summary>Uploads immutable per-instance data for one instanced draw.</summary>
    public unsafe ForgeInstanceBuffer CreateInstanceBuffer(ReadOnlySpan<ForgeInstance> instances)
    {
        CheckUsable();
        var native = new ForgeNativeInstance[instances.Length];
        for (var i = 0; i < instances.Length; i++) native[i] = instances[i].ToNative();
        fixed (ForgeNativeInstance* data = native)
        { ForgeNative.Check(ForgeNative.CreateInstanceBuffer(Handle, data, (ulong)native.Length, out var handle)); return new ForgeInstanceBuffer(handle, this); }
    }

    /// <summary>Compiles a shader description and creates its material on the context's rendering thread.</summary>
    /// <param name="definition">Shader stages using the Forge resource layout.</param>
    /// <param name="compiler">Compiler service configured for this context's backend.</param>
    /// <param name="passName">Optional exact pass name.</param>
    /// <param name="warning">Optional compiler warning receiver.</param>
    /// <returns>The material; assign a texture before drawing.</returns>
    public ForgeMaterial CreateMaterial(IShaderDefinitionSource definition, ForgeMaterialCompiler compiler,
        string? passName = null, Action<string>? warning = null)
    {
        CheckUsable();
        ArgumentNullException.ThrowIfNull(compiler);
        return CreateMaterial(compiler.Compile(definition, passName, warning));
    }

    private static void ValidateShader(ForgeShaderCode shader)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(shader.Format);
        ArgumentNullException.ThrowIfNull(shader.Code);
        if (shader.Format.Contains('\0')) throw new ArgumentException("Shader format contains a null character.");
    }
}
