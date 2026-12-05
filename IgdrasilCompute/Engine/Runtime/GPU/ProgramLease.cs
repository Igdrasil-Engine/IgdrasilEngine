namespace IgdrasilEngine.Engine.Runtime.GPU;

/// <summary>An independently retained executable. Disposing a lease does not evict the cache or invalidate other users.</summary>
public sealed class ProgramLease : IDisposable
{
    private readonly Program _program;
    private readonly object _gate = new();
    private bool _disposed;

    /// <summary>Content and compiler identity key of the cached executable.</summary>
    public string CacheKey { get; }
    /// <summary>Where this acquisition obtained its executable.</summary>
    public ProgramCacheOrigin Origin { get; }

    internal ProgramLease(Program program, string key, ProgramCacheOrigin origin)
    {
        _program = program;
        CacheKey = key;
        Origin = origin;
    }

    /// <summary>Creates a private mutable kernel; argument state is never shared with another executor.</summary>
    /// <param name="name">Entry point in the executable.</param>
    /// <returns>A kernel owned by the caller.</returns>
    public Kernel CreateKernel(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        lock (_gate)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            return _program.CreateKernel(name);
        }
    }

    /// <summary>Releases only this lease's native program reference.</summary>
    public void Dispose()
    {
        lock (_gate)
        {
            if (_disposed) return;
            _program.Dispose();
            _disposed = true;
        }
    }
}
