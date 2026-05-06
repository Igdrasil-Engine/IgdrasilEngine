# IgdrasilAI - Мультиагентная сеть

## Обзор

Мультиагентная, мультипользовательская сеть для координации множества именованных агентов, общающихся с пользователями. Использует `MessagePool` и `SharedChatHistory` для синхронизации с thread-safe доступом.

## Основные компоненты

### 1. IMessageFilter - Фильтрация сообщений

Интерфейс для фильтрации сообщений по различным критериям:

```csharp
using IgdrasilEngine.Engine.AI.Text.Network;
using IgdrasilEngine.Engine.AI.Text.Conversation;

// Простой фильтр - пропускает всё
var passThrough = new PassThroughFilter();

// Фильтр по имени отправителя
var nameFilter = new NameFilter(new[] { "User1", "User2" }, checkSender: true);

// Фильтр по содержимому (ключевые слова)
var contentFilter = new ContentFilter(new[] { "код", "программа", "C#" }, requireAll: false);

// Фильтр по задаче (из контекста)
var taskFilter = new TaskFilter(new[] { "coding", "debugging" });

// Фильтр по дальности (из контекста)
var distanceFilter = new DistanceFilter(maxDistance: 100);

// Композитный фильтр (AND)
var compositeFilter = new CompositeFilter(new IMessageFilter[]
{
    nameFilter,
    contentFilter
}, requireAll: true);

// Кастомный фильтр
var customFilter = new CustomFilter((message, agentName, context) =>
{
    return message.Content.Length < 500 && agentName.StartsWith("Agent");
});
```

### 2. AgentNetwork - Мультиагентная сеть

Центральный компонент для координации агентов и пользователей:

```csharp
using IgdrasilEngine.Engine.AI.Text.Network;
using IgdrasilEngine.Engine.AI.Text.Conversation;

// Создание сети
var messagePool = new MessagePool();
var network = new AgentNetwork(messagePool);

// Регистрация агентов с фильтрами
network.RegisterAgent("CodeAgent", new ContentFilter(new[] { "код", "программа" }));
network.RegisterAgent("DebugAgent", new ContentFilter(new[] { "ошибка", "баг" }));
network.RegisterAgent("GeneralAgent", new PassThroughFilter());

// Регистрация пользователей
network.RegisterUser("Alice");
network.RegisterUser("Bob");

// Broadcast сообщения (всем агентам с фильтрацией)
var message = Message.User("Привет! Помогите с кодом на C#");
await network.BroadcastMessageAsync("Alice", message, new Dictionary<string, object>
{
    ["task"] = "coding",
    ["distance"] = 50
});

// Отправка конкретному агенту
await network.SendMessageToAgentAsync("Alice", "CodeAgent", 
    Message.User("Напиши функцию сортировки"));

// Получение сообщений для агента
var messages = await network.GetMessagesForAgentAsync("CodeAgent", maxMessages: 10);

// События
network.OnMessageBroadcast += (sender, args) =>
{
    Console.WriteLine($"Broadcast от {args.SenderName}: {args.Message.Content}");
};

network.OnDirectMessage += (sender, args) =>
{
    Console.WriteLine($"Direct от {args.SenderName}: {args.Message.Content}");
};
```

### 3. NetworkAgent - Агент в сети

Обёртка над `Agent<T>` для автоматической синхронизации:

```csharp
using IgdrasilEngine.Engine.AI.Text.Builder;
using IgdrasilEngine.Engine.AI.Text.Network;
using IgdrasilLogging.Engine.Logging;

// Создание базового агента
var agent = new AgentBuilder<string>()
    .WithModel(model)
    .WithConverter(converter)
    .WithHistory(history)
    .WithLogger(logger)
    .WithSimpleCommandExecutor()
    .WithAssistantPrompt()
    .Build();

// Оборачиваем в NetworkAgent
var networkAgent = new NetworkAgent<string>(
    agent,
    network,
    agentName: "CodeAgent",
    logger: logger,
    context: new Dictionary<string, object> { ["specialization"] = "coding" }
);

// Отправка пользовательского сообщения
await networkAgent.SendUserMessageAsync("Alice", "Напиши Hello World на C#");

// Генерация ответа
await networkAgent.GenerateResponseAsync();

// Синхронизация с сетью (получить новые сообщения)
await networkAgent.SyncWithNetworkAsync(maxMessages: 20);

// Отправка другому агенту
await networkAgent.SendMessageToAgentAsync("DebugAgent", "Проверь этот код");

// События делегируются из внутреннего Agent
networkAgent.OnGeneratedText += text => Console.Write(text);
```

### 4. NetworkCoordinator - Координация очереди

Управляет очередью генерации (только один агент генерирует в момент времени):

