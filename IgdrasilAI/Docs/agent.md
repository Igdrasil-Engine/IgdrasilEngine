---
title: IgdrasilAI Agent System
description: Agent<T>, builder, события и метрики
category: Modules
tags: [AI, Agent, Builder]
---

# Agent

Командный агент с состояниями, событиями и метриками.

## Компоненты

- `Agent<T>` — основной агент
- `AgentBuilder<T>` — fluent builder
- `SystemPrompts` — пресеты (Assistant, Coder, Creative, Researcher, Teacher)
- `DefaultAgentMetrics`

## Пример

```csharp
var agent = new AgentBuilder<string>()
    .WithModel(model)
    .WithConverter(converter)
    .WithHistory(history)
    .WithLogger(logger)
    .WithSimpleCommandExecutor()
    .WithAssistantPrompt()
    .Build();

agent.AddMessage(Message.User("Привет"));
await agent.GenerateAsync();
```
