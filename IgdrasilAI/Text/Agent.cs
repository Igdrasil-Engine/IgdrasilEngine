using System.Diagnostics;
using IgdrasilLogging.Engine.Logging;
using IgdrasilEngine.Engine.AI.Text.Commands;
using IgdrasilEngine.Engine.AI.Text.Commands.CommandExecutors;
using IgdrasilEngine.Engine.AI.Text.Conversation;
using IgdrasilEngine.Engine.AI.Text.Events;
using IgdrasilEngine.Engine.AI.Text.Metrics;
using IgdrasilEngine.Engine.AI.Text.Context;

namespace IgdrasilEngine.Engine.AI.Text;

public class Agent<T>(
    ICommandExecutor commandExecutor,
    IEnumerable<ICommand> commands,
    ILanguageModel<T> model,
    IMessageConverter<T> converter,
    IChatHistory history,
    ILogger logger,
    IAgentMetrics? metrics = null,
    IContextManager? contextManager = null,
    int messageContextSize = 10,
    int maxContextTokens = 4096,
    string agentName = "Agent",
    string systemName = "System",
    string systemPrompt = "Ты ИИ, задача которого отвечать на заданные вопросы максимально подробно.\n"
        + "Если ты не знаешь ответа на вопрос, честно скажи об этом.\n"
        + "Отвечай на русском языке.\n"
        + "Используй доступные команды для выполнения действий.\n"
        + "Структура команды: {0}\n"
        + "У каждой команды базово есть подкоманда 'help', которая выводит справку по команде.\n"
        + "Команды: {1}\n"
        + "Результаты:\n {2}"
)
{
    private readonly Dictionary<string, ICommand> _commands = BuildCommandMap(commands);
    private readonly HashSet<string> _enabledCommands = new(BuildCommandMap(commands).Keys);
    private readonly IAgentMetrics _metrics = metrics ?? new DefaultAgentMetrics();
    private readonly IContextManager? _contextManager = contextManager;
    private string _executorData = "";
    private AgentState _state = AgentState.Idle;
    private readonly SemaphoreSlim _stateLock = new(1, 1);

    public AgentState State
    {
        get => _state;
        private set
        {
            var oldState = _state;
            _state = value;
            OnStateChanged?.Invoke(oldState, value);
        }
    }

    public IAgentMetrics Metrics => _metrics;

    public event Action<AgentState, AgentState>? OnStateChanged;
    public event Action<string>? OnGeneratedText;
    public event Action<CommandExecutedEventArgs>? OnCommandExecuted;
    public event Action<AgentErrorEventArgs>? OnError;
    public event Action<string, bool>? OnCommandStateChanged;

    private static Dictionary<string, ICommand> BuildCommandMap(IEnumerable<ICommand> commands)
    {
        var map = new Dictionary<string, ICommand>();
        foreach (var command in commands)
        {
            if (command.Aliases.Count > 0)
                map[command.Aliases[0]] = command;
        }
        return map;
    }

    public void AddMessage(Message message)
    {
        history.AddMessage(message);
        logger.Debug("Message added:\n" + message);
    }

    public void Reset()
    {
        _executorData = "";
        foreach (var command in _commands.Values.Where(m => _enabledCommands.Contains(m.Aliases[0])))
            command.Reset();
        logger.Info("Agent reset completed");
    }

    public void EnableCommand(string commandName)
    {
        if (_commands.ContainsKey(commandName) && _enabledCommands.Add(commandName))
        {
            logger.Info($"Command '{commandName}' enabled");
            OnCommandStateChanged?.Invoke(commandName, true);
        }
    }

    public void DisableCommand(string commandName)
    {
        if (_commands.ContainsKey(commandName) && _enabledCommands.Remove(commandName))
        {
            logger.Info($"Command '{commandName}' disabled");
            OnCommandStateChanged?.Invoke(commandName, false);
        }
    }

    public bool IsCommandEnabled(string commandName) => _enabledCommands.Contains(commandName);

    public IEnumerable<string> GetEnabledCommands() => _enabledCommands.AsEnumerable();

    public IEnumerable<string> GetAllCommands() => _commands.Keys;

    public void Generate() => GenerateAsync().Wait();

    public async Task GenerateAsync(CancellationToken cancellationToken = default)
    {
        await _stateLock.WaitAsync(cancellationToken);

        if (_state != AgentState.Idle)
        {
            _stateLock.Release();
            logger.Warning($"Cannot start generation: agent is in {_state} state");
            return;
        }

        State = AgentState.Generating;
        _stateLock.Release();

        var sw = Stopwatch.StartNew();
        var tokenCount = 0;

        try
        {
            var contextMessages = GetContextMessages(maxContextTokens);

            var commandNames = string.Join(", ", _commands
                .Where(kv => _enabledCommands.Contains(kv.Key))
                .Select(m => m.Value.Aliases[0]));
            var formattedSystemPrompt = string.Format(
                systemPrompt,
                commandExecutor.CommandFormat,
                commandNames,
                _executorData
            );

            var encodedMessages = new List<T>
            {
                converter.Encode(new Message(
                    systemName,
                    formattedSystemPrompt
                ))
            };

            encodedMessages.AddRange(contextMessages.Select(m => converter.Encode(m)));

            var generatedText = "";
            var formattedText = "";
            _executorData = "";

            if (commandExecutor is SimpleCommandExecutor simpleExecutor)
            {
                simpleExecutor.OnCommandExecuted += (commandName, args, result, duration) =>
                {
                    var eventArgs = new CommandExecutedEventArgs(commandName, args, result,
                        _commands.Values.FirstOrDefault(m => m.Aliases.Contains(commandName))?.Data, duration);
                    OnCommandExecuted?.Invoke(eventArgs);
                    _metrics.RecordCommandExecution(commandName, duration, true);
                };
            }

            void OnTokenReceived(T token)
            {
                try
                {
                    var delta = converter.DecodeDelta(token);
                    generatedText += delta;
                    tokenCount++;

                    formattedText += commandExecutor.Process(delta, ref _executorData, _commands);
                    OnGeneratedText?.Invoke(formattedText);
                    logger.Debug($"Generated token: {delta}");
                }
                catch (Exception ex)
                {
                    logger.Error($"Error processing token: {ex.Message}");
                    var errorArgs = new AgentErrorEventArgs(ex, "Token processing", true);
                    OnError?.Invoke(errorArgs);
                    _metrics.RecordError("TokenProcessing", ex.Message);
                }
            }

            try
            {
                model.OnNextToken += OnTokenReceived;

                foreach (var command in _commands.Values.Where(m => _enabledCommands.Contains(m.Aliases[0])))
                    command.Reset();

                await model.StartGenerationAsync(encodedMessages);

                if (cancellationToken.IsCancellationRequested)
                {
                    State = AgentState.Cancelled;
                    _metrics.RecordCancellation();
                    logger.Info("Generation cancelled");
                    return;
                }

                sw.Stop();
                _metrics.RecordGeneration(sw.Elapsed, tokenCount, encodedMessages.Count);

                logger.Debug($"Generation complete. Tokens: {tokenCount}, Time: {sw.Elapsed.TotalSeconds:F2}s, Full text: {generatedText}");

                var agentMessage = new Message(agentName, generatedText);
                AddMessage(agentMessage);

                State = AgentState.Idle;
            }
            finally
            {
                model.OnNextToken -= OnTokenReceived;
            }
        }
        catch (OperationCanceledException)
        {
            State = AgentState.Cancelled;
            _metrics.RecordCancellation();
            logger.Info("Generation cancelled");
        }
        catch (Exception ex)
        {
            State = AgentState.Error;
            _metrics.RecordError("Generation", ex.Message);
            logger.Error($"Generation error: {ex}");

            var errorArgs = new AgentErrorEventArgs(ex, "Generation", false);
            OnError?.Invoke(errorArgs);
        }
    }

    private List<Message> GetContextMessages(int maxTokens)
    {
        var messages = history.GetLastMessages(messageContextSize).ToList();

        // Use context manager if available for accurate token counting
        if (_contextManager != null)
        {
            var truncated = _contextManager.TruncateMessagesAsync(messages).GetAwaiter().GetResult();
            return truncated;
        }

        // Fallback to simple estimation
        var estimatedTokens = 0;
        var result = new List<Message>();

        foreach (var message in messages.OrderByDescending(m => m.Role))
        {
            var messageTokens = message.Content.Length / 4;
            if (estimatedTokens + messageTokens > maxTokens)
                break;

            result.Insert(0, message);
            estimatedTokens += messageTokens;
        }

        return result;
    }

    /// <summary>
    /// Gets the current context manager, if set.
    /// </summary>
    public IContextManager? ContextManager => _contextManager;

    /// <summary>
    /// Counts tokens in a message using the context manager.
    /// Returns estimated count if context manager is not available.
    /// </summary>
    public async Task<int> CountTokensAsync(Message message, CancellationToken cancellationToken = default)
    {
        if (_contextManager != null)
        {
            return await _contextManager.CountTokensAsync(new[] { message }, cancellationToken);
        }

        // Fallback estimation: ~4 chars per token
        return message.Content.Length / 4;
    }

    /// <summary>
    /// Counts tokens in multiple messages using the context manager.
    /// Returns estimated count if context manager is not available.
    /// </summary>
    public async Task<int> CountTokensAsync(IEnumerable<Message> messages, CancellationToken cancellationToken = default)
    {
        if (_contextManager != null)
        {
            return await _contextManager.CountTokensAsync(messages, cancellationToken);
        }

        // Fallback estimation
        return messages.Sum(m => m.Content.Length / 4);
    }

    /// <summary>
    /// Gets available tokens for generation based on current context.
    /// </summary>
    public async Task<int> GetAvailableGenerationTokensAsync(CancellationToken cancellationToken = default)
    {
        if (_contextManager != null)
        {
            var currentMessages = history.GetLastMessages(messageContextSize);
            return await _contextManager.GetAvailableGenerationTokensAsync(currentMessages, cancellationToken);
        }

        // Fallback: assume half of max context is available
        return maxContextTokens / 2;
    }
}