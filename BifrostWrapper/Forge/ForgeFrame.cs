using IgdrasilEngine.Engine.Mathematics.Matrices;
using IgdrasilEngine.Engine.Mathematics.Vectors;
using IgdrasilEngine.Engine.Bifrost.Forge.Interop;

namespace IgdrasilEngine.Engine.Bifrost.Forge;

/// <summary>An acquired native frame. Use a using scope to cancel automatically if it is not presented.</summary>
public sealed class ForgeFrame : ForgeObject
{
    internal ForgeFrame(ulong handle, ForgeContext context) : base(handle, context) { }
    /// <summary>Object ID captured by subsequent draws; zero denotes an unidentified draw. Material ID is assigned automatically.</summary>
    public uint ObjectId { get; private set; }
    /// <summary>Selects a stable entity or entity/mesh identity for subsequent draws.</summary>
    public void SetObjectIdentity(Guid entityGuid, int meshIndex = 0, ForgeObjectIdMode mode = ForgeObjectIdMode.Entity)
    { CheckUsable(); ObjectId = Context!.ObjectIds.GetOrCreate(entityGuid,meshIndex,mode); }
    /// <summary>Selects an existing ID from this context's registry, or zero to clear identity.</summary>
    public void SetObjectId(uint id)
    {
        CheckUsable();
        if (id != 0 && !Context!.ObjectIds.TryResolve(id,out _)) throw new ArgumentException("Unknown Object ID in this context.",nameof(id));
        ObjectId = id;
    }

    /// <summary>Begins an explicit pass; null targets the window. Passes cannot be nested.</summary>
    /// <param name="target">Offscreen target, or null for the acquired window image.</param>
    /// <param name="options">Load/store and clear settings, defaulting to Clear/Store.</param>
    public void BeginPass(ForgeRenderTarget? target = null, ForgeRenderPassOptions? options = null)
    {
        CheckUsable();
        if (target is not null) { target.CheckUsable(); CheckCompatible(target); }
        var native = ForgeNativePassOptions.From(options ?? new ForgeRenderPassOptions());
        var handle = target is null ? 0ul : unchecked((ulong)target.Handle.DangerousGetHandle().ToInt64());
        var result = ForgeNative.BeginPass(Handle, handle, in native);
        GC.KeepAlive(target); ForgeNative.Check(result);
    }

    /// <summary>Ends the current explicit pass. End every pass before presenting.</summary>
    public void EndPass() { CheckUsable(); ForgeNative.Check(ForgeNative.EndPass(Handle)); }

    /// <summary>Queues compute outside an active graphics pass. Output becomes sampled color for later passes.</summary>
    /// <param name="program">Compute program from this context.</param>
    /// <param name="target">Single-sample target with Storage enabled.</param>
    /// <param name="groupsX">Positive group count X.</param>
    /// <param name="groupsY">Positive group count Y.</param>
    /// <param name="groupsZ">Positive group count Z.</param>
    /// <param name="colorIndex">Destination color attachment.</param>
    /// <param name="inputColor">Optional sampled color.</param>
    /// <param name="inputDepth">Optional sampled depth.</param>
    /// <param name="inputIds">Optional unsigned RG/RGBA texture read by RuneLoadIds.</param>
    public void Dispatch(ForgeComputeProgram program, ForgeRenderTarget target, uint groupsX, uint groupsY = 1, uint groupsZ = 1,
        uint colorIndex = 0, ForgeTexture? inputColor = null, ForgeTexture? inputDepth = null, ForgeTexture? inputIds = null)
    {
        CheckUsable(); ArgumentNullException.ThrowIfNull(program); ArgumentNullException.ThrowIfNull(target);
        CheckCompatible(program); CheckCompatible(target);
        if (groupsX == 0 || groupsY == 0 || groupsZ == 0) throw new ArgumentOutOfRangeException(nameof(groupsX));
        if (inputColor is not null) CheckCompatible(inputColor);
        if (inputDepth is not null) CheckCompatible(inputDepth);
        if (inputIds is not null)
        {
            CheckCompatible(inputIds);
            if (inputIds.ColorFormat is not (ForgeRenderTargetColorFormat.Rg32Uint or ForgeRenderTargetColorFormat.Rgba32Uint)) throw new ArgumentException("Input IDs require Rg32Uint/Rgba32Uint.");
        }
        if (program.RequiresIdTexture && inputIds is null) throw new InvalidOperationException("This compute pass requires inputIds.");
        var ids = inputIds is null ? 0ul : unchecked((ulong)inputIds.Handle.DangerousGetHandle().ToInt64());
        var color = inputColor is null ? 0ul : unchecked((ulong)inputColor.Handle.DangerousGetHandle().ToInt64());
        var depth = inputDepth is null ? 0ul : unchecked((ulong)inputDepth.Handle.DangerousGetHandle().ToInt64());
        program.FlushParameters();
        var status = ForgeNative.DispatchWithIds(Handle,program.Handle,target.Handle,groupsX,groupsY,groupsZ,colorIndex,color,depth,ids);
        GC.KeepAlive(inputColor); GC.KeepAlive(inputDepth); GC.KeepAlive(inputIds); ForgeNative.Check(status);
    }