```csharp
using IgdrasilEngine.Engine.AI.Text.Network;

// Создание координатора
var coordinator = new NetworkCoordinator(network, logger);

// Регистрация агентов
coordinator.RegisterAgent(codeAgent);
coordinator.RegisterAgent(debugAgent);
coordinator.RegisterAgent(generalAgent);

// События
coordinator.OnAgentGenerationStarted += agentName =>
    Console.WriteLine($"{agentName} начал генерацию");

coordinator.OnAgentGenerationCompleted += (agentName, duration) =>
    Console.WriteLine($"{agentName} завершил генерацию за {duration.TotalSeconds:F2}s");

// Запуск координатора (в фоне обрабатывает очередь)
coordinator.Start();

// Запрос генерации для агента
coordinator.RequestGeneration("CodeAgent");

// Или для всех агентов
coordinator.RequestGenerationForAll();

// Синхронизация всех агентов с сетью
await coordinator.SyncAllAgentsAsync(maxMessages: 10);

// Остановка
await coordinator.StopAsync();
```

## Полный пример использования

```csharp
using IgdrasilEngine.Engine.AI.Text;
using IgdrasilEngine.Engine.AI.Text.Builder;
using IgdrasilEngine.Engine.AI.Text.Network;
using IgdrasilEngine.Engine.AI.Text.Conversation;
using IgdrasilEngine.Engine.AI.Text.Conversation.RemoteModels;
using IgdrasilEngine.Engine.AI.Text.Conversation.MessageConverters;
using IgdrasilLogging.Engine.Logging;

// 1. Создание сети
var messagePool = new MessagePool();
var network = new AgentNetwork(messagePool);
var logger = new ConsoleLogger();

// 2. Создание моделей
var openAIModel = new OpenAIModel(apiKey, "gpt-3.5-turbo");
var ollamaModel = new OllamaModel("llama2");

// 3. Создание агентов
var codeAgentBase = new AgentBuilder<string>()
    .WithModel(openAIModel)
    .WithConverter(new StringMessageConverter())
    .WithHistory(new SimpleChatHistory())
    .WithLogger(logger)
    .WithSimpleCommandExecutor()
    .WithCoderPrompt()
    .WithNames("CodeAgent", "System")
    .Build();

var debugAgentBase = new AgentBuilder<string>()
    .WithModel(openAIModel)
    .WithConverter(new StringMessageConverter())
    .WithHistory(new SimpleChatHistory())
    .WithLogger(logger)
    .WithSimpleCommandExecutor()
    .WithCustomPrompt("Отладчик", "Находишь и исправляешь ошибки в коде", 
        "Анализируй код внимательно. Объясняй причины ошибок.")
    .WithNames("DebugAgent", "System")
    .Build();

var generalAgentBase = new AgentBuilder<string>()
    .WithModel(ollamaModel) // Локальная модель для общих задач
    .WithConverter(new StringMessageConverter())
    .WithHistory(new SimpleChatHistory())
    .WithLogger(logger)
    .WithSimpleCommandExecutor()
    .WithAssistantPrompt()
    .WithNames("GeneralAgent", "System")
    .Build();

// 4. Оборачиваем в NetworkAgent с фильтрами
network.RegisterAgent("CodeAgent", new ContentFilter(new[] { "код", "функция", "класс" }));
var codeAgent = new NetworkAgent<string>(codeAgentBase, network, "CodeAgent", logger);

network.RegisterAgent("DebugAgent", new ContentFilter(new[] { "ошибка", "баг", "исправить" }));
var debugAgent = new NetworkAgent<string>(debugAgentBase, network, "DebugAgent", logger);

network.RegisterAgent("GeneralAgent", new PassThroughFilter());
var generalAgent = new NetworkAgent<string>(generalAgentBase, network, "GeneralAgent", logger);

// 5. Создание координатора
var coordinator = new NetworkCoordinator(network, logger);
coordinator.RegisterAgent(codeAgent);
coordinator.RegisterAgent(debugAgent);
coordinator.RegisterAgent(generalAgent);

coordinator.OnAgentGenerationStarted += name => 
    Console.WriteLine($"\n[COORDINATOR] {name} начал генерацию...\n");
coordinator.OnAgentGenerationCompleted += (name, duration) => 
    Console.WriteLine($"\n[COORDINATOR] {name} завершил за {duration.TotalSeconds:F2}s\n");

coordinator.Start();

// 6. Регистрация пользователей
network.RegisterUser("Alice");
network.RegisterUser("Bob");

// 7. Симуляция взаимодействия
Console.WriteLine("=== Мультиагентная сеть запущена ===\n");

// Alice просит код
await codeAgent.SendUserMessageAsync("Alice", "Напиши функцию для проверки палиндрома на C#");
coordinator.RequestGeneration("CodeAgent");

await Task.Delay(3000); // Ждём генерацию

// Bob просит дебаг
await debugAgent.SendUserMessageAsync("Bob", "Почему мой код выдаёт NullReferenceException?");
coordinator.RequestGeneration("DebugAgent");

await Task.Delay(3000);

// Alice общается с GeneralAgent
await generalAgent.SendUserMessageAsync("Alice", "Привет! Как дела?");
coordinator.RequestGeneration("GeneralAgent");

await Task.Delay(2000);

// Broadcast сообщение (получат все агенты)
await network.BroadcastMessageAsync("Alice", 
    Message.User("Кто-нибудь может помочь с алгоритмами?"),
    new Dictionary<string, object>
    {
        ["task"] = "algorithms",
        ["priority"] = "high"
    });

// Все агенты получат, но среагируют только те, у кого подходит фильтр
coordinator.RequestGenerationForAll();

// 8. Синхронизация и статистика
await Task.Delay(5000);
await coordinator.SyncAllAgentsAsync();

Console.WriteLine($"\n=== Статистика ===");
Console.WriteLine($"Агентов в сети: {network.GetRegisteredAgents().Count()}");
Console.WriteLine($"Пользователей: {network.GetRegisteredUsers().Count()}");
Console.WriteLine($"Всего сообщений в пуле: {network.TotalMessageCount}");
Console.WriteLine($"Очередь генерации: {coordinator.QueueSize}");

// 9. Остановка
await coordinator.StopAsync();
Console.WriteLine("\n=== Сеть остановлена ===");
```

