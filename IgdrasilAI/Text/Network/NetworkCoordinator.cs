using System.Collections.Concurrent;
using IgdrasilLogging.Engine.Logging;

namespace IgdrasilEngine.Engine.AI.Text.Network;

/// <summary>
/// Координатор для управления очередью генерации в мультиагентной сети.
/// Гарантирует, что только один агент генерирует ответ в момент времени.
/// </summary>
public class NetworkCoordinator
{
    private readonly IAgentNetwork _network;
    private readonly ConcurrentDictionary<string, NetworkAgent<string>> _agents;
    private readonly ILogger _logger;
    private readonly SemaphoreSlim _generationLock;
    private readonly ConcurrentQueue<string> _generationQueue;
    private readonly CancellationTokenSource _coordinatorCts;
    private Task? _coordinatorTask;

    /// <summary>
    /// Событие, когда агент начинает генерацию.
    /// </summary>
    public event Action<string>? OnAgentGenerationStarted;

    /// <summary>
    /// Событие, когда агент завершает генерацию.
    /// </summary>
    public event Action<string, TimeSpan>? OnAgentGenerationCompleted;

    public NetworkCoordinator(IAgentNetwork network, ILogger logger)
    {
        _network = network ?? throw new ArgumentNullException(nameof(network));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _agents = new ConcurrentDictionary<string, NetworkAgent<string>>();
        _generationLock = new SemaphoreSlim(1, 1);
        _generationQueue = new ConcurrentQueue<string>();
        _coordinatorCts = new CancellationTokenSource();
    }

    /// <summary>
    /// Регистрирует агента в координаторе.
    /// </summary>
    public void RegisterAgent(NetworkAgent<string> agent)
    {
        if (_agents.TryAdd(agent.Name, agent))
        {
            _logger.Info($"Agent '{agent.Name}' registered in coordinator");
        }
    }

    /// <summary>
    /// Отменяет регистрацию агента.
    /// </summary>
    public void UnregisterAgent(string agentName)
    {
        if (_agents.TryRemove(agentName, out _))
        {
            _logger.Info($"Agent '{agentName}' unregistered from coordinator");
        }
    }

    /// <summary>
    /// Запускает генерацию для агента (добавляет в очередь).
    /// </summary>
    public void RequestGeneration(string agentName)
    {
        if (!_agents.ContainsKey(agentName))
        {
            _logger.Warning($"Agent '{agentName}' not found in coordinator");
            return;
        }

        _generationQueue.Enqueue(agentName);
        _logger.Debug($"Agent '{agentName}' added to generation queue. Queue size: {_generationQueue.Count}");
    }

    /// <summary>
    /// Запускает координатор (обработка очереди генерации).
    /// </summary>
    public void Start()
    {
        if (_coordinatorTask != null && !_coordinatorTask.IsCompleted)
        {
            _logger.Warning("Coordinator already started");
            return;
        }

        _coordinatorTask = Task.Run(ProcessGenerationQueueAsync);
        _logger.Info("Network coordinator started");
    }

    /// <summary>
    /// Останавливает координатор.
    /// </summary>
    public async Task StopAsync()
    {
        _coordinatorCts.Cancel();

        if (_coordinatorTask != null)
        {
            await _coordinatorTask;
        }

        _logger.Info("Network coordinator stopped");
    }

    /// <summary>
    /// Обрабатывает очередь генерации.
    /// </summary>
    private async Task ProcessGenerationQueueAsync()
    {
        while (!_coordinatorCts.Token.IsCancellationRequested)
        {
            if (_generationQueue.TryDequeue(out var agentName))
            {
                if (_agents.TryGetValue(agentName, out var agent))
                {
                    await _generationLock.WaitAsync(_coordinatorCts.Token);

                    try
                    {
                        OnAgentGenerationStarted?.Invoke(agentName);
                        _logger.Info($"Agent '{agentName}' started generation");

                        var sw = System.Diagnostics.Stopwatch.StartNew();
                        await agent.GenerateResponseAsync(_coordinatorCts.Token);
                        sw.Stop();

                        OnAgentGenerationCompleted?.Invoke(agentName, sw.Elapsed);
                        _logger.Info($"Agent '{agentName}' completed generation in {sw.Elapsed.TotalSeconds:F2}s");
                    }
                    catch (OperationCanceledException)
                    {
                        _logger.Info($"Agent '{agentName}' generation cancelled");
                    }
                    catch (Exception ex)
                    {
                        _logger.Error($"Agent '{agentName}' generation error: {ex.Message}");
                    }
                    finally
                    {
                        _generationLock.Release();
                    }
                }
            }
            else
            {
                // Очередь пуста, ждём немного
                await Task.Delay(100, _coordinatorCts.Token);
            }
        }
    }

    /// <summary>
    /// Получает количество агентов в очереди генерации.
    /// </summary>
    public int QueueSize => _generationQueue.Count;

    /// <summary>
    /// Получает всех зарегистрированных агентов.
    /// </summary>
    public IEnumerable<string> GetRegisteredAgents()
    {
        return _agents.Keys.ToList();
    }

    /// <summary>
    /// Синхронизирует всех агентов с сетью.
    /// </summary>
    public async Task SyncAllAgentsAsync(int maxMessages = 10, CancellationToken cancellationToken = default)
    {
        var tasks = _agents.Values.Select(agent => 
            agent.SyncWithNetworkAsync(maxMessages, cancellationToken));

        await Task.WhenAll(tasks);
        _logger.Info($"Synced {_agents.Count} agents with network");
    }

    /// <summary>
    /// Запускает генерацию для всех агентов по очереди.
    /// </summary>
    public void RequestGenerationForAll()
    {
        foreach (var agentName in _agents.Keys)
        {
            RequestGeneration(agentName);
        }

        _logger.Info($"Requested generation for all {_agents.Count} agents");
    }

    /// <summary>
    /// Очищает очередь генерации.
    /// </summary>
    public void ClearQueue()
    {
        while (_generationQueue.TryDequeue(out _)) { }
        _logger.Info("Generation queue cleared");
    }
}
