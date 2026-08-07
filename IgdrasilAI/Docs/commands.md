---
title: IgdrasilAI Commands
description: Командная система для агентов
category: Modules
tags: [AI, Commands, Agent]
---

# Commands

Командная система (бывшие modules из SmartAgents).

## Компоненты

- `ICommand`
- `ExecuteCommand`, `MemoryCommand`, `ThinkCommand`
- `ICommandExecutor`, `SimpleCommandExecutor`

## Пример

```csharp
var executor = new SimpleCommandExecutor("{", "}");
var commands = new ICommand[]
{
    new ExecuteCommand(),
    new MemoryCommand(),
    new ThinkCommand()
};
```
