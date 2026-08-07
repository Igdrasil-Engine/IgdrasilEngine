# IgdrasilAI - Управление контекстом и удалённые модели

## Обзор

Расширенная система управления контекстом для агентов и интеграция с популярными удалёнными API (OpenAI, Anthropic, Ollama).

## Управление контекстом

### IContextManager

Интерфейс для управления контекстом разговора с учётом ограничений по токенам:

```csharp
using IgdrasilEngine.Engine.AI.Text.Context;
using IgdrasilEngine.Engine.AI.Text.Tokenizers;

// Создание контекст-менеджера с токенизатором
var tokenizer = new TikTokenTokenizer(TikTokenTokenizer.ForModel("gpt-3.5-turbo"));
var contextManager = new DefaultContextManager(
    tokenizer,
    maxContextTokens: 4096,      // Общий лимит токенов
    maxGenerationTokens: 512     // Резерв для генерации
);

// Подсчёт токенов в сообщениях
var messages = new[] 
{
    Message.System("Ты полезный ассистент."),
    Message.User("Привет, как дела?"),
    Message.Assistant("Отлично! Чем могу помочь?")
};

var tokenCount = await contextManager.CountTokensAsync(messages);

// Усечение до лимита (сохраняет системные сообщения)
var truncated = await contextManager.TruncateMessagesAsync(messages);

// Проверка, влезет ли новое сообщение
var newMessage = Message.User("Расскажи про C#");
var canFit = await contextManager.CanFitMessageAsync(messages, newMessage);

// Доступные токены для генерации
var available = await contextManager.GetAvailableGenerationTokensAsync(messages);
```

### Стратегии управления контекстом

#### KeepRecentStrategy (по умолчанию)
Сохраняет самые свежие сообщения, системные сообщения всегда остаются:

```csharp
var strategy = new KeepRecentStrategy();
```

#### SlidingWindowStrategy
Сохраняет первые N и последние M сообщений:

```csharp
var strategy = new SlidingWindowStrategy(
    keepFirstCount: 3,   // Первые 3 сообщения
    keepLastCount: 10    // Последние 10 сообщений
);
```

#### Использование с AdvancedContextManager

```csharp
var contextManager = new AdvancedContextManager(
    tokenizer,
    new SlidingWindowStrategy(3, 10),
    maxContextTokens: 4096,
    maxGenerationTokens: 512
);

// Усечение со стратегией
var truncated = await contextManager.TruncateMessagesWithStrategyAsync(messages);
```

### Интеграция с агентом

```csharp
using IgdrasilEngine.Engine.AI.Text.Builder;

var tokenizer = new TikTokenTokenizer(TikTokenTokenizer.ForModel("gpt-3.5-turbo"));

var agent = new AgentBuilder<string>()
    .WithModel(model)
    .WithConverter(converter)
    .WithHistory(history)
    .WithLogger(logger)
    .WithSimpleCommandExecutor()
    // Добавляем контекст-менеджер
    .WithDefaultContextManager(tokenizer, maxContextTokens: 4096, maxGenerationTokens: 512)
    .Build();

// Или с продвинутой стратегией
var agent = new AgentBuilder<string>()
    // ... другие настройки ...
    .WithAdvancedContextManager(
        tokenizer, 
        new SlidingWindowStrategy(3, 10),
        maxContextTokens: 4096,
        maxGenerationTokens: 512
    )
    .Build();

// Использование методов контекста в агенте
var tokenCount = await agent.CountTokensAsync(message);
var available = await agent.GetAvailableGenerationTokensAsync();
```

## Удалённые модели

### OpenAI (GPT-3.5, GPT-4)

```csharp
using IgdrasilEngine.Engine.AI.Text.Conversation.RemoteModels;

// Создание клиента OpenAI
var model = new OpenAIModel(
    apiKey: "sk-...",
    model: "gpt-3.5-turbo"  // или "gpt-4", "gpt-4-turbo"
);

// Подписка на токены (потоковая генерация)
model.OnNextToken += token => Console.Write(token);

// Генерация
var messages = new[] 
{
    "System: Ты полезный ассистент.",
    "User: Привет!",
    "Assistant: Здравствуй! Чем могу помочь?",
    "User: Расскажи про C#"
};

var response = await model.GenerateAsync(messages, maxTokens: 512);
Console.WriteLine(response);

// Или через StartGenerationAsync (реализует ILanguageModel<string>)
await model.StartGenerationAsync(messages);
```

#### Использование с агентом

```csharp
var model = new OpenAIModel("sk-...", "gpt-3.5-turbo");
var converter = new StringMessageConverter();
var history = new SimpleChatHistory();
var logger = new ConsoleLogger();

var agent = new AgentBuilder<string>()
    .WithModel(model)
    .WithConverter(converter)
    .WithHistory(history)
    .WithLogger(logger)
    .WithSimpleCommandExecutor()
    .WithDefaultContextManager(
        new TikTokenTokenizer(TikTokenTokenizer.ForModel("gpt-3.5-turbo")),
        maxContextTokens: 4096
    )
    .Build();

agent.AddMessage(Message.User("Привет!"));
await agent.GenerateAsync();
```

### Anthropic (Claude)

```csharp
using IgdrasilEngine.Engine.AI.Text.Conversation.RemoteModels;

// Создание клиента Anthropic
var model = new AnthropicModel(
    apiKey: "sk-ant-...",
    model: "claude-3-sonnet-20240229"  // или "claude-3-opus-20240229"
);

model.OnNextToken += token => Console.Write(token);

var messages = new[] 
{
    "User: Привет, Claude!",
    "Assistant: Здравствуйте! Рад помочь.",
    "User: Расскажи про .NET"
};

var response = await model.GenerateAsync(messages, maxTokens: 512);
```

