using IgdrasilEngine.Engine.AI.Neural.Text;
using IgdrasilLogging.Engine.Logging;
using IgdrasilEngine.Engine.AI.Text.Commands;
using IgdrasilEngine.Engine.AI.Text.Commands.CommandExecutors;
using IgdrasilEngine.Engine.AI.Text.Conversation;
using IgdrasilEngine.Engine.AI.Text.Metrics;
using IgdrasilEngine.Engine.AI.Text.Context;

namespace IgdrasilEngine.Engine.AI.Text.Builder;

public class AgentBuilder<T>
{
    private ICommandExecutor? _commandExecutor;
    private readonly List<ICommand> _commands = new();
    private ILanguageModel<T>? _model;
    private IMessageConverter<T>? _converter;
    private IChatHistory? _history;
    private ILogger? _logger;
    private IAgentMetrics? _metrics;
    private IContextManager? _contextManager;
    private int _messageContextSize = 10;
    private int _maxContextTokens = 4096;
    private string _agentName = "Agent";
    private string _systemName = "System";
    private string _systemPrompt = SystemPrompts.Assistant;

    public AgentBuilder<T> WithCommandExecutor(ICommandExecutor executor)
    {
        _commandExecutor = executor;
        return this;
    }

    public AgentBuilder<T> WithSimpleCommandExecutor(string commandOpen = "{", string commandClose = "}")
    {
        _commandExecutor = new SimpleCommandExecutor(commandOpen, commandClose);
        return this;
    }

    public AgentBuilder<T> AddCommand(ICommand command)
    {
        _commands.Add(command);
        return this;
    }

    public AgentBuilder<T> AddCommands(params ICommand[] commands)
    {
        _commands.AddRange(commands);
        return this;
    }

    public AgentBuilder<T> WithModel(ILanguageModel<T> model)
    {
        _model = model;
        return this;
    }

    public AgentBuilder<T> WithConverter(IMessageConverter<T> converter)
    {
        _converter = converter;
        return this;
    }

    public AgentBuilder<T> WithHistory(IChatHistory history)
    {
        _history = history;
        return this;
    }

    public AgentBuilder<T> WithLogger(ILogger logger)
    {
        _logger = logger;
        return this;
    }

    public AgentBuilder<T> WithMetrics(IAgentMetrics metrics)
    {
        _metrics = metrics;
        return this;
    }

    public AgentBuilder<T> WithDefaultMetrics()
    {
        _metrics = new DefaultAgentMetrics();
        return this;
    }

    public AgentBuilder<T> WithContextManager(IContextManager contextManager)
    {
        _contextManager = contextManager;
        return this;
    }

    public AgentBuilder<T> WithDefaultContextManager(ITokenizer tokenizer, int maxContextTokens = 4096, int maxGenerationTokens = 512)
    {
        _contextManager = new DefaultContextManager(tokenizer, maxContextTokens, maxGenerationTokens);
        return this;
    }

    public AgentBuilder<T> WithAdvancedContextManager(ITokenizer tokenizer, IContextStrategy strategy, int maxContextTokens = 4096, int maxGenerationTokens = 512)
    {
        _contextManager = new AdvancedContextManager(tokenizer, strategy, maxContextTokens, maxGenerationTokens);
        return this;
    }

    public AgentBuilder<T> WithContextSize(int messageCount, int maxTokens = 4096)
    {
        _messageContextSize = messageCount;
        _maxContextTokens = maxTokens;
        return this;
    }

    public AgentBuilder<T> WithNames(string agentName, string systemName = "System")
    {
        _agentName = agentName;
        _systemName = systemName;
        return this;
    }

    public AgentBuilder<T> WithSystemPrompt(string prompt)
    {
        _systemPrompt = prompt;
        return this;
    }

    public AgentBuilder<T> WithAssistantPrompt()
    {
        _systemPrompt = SystemPrompts.Assistant;
        return this;
    }

    public AgentBuilder<T> WithCoderPrompt()
    {
        _systemPrompt = SystemPrompts.Coder;
        return this;
    }

    public AgentBuilder<T> WithCreativePrompt()
    {
        _systemPrompt = SystemPrompts.Creative;
        return this;
    }

    public AgentBuilder<T> WithResearcherPrompt()
    {
        _systemPrompt = SystemPrompts.Researcher;
        return this;
    }

    public AgentBuilder<T> WithTeacherPrompt()
    {
        _systemPrompt = SystemPrompts.Teacher;
        return this;
    }

    public AgentBuilder<T> WithCustomPrompt(string role, string behavior, string specialInstructions = "")
    {
        _systemPrompt = SystemPrompts.Custom(role, behavior, specialInstructions);
        return this;
    }

    public Agent<T> Build()
    {
        if (_commandExecutor == null)
            throw new InvalidOperationException("CommandExecutor is required. Use WithCommandExecutor() or WithSimpleCommandExecutor()");

        if (_model == null)
            throw new InvalidOperationException("Language model is required. Use WithModel()");

        if (_converter == null)
            throw new InvalidOperationException("Message converter is required. Use WithConverter()");

        if (_history == null)
            throw new InvalidOperationException("Chat history is required. Use WithHistory()");

        if (_logger == null)
            throw new InvalidOperationException("Logger is required. Use WithLogger()");

        return new Agent<T>(
            _commandExecutor,
            _commands,
            _model,
            _converter,
            _history,
            _logger,
            _metrics,
            _contextManager,
            _messageContextSize,
            _maxContextTokens,
            _agentName,
            _systemName,
            _systemPrompt
        );
    }
}