---
title: IgdrasilAI Context Management
description: Управление контекстом и токенами
category: Modules
tags: [AI, Context, Tokens]
---

# Context

Система управления контекстом диалога с лимитами по токенам.

## Компоненты

- `IContextManager`
- `DefaultContextManager`
- `KeepRecentStrategy`, `SlidingWindowStrategy`, `AdvancedContextManager`

## Пример

```csharp
var manager = new DefaultContextManager(tokenizer, maxContextTokens: 4096, maxGenerationTokens: 512);
var truncated = await manager.TruncateMessagesAsync(messages);
```
