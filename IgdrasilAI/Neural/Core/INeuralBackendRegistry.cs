namespace IgdrasilEngine.Engine.AI.Neural.Core;

/// <summary>
/// Реестр для регистрации и управления нейросетевыми бэкендами
/// </summary>
public interface INeuralBackendRegistry
{
    /// <summary>
    /// Регистрировать новый бэкенд
    /// </summary>
    void RegisterBackend(string name, Func<INeuralBackend> factory);
    
    /// <summary>
    /// Получить зарегистрированный бэкенд
    /// </summary>
    INeuralBackend? GetBackend(string name);
    
    /// <summary>
    /// Получить все доступные бэкенды
    /// </summary>
    IReadOnlyList<string> GetAvailableBackends();
    
    /// <summary>
    /// Установить бэкенд по умолчанию
    /// </summary>
    void SetDefaultBackend(string name);
    
    /// <summary>
    /// Получить бэкенд по умолчанию
    /// </summary>
    INeuralBackend? GetDefaultBackend();
}

/// <summary>
/// Реализация реестра
/// </summary>
public class NeuralBackendRegistry : INeuralBackendRegistry
{
    private readonly Dictionary<string, Func<INeuralBackend>> _backends = new();
    private readonly Dictionary<string, INeuralBackend> _instances = new();
    private string? _defaultBackend;

    public void RegisterBackend(string name, Func<INeuralBackend> factory)
    {
        _backends[name] = factory;
    }

    public INeuralBackend? GetBackend(string name)
    {
        if (!_backends.ContainsKey(name))
            return null;
        
        if (!_instances.ContainsKey(name))
        {
            _instances[name] = _backends[name]();
        }
        
        return _instances[name];
    }

    public IReadOnlyList<string> GetAvailableBackends() => _backends.Keys.ToList();

    public void SetDefaultBackend(string name)
    {
        if (!_backends.ContainsKey(name))
            throw new ArgumentException($"Backend '{name}' not registered");
        
        _defaultBackend = name;
    }

    public INeuralBackend? GetDefaultBackend()
    {
        if (_defaultBackend == null)
            return null;
        
        return GetBackend(_defaultBackend);
    }
}