    /// <summary>Sets camera and clear settings for the active pass and subsequent passes, or the implicit window pass.</summary>
    public void SetView(ForgeView view)
    {
        CheckUsable(); ArgumentNullException.ThrowIfNull(view);
        var matrix = ForgeMatrixPacking.ToNative(view.View); var color = view.ClearColor;
        ForgeNative.Check(ForgeNative.SetView(Handle, in matrix, view.VerticalFieldOfView, view.NearPlane, view.FarPlane, in color));
    }

    /// <summary>Queues a mesh with the identity model transform.</summary>
    public void Draw(ForgeMesh mesh, ForgeMaterial material) => Draw(mesh, material, FMatrix4x4.Identity);

    /// <summary>Queues a snapshot using an IgdrasilMath model matrix; native packing is handled internally.</summary>
    public void Draw(ForgeMesh mesh, ForgeMaterial material, FMatrix4x4 transform)
    {
        CheckUsable(); ArgumentNullException.ThrowIfNull(mesh); ArgumentNullException.ThrowIfNull(material);
        CheckCompatible(mesh); CheckCompatible(material);
        var native = ForgeMatrixPacking.ToNative(transform);
        material.PrepareDraw(this); ForgeNative.Check(ForgeNative.Draw(Handle, mesh.Handle, material.Handle, in native));
    }

    /// <summary>Queues a snapshot with an atlas UV transform. Shaders may opt into the trailing Forge frame uniform.</summary>
    public void Draw(ForgeMesh mesh, ForgeMaterial material, FMatrix4x4 transform, ForgeUvTransform uvTransform)
    {
        CheckUsable(); ArgumentNullException.ThrowIfNull(mesh); ArgumentNullException.ThrowIfNull(material);
        CheckCompatible(mesh); CheckCompatible(material);
        var native = ForgeMatrixPacking.ToNative(transform);
        var uv = uvTransform.ToNative();
        material.PrepareDraw(this); ForgeNative.Check(ForgeNative.DrawWithUv(Handle, mesh.Handle, material.Handle, in native, in uv));
    }
    /// <summary>Queues one indexed GPU-instanced draw. The material must have <see cref="ForgeMaterialOptions.Instanced"/> enabled.</summary>
    public void DrawInstanced(ForgeMesh mesh, ForgeMaterial material, ForgeInstanceBuffer instances)
    { CheckUsable(); ArgumentNullException.ThrowIfNull(mesh); ArgumentNullException.ThrowIfNull(material); ArgumentNullException.ThrowIfNull(instances); CheckCompatible(mesh); CheckCompatible(material); CheckCompatible(instances); material.PrepareDraw(this); ForgeNative.Check(ForgeNative.DrawInstanced(Handle, mesh.Handle, material.Handle, instances.Handle)); }

    /// <summary>Draws persistent local instances under a shared camera-relative body transform.</summary>
    public void DrawInstanced(ForgeMesh mesh, ForgeMaterial material, ForgeInstanceBuffer instances, FMatrix4x4 transform)
    {
        CheckUsable(); ArgumentNullException.ThrowIfNull(mesh); ArgumentNullException.ThrowIfNull(material); ArgumentNullException.ThrowIfNull(instances);
        CheckCompatible(mesh); CheckCompatible(material); CheckCompatible(instances);
        var native = ForgeMatrixPacking.ToNative(transform);
        material.PrepareDraw(this); ForgeNative.Check(ForgeNative.DrawInstancedTransformed(Handle, mesh.Handle, material.Handle, instances.Handle, in native));
    }

    /// <summary>Draws a nonempty prefix of a persistent instance buffer for density LOD.</summary>
    public void DrawInstanced(ForgeMesh mesh, ForgeMaterial material, ForgeInstanceBuffer instances, FMatrix4x4 transform, uint count)
    {
        CheckUsable(); ArgumentNullException.ThrowIfNull(mesh); ArgumentNullException.ThrowIfNull(material); ArgumentNullException.ThrowIfNull(instances);
        if (count == 0) throw new ArgumentOutOfRangeException(nameof(count));
        CheckCompatible(mesh); CheckCompatible(material); CheckCompatible(instances);
        var native = ForgeMatrixPacking.ToNative(transform);
        material.PrepareDraw(this); ForgeNative.Check(ForgeNative.DrawInstancedPrefix(Handle, mesh.Handle, material.Handle, instances.Handle, in native, count));
    }

    /// <summary>Records, submits and presents the frame, then disposes its managed handle.</summary>
    public void Present()
    {
        CheckUsable(); ForgeNative.Check(ForgeNative.Present(Handle)); Dispose();
    }

    /// <summary>Discards the queued draws, returns the acquired image and disposes the frame.</summary>
    public void Cancel()
    {
        CheckUsable(); ForgeNative.Check(ForgeNative.Cancel(Handle)); Dispose();
    }
}