## Продвинутые сценарии

### Динамическая маршрутизация

```csharp
// Агент-роутер с кастомным фильтром
var routerFilter = new CustomFilter((message, agentName, context) =>
{
    // Интеллектуальная маршрутизация по содержимому
    if (message.Content.Contains("код") || message.Content.Contains("функция"))
        return agentName == "CodeAgent";
    
    if (message.Content.Contains("ошибка") || message.Content.Contains("баг"))
        return agentName == "DebugAgent";
    
    return agentName == "GeneralAgent"; // Остальное - общему агенту
});

network.RegisterAgent("Router", routerFilter);
```

### Фильтрация по времени

```csharp
var timeFilter = new CustomFilter((message, agentName, context) =>
{
    if (context == null || !context.TryGetValue("timestamp", out var tsObj))
        return true;
    
    if (tsObj is DateTime timestamp)
    {
        // Агент получает только сообщения за последние 5 минут
        return (DateTime.Now - timestamp).TotalMinutes <= 5;
    }
    
    return true;
});
```

### Специализированные агенты с приоритетами

```csharp
// Агент для срочных задач
var urgentFilter = new CompositeFilter(new IMessageFilter[]
{
    new ContentFilter(new[] { "срочно", "важно", "критично" }),
    new CustomFilter((msg, agent, ctx) => 
        ctx?.TryGetValue("priority", out var p) == true && 
        p.ToString() == "high")
}, requireAll: false);

network.RegisterAgent("UrgentAgent", urgentFilter);
```

### Групповая работа агентов

```csharp
// Команда агентов для разных этапов задачи
var plannerFilter = new TaskFilter(new[] { "planning" });
var implementerFilter = new TaskFilter(new[] { "implementation" });
var reviewerFilter = new TaskFilter(new[] { "review" });

network.RegisterAgent("PlannerAgent", plannerFilter);
network.RegisterAgent("ImplementerAgent", implementerFilter);
network.RegisterAgent("ReviewerAgent", reviewerFilter);

// Последовательная обработка
await network.BroadcastMessageAsync("User", 
    Message.User("Разработайте систему аутентификации"),
    new Dictionary<string, object> { ["task"] = "planning" });

coordinator.RequestGeneration("PlannerAgent");
await Task.Delay(5000);

// После планирования - реализация
await network.BroadcastMessageAsync("PlannerAgent",
    Message.Assistant("План готов: ..."),
    new Dictionary<string, object> { ["task"] = "implementation" });

coordinator.RequestGeneration("ImplementerAgent");
```

## Thread Safety

- `AgentNetwork` использует `SemaphoreSlim` для синхронизации записи в историю
- Только один поток может писать в `MessagePool` одновременно
- `NetworkCoordinator` гарантирует последовательную генерацию
- `ConcurrentDictionary` для потокобезопасного хранения агентов

## Лучшие практики

1. **Фильтры**: Используйте специфичные фильтры для каждого агента, чтобы минимизировать нерелевантные сообщения
2. **Контекст**: Передавайте метаданные через `context` (задача, приоритет, отправитель)
3. **Координация**: Всегда используйте `NetworkCoordinator` для управления очередью генерации
4. **Синхронизация**: Периодически вызывайте `SyncAllAgentsAsync()` для обновления состояния
5. **Очистка**: Используйте `ClearAll()` для сброса сети между сессиями

## Производительность

- `MessagePool` - O(1) для добавления, O(1) для доступа по индексу
- `SharedChatHistory` - O(1) для добавления индекса, O(n) для получения последних N сообщений
- Фильтрация - O(agents * filters) на каждое сообщение
- Координатор - очередь FIFO, обработка последовательная
