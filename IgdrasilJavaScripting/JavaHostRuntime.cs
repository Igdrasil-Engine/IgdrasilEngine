using System.Collections;

namespace IgdrasilEngine.Engine.Scripting.Java;

public static class JavaHostRuntime
{
    private static readonly AsyncLocal<JavaEngine?> CurrentEngine = new();

    public static object? get(string path) => RequireEngine().GetRegisteredMember(path);

    public static bool has(string path) => RequireEngine().HasRegisteredMember(path);

    public static object? invoke(string path, params object?[]? args) =>
        RequireEngine().InvokeRegisteredMember(path, args);

    public static IDictionary entries()
    {
        var engine = RequireEngine();
        return new Dictionary<string, object?>(engine.GetRegisteredEntries(), StringComparer.Ordinal);
    }

    internal static IDisposable Push(JavaEngine engine)
    {
        ArgumentNullException.ThrowIfNull(engine);
        var previous = CurrentEngine.Value;
        CurrentEngine.Value = engine;
        return new Scope(previous);
    }

    private static JavaEngine RequireEngine() =>
        CurrentEngine.Value
        ?? throw new InvalidOperationException("Java host runtime is not bound to an active JavaEngine execution scope.");

    private sealed class Scope(JavaEngine? previous) : IDisposable
    {
        public void Dispose()
        {
            CurrentEngine.Value = previous;
            GC.SuppressFinalize(this);
        }
    }
}
