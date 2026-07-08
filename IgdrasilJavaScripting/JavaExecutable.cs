using System.Diagnostics.CodeAnalysis;

namespace IgdrasilEngine.Engine.Scripting.Java;


internal sealed class JavaExecutable(JavaEngine engine, string script) : IScript<object>
{
    private readonly Dictionary<string, object?> _localValues = new(StringComparer.Ordinal);

    public void Execute()
    {
        _ = Evaluate();
    }

    public object Evaluate()
    {
        if (_localValues.TryGetValue(script, out var localValue))
        {
            return localValue!;
        }

        return engine.Evaluate(script);
    }

    public void SetValue<T>(string key, T value)
    {
        ArgumentException.ThrowIfNullOrEmpty(key);
        _localValues[key] = value;
    }

    public void DeleteValue<T>(string key)
    {
        ArgumentException.ThrowIfNullOrEmpty(key);
        _localValues.Remove(key);
    }

    public T? GetValue<T>(string name)
    {
        ArgumentException.ThrowIfNullOrEmpty(name);

        if (_localValues.TryGetValue(name, out var localValue) && localValue is T typedLocalValue)
        {
            return typedLocalValue;
        }

        return engine.GetValue<T>(name);
    }

    public bool TryGetValue<T>(string name, [NotNullWhen(true)] out T? value)
    {
        ArgumentException.ThrowIfNullOrEmpty(name);

        if (_localValues.TryGetValue(name, out var localValue) && localValue is T typedLocalValue)
        {
            value = typedLocalValue;
            return true;
        }

        return engine.TryGetValue(name, out value);
    }

    public Task ExecuteAsync(CancellationToken cancellationToken = default) =>
        Task.Run(Execute, cancellationToken);

    public Task<object> EvaluateAsync(CancellationToken cancellationToken = default) =>
        Task.Run(Evaluate, cancellationToken);

    public void Dispose()
    {
        _localValues.Clear();
        GC.SuppressFinalize(this);
    }
}

internal sealed class JavaArtifactExecutable(JavaEngine engine, byte[] artifactBytes) : IScript<object>
{
    private readonly Dictionary<string, object?> _localValues = new(StringComparer.Ordinal);

    public void Execute()
    {
        _ = Evaluate();
    }

    public object Evaluate()
    {
        if (_localValues.TryGetValue("__result", out var localValue))
        {
            return localValue!;
        }

        using var stream = new MemoryStream(artifactBytes, writable: false);
        return engine.Evaluate(stream);
    }

    public void SetValue<T>(string key, T value)
    {
        ArgumentException.ThrowIfNullOrEmpty(key);
        _localValues[key] = value;
    }

    public void DeleteValue<T>(string key)
    {
        ArgumentException.ThrowIfNullOrEmpty(key);
        _localValues.Remove(key);
    }

    public T? GetValue<T>(string name)
    {
        ArgumentException.ThrowIfNullOrEmpty(name);

        if (_localValues.TryGetValue(name, out var localValue) && localValue is T typedLocalValue)
        {
            return typedLocalValue;
        }

        return engine.GetValue<T>(name);
    }

    public bool TryGetValue<T>(string name, [NotNullWhen(true)] out T? value)
    {
        ArgumentException.ThrowIfNullOrEmpty(name);

        if (_localValues.TryGetValue(name, out var localValue) && localValue is T typedLocalValue)
        {
            value = typedLocalValue;
            return true;
        }

        return engine.TryGetValue(name, out value);
    }

    public Task ExecuteAsync(CancellationToken cancellationToken = default) =>
        Task.Run(Execute, cancellationToken);

    public Task<object> EvaluateAsync(CancellationToken cancellationToken = default) =>
        Task.Run(Evaluate, cancellationToken);

    public void Dispose()
    {
        _localValues.Clear();
        GC.SuppressFinalize(this);
    }
}
