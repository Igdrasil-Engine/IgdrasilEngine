using IgdrasilEngine.Engine.Bifrost.Forge.Interop;
using IgdrasilEngine.Engine.Bifrost.Primitives.Shaders;
using System.Runtime.InteropServices;

namespace IgdrasilEngine.Engine.Bifrost.Forge;

/// <summary>Managed owner of a native Forge context. Open a window before creating resources.</summary>
public sealed class ForgeContext : ForgeObject
{
    private uint _lastMaterialId;
    private readonly Dictionary<uint,WeakReference<ForgeMaterial>> _materialsById = [];
    /// <summary>Object identities stable for this context's lifetime. Access on the rendering thread.</summary>
    public ForgeObjectIdRegistry ObjectIds { get; } = new();
    internal uint AllocateMaterialId(ForgeMaterial material)
    {
        CheckUsable();
        if (_lastMaterialId == uint.MaxValue) throw new InvalidOperationException("Material ID space exhausted.");
        var id = ++_lastMaterialId; _materialsById.Add(id,new(material)); return id;
    }
    /// <summary>Resolves a live material instance from a GPU/readback ID without extending its lifetime.</summary>
    public bool TryGetMaterial(uint id, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out ForgeMaterial? material)
    {
        CheckUsable(); material = null;
        if (!_materialsById.TryGetValue(id,out var weak) || !weak.TryGetTarget(out var found) || found.IsDisposed) return false;
        material = found; return true;
    }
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
    public unsafe ForgeRenderTarget CreateRenderTarget(ForgeRenderTargetOptions options)
    {
        CheckUsable(); ArgumentNullException.ThrowIfNull(options); options.Validate();
        var colors = options.GetColorFormats();
        var formats = colors.Select(format => (uint)format).ToArray();
        ulong target;
        fixed (uint* data = formats)
            ForgeNative.Check(options.Storage
                ? ForgeNative.CreateStorageTarget(Handle, options.Width, options.Height, data, (uint)formats.Length, (uint)options.DepthFormat, options.Samples, out target)
                : ForgeNative.CreateRenderTargetMulti(Handle, options.Width, options.Height, data, (uint)formats.Length, (uint)options.DepthFormat, options.Samples, out target));
        return new ForgeRenderTarget(target, this, options with { ColorFormats = Array.AsReadOnly(colors) });
    }

    /// <summary>Compiles every pass and creates an automatically scheduled render pipeline. Targets are allocated on its first Execute.</summary>
    /// <param name="definition">Rune or precompiled shader, including declared targets and pass bindings.</param>
    /// <param name="compiler">Compiler registry; precompiled definitions do not require Slang.</param>
    /// <returns>A rendering-thread-affine pipeline owning its materials and render targets.</returns>
    public ForgeRenderPipeline CreateRenderPipeline(IShaderDefinitionSource definition, ForgeMaterialCompiler compiler)
    {
        CheckUsable(); ArgumentNullException.ThrowIfNull(definition); ArgumentNullException.ThrowIfNull(compiler);
        return new ForgeRenderPipeline(this,definition,compiler);
    }

    /// <summary>Creates a compute pipeline using storage binding 0, sampled color/depth bindings 1/2 and optional ID binding 13.</summary>
    /// <param name="description">Compiled compute shader and its output image format.</param>
    /// <returns>A disposable compute program.</returns>
    public unsafe ForgeComputeProgram CreateComputeProgram(ForgeComputeDescription description)
    {
        CheckUsable(); ArgumentNullException.ThrowIfNull(description); ArgumentNullException.ThrowIfNull(description.Shader);
        ValidateShader(description.Shader);
        var layout = new ForgeParameterLayout(description.Properties);
        using var defaults = new ForgeParameters(description.Properties);
        if (description.OutputFormat is not (ForgeRenderTargetColorFormat.Rgba8 or ForgeRenderTargetColorFormat.Rgba16Float or ForgeRenderTargetColorFormat.Rgba32Float or ForgeRenderTargetColorFormat.R32Uint or ForgeRenderTargetColorFormat.Rg32Uint or ForgeRenderTargetColorFormat.Rgba32Uint))
            throw new ArgumentOutOfRangeException(nameof(description));
        fixed (byte* code = description.Shader.Code)
        {
            ForgeNative.Check(ForgeNative.CreateComputeProgram(Handle,description.Shader.Format,code,(ulong)description.Shader.Code.Length,(uint)description.OutputFormat,out var handle));
            return new ForgeComputeProgram(handle,this,description.OutputFormat,layout,description.RequiresIdTexture);
        }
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
        var layout = new ForgeParameterLayout(description.Properties);
        using var defaults = new ForgeParameters(description.Properties);
        fixed (byte* vertex = description.Vertex.Code)
        fixed (byte* fragment = description.Fragment.Code)
        {
            var options = description.Options ?? new ForgeMaterialOptions();
            var depthStencil = ForgeNativeDepthStencil.From(options);
            ForgeNative.Check(ForgeNative.CreateMaterialForTargets(Handle, description.Vertex.Format, vertex, (ulong)description.Vertex.Code.Length,
                description.Fragment.Format, fragment, (ulong)description.Fragment.Code.Length, in depthStencil,
                options.PremultipliedAlphaBlend ? 1 : 0, options.Instanced ? 1 : 0, options.ColorAttachmentCount, options.Samples, out var handle));
            return new ForgeMaterial(handle, this,layout,description.RequiresIdTexture);
        }
    }

    /// <summary>Uploads immutable per-instance data for one instanced draw.</summary>
    public unsafe ForgeInstanceBuffer CreateInstanceBuffer(ReadOnlySpan<ForgeInstance> instances)
    {
        CheckUsable();
        var native = new ForgeNativeInstance[instances.Length];
        var ids = new uint[instances.Length];
        for (var i = 0; i < instances.Length; i++)
        {
            native[i] = instances[i].ToNative(); ids[i] = instances[i].ObjectId;
            if (ids[i] != 0 && !ObjectIds.TryResolve(ids[i],out _)) throw new ArgumentException("Unknown instance Object ID in this context.");
        }
        fixed (ForgeNativeInstance* data = native)
        fixed (uint* objectIds = ids)
        { ForgeNative.Check(ForgeNative.CreateInstanceBufferWithIds(Handle, data, objectIds, (ulong)native.Length, out var handle)); return new ForgeInstanceBuffer(handle, this); }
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
