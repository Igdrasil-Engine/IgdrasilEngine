using IgdrasilEngine.Engine.Mathematics.Matrices;
using IgdrasilEngine.Engine.Mathematics.Vectors;
using IgdrasilEngine.Engine.Bifrost.Forge.Interop;

namespace IgdrasilEngine.Engine.Bifrost.Forge;

/// <summary>An acquired native frame. Use a using scope to cancel automatically if it is not presented.</summary>
public sealed class ForgeFrame : ForgeObject
{
    internal ForgeFrame(ulong handle, ForgeContext context) : base(handle, context) { }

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
        ForgeNative.Check(ForgeNative.Draw(Handle, mesh.Handle, material.Handle, in native));
    }

    /// <summary>Queues a snapshot with an atlas UV transform. Shaders may opt into the trailing Forge frame uniform.</summary>
    public void Draw(ForgeMesh mesh, ForgeMaterial material, FMatrix4x4 transform, ForgeUvTransform uvTransform)
    {
        CheckUsable(); ArgumentNullException.ThrowIfNull(mesh); ArgumentNullException.ThrowIfNull(material);
        CheckCompatible(mesh); CheckCompatible(material);
        var native = ForgeMatrixPacking.ToNative(transform);
        var uv = uvTransform.ToNative();
        ForgeNative.Check(ForgeNative.DrawWithUv(Handle, mesh.Handle, material.Handle, in native, in uv));
    }
    /// <summary>Queues one indexed GPU-instanced draw. The material must have <see cref="ForgeMaterialOptions.Instanced"/> enabled.</summary>
    public void DrawInstanced(ForgeMesh mesh, ForgeMaterial material, ForgeInstanceBuffer instances)
    { CheckUsable(); ArgumentNullException.ThrowIfNull(mesh); ArgumentNullException.ThrowIfNull(material); ArgumentNullException.ThrowIfNull(instances); CheckCompatible(mesh); CheckCompatible(material); CheckCompatible(instances); ForgeNative.Check(ForgeNative.DrawInstanced(Handle, mesh.Handle, material.Handle, instances.Handle)); }

    /// <summary>Draws persistent local instances under a shared camera-relative body transform.</summary>
    public void DrawInstanced(ForgeMesh mesh, ForgeMaterial material, ForgeInstanceBuffer instances, FMatrix4x4 transform)
    {
        CheckUsable(); ArgumentNullException.ThrowIfNull(mesh); ArgumentNullException.ThrowIfNull(material); ArgumentNullException.ThrowIfNull(instances);
        CheckCompatible(mesh); CheckCompatible(material); CheckCompatible(instances);
        var native = ForgeMatrixPacking.ToNative(transform);
        ForgeNative.Check(ForgeNative.DrawInstancedTransformed(Handle, mesh.Handle, material.Handle, instances.Handle, in native));
    }

    /// <summary>Draws a nonempty prefix of a persistent instance buffer for density LOD.</summary>
    public void DrawInstanced(ForgeMesh mesh, ForgeMaterial material, ForgeInstanceBuffer instances, FMatrix4x4 transform, uint count)
    {
        CheckUsable(); ArgumentNullException.ThrowIfNull(mesh); ArgumentNullException.ThrowIfNull(material); ArgumentNullException.ThrowIfNull(instances);
        if (count == 0) throw new ArgumentOutOfRangeException(nameof(count));
        CheckCompatible(mesh); CheckCompatible(material); CheckCompatible(instances);
        var native = ForgeMatrixPacking.ToNative(transform);
        ForgeNative.Check(ForgeNative.DrawInstancedPrefix(Handle, mesh.Handle, material.Handle, instances.Handle, in native, count));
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
