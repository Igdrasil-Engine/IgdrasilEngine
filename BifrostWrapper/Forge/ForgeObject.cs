using IgdrasilEngine.Engine.Bifrost.Forge.Interop;

namespace IgdrasilEngine.Engine.Bifrost.Forge;

/// <summary>A rendering-thread-affine native Forge object. Dispose deterministically on its creating thread.</summary>
public abstract class ForgeObject : IDisposable
{
    internal ForgeSafeHandle Handle { get; }
    internal ForgeContext? Context { get; }
    internal int ThreadId { get; }
    /// <summary>Whether this managed handle has been disposed.</summary>
    public bool IsDisposed => Handle.IsClosed;

    internal ForgeObject(ulong handle, ForgeContext? context)
    {
        Handle = new ForgeSafeHandle(handle);
        Context = context;
        ThreadId = context?.ThreadId ?? Environment.CurrentManagedThreadId;
    }

    internal void CheckThread()
    {
        if (Environment.CurrentManagedThreadId != ThreadId)
            throw new InvalidOperationException("Forge objects must be used and disposed on their creating rendering thread.");
    }

    internal void CheckUsable()
    {
        CheckThread();
        ObjectDisposedException.ThrowIf(IsDisposed, this);
        if (Context is { IsDisposed: true }) throw new ObjectDisposedException(nameof(ForgeContext));
    }

    internal void CheckCompatible(ForgeObject other)
    {
        other.CheckUsable();
        if (!ReferenceEquals(Context, other.Context)) throw new ArgumentException("Forge resources belong to different contexts.");
    }

    /// <summary>Releases the handle. Child handles may be disposed after their context has been disposed.</summary>
    public virtual void Dispose()
    {
        if (IsDisposed) return;
        CheckThread();
        Handle.Dispose();
        GC.SuppressFinalize(this);
    }
}