#### Доступные модели Claude
- `claude-3-opus-20240229` - самая мощная модель
- `claude-3-sonnet-20240229` - баланс скорости и качества
- `claude-3-haiku-20240307` - быстрая и дешёвая

### Ollama (локальный сервер)

```csharp
using IgdrasilEngine.Engine.AI.Text.Conversation.RemoteModels;

// Подключение к локальному Ollama (по умолчанию localhost:11434)
var model = new OllamaModel(
    model: "llama2",              // или "mistral", "codellama"
    baseUrl: "http://localhost:11434"
);

model.OnNextToken += token => Console.Write(token);

var response = await model.GenerateAsync(messages, maxTokens: 512);

// Список доступных моделей
var models = await model.ListModelsAsync();
foreach (var m in models)
{
    Console.WriteLine($"- {m}");
}

// Скачать модель (если не установлена)
await model.PullModelAsync("llama2");
```

#### Популярные модели Ollama
- `llama2` - LLaMA 2 от Meta
- `mistral` - Mistral 7B
- `codellama` - Code LLaMA (для кода)
- `neural-chat` - Intel Neural Chat
- `vicuna` - Vicuna 7B/13B

## Полный пример с контекстом и удалённой моделью

```csharp
using IgdrasilEngine.Engine.AI.Text;
using IgdrasilEngine.Engine.AI.Text.Builder;
using IgdrasilEngine.Engine.AI.Text.Context;
using IgdrasilEngine.Engine.AI.Text.Conversation;
using IgdrasilEngine.Engine.AI.Text.Conversation.RemoteModels;
using IgdrasilEngine.Engine.AI.Text.Conversation.MessageConverters;
using IgdrasilEngine.Engine.AI.Text.Commands;
using IgdrasilEngine.Engine.AI.Neural.Text.Tokenizers;
using IgdrasilLogging.Engine.Logging;

// 1. Настройка удалённой модели
var model = new OpenAIModel(
    apiKey: Environment.GetEnvironmentVariable("OPENAI_API_KEY")!,
    model: "gpt-3.5-turbo"
);

// 2. Создание токенизатора для подсчёта токенов
var tokenizer = new TikTokenTokenizer(TikTokenTokenizer.ForModel("gpt-3.5-turbo"));

// 3. Конфигурация агента
var agent = new AgentBuilder<string>()
    .WithModel(model)
    .WithConverter(new StringMessageConverter())
    .WithHistory(new SimpleChatHistory())
    .WithLogger(new ConsoleLogger())
    .WithSimpleCommandExecutor("{", "}")
    .WithDefaultContextManager(tokenizer, maxContextTokens: 4096, maxGenerationTokens: 512)
    .AddCommand(new ThinkCommand())  // Команда для размышлений
    .WithAssistantPrompt()           // Системный промпт ассистента
    .WithNames("GPT", "System")
    .Build();

// 4. Использование
agent.AddMessage(Message.User("Привет! Как изучать C#?"));

// Подписываемся на вывод
agent.OnGeneratedText += text => Console.Write(text);

// Проверяем доступные токены
var available = await agent.GetAvailableGenerationTokensAsync();
Console.WriteLine($"Доступно токенов: {available}");

// Генерация ответа
await agent.GenerateAsync();

// Добавляем ещё сообщение
agent.AddMessage(Message.User("А что насчёт async/await?"));
await agent.GenerateAsync();
```

## Продвинутые сценарии

### Кастомная стратегия контекста

```csharp
public class ImportanceBasedStrategy : IContextStrategy
{
    public async Task<List<Message>> ApplyAsync(
        List<Message> messages, 
        int currentTokens, 
        int maxTokens, 
        IContextManager contextManager,
        CancellationToken cancellationToken = default)
    {
        // Ваша логика: оценить важность сообщений
        // и оставить самые важные
        
        var importantMessages = messages
            .Where(m => m.Content.Contains("важно") || m.Role == "system")
            .ToList();
            
        // Проверить, что влезает в лимит
        var tokens = await contextManager.CountTokensAsync(importantMessages, cancellationToken);
        if (tokens <= maxTokens)
            return importantMessages;
            
        // Иначе усечь стандартным способом
        return await contextManager.TruncateMessagesAsync(importantMessages, cancellationToken);
    }
}

// Использование
var contextManager = new AdvancedContextManager(
    tokenizer,
    new ImportanceBasedStrategy(),
    maxContextTokens: 4096
);
```

### Гибридная модель (локальная + удалённая)

```csharp
// Быстрые запросы через Ollama (локально)
var localModel = new OllamaModel("mistral");

// Сложные запросы через OpenAI
var remoteModel = new OpenAIModel(apiKey, "gpt-4");

// Выбор модели в зависимости от задачи
ILanguageModel<string> selectedModel = 
    taskComplexity > 7 ? remoteModel : localModel;

var agent = new AgentBuilder<string>()
    .WithModel(selectedModel)
    // ... остальные настройки ...
    .Build();
```

## Заметки

1. **Токенизация**: TikTokenTokenizer подходит для OpenAI моделей. Для других используйте соответствующие токенизаторы.
2. **Лимиты**: Учитывайте лимиты API (tokens per minute) для удалённых моделей.
3. **Стоимость**: OpenAI и Anthropic - платные. Ollama - бесплатный (локальный).
4. **Производительность**: Локальные модели (Ollama) быстрее на малых объёмах, удалённые - качественнее.
5. **Контекст**: Всегда используйте IContextManager для точного подсчёта токенов и избежания превышения лимитов.
