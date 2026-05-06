---
title: IgdrasilAI Multi-Agent Network
description: Мультиагентная, мультипользовательская сеть
category: Modules
tags: [AI, Network, Agents]
---

# Network

Мультиагентная сеть с фильтрацией сообщений и очередью генерации.

## Компоненты

- `IMessageFilter` + реализации
- `AgentNetwork`
- `NetworkAgent<T>`
- `NetworkCoordinator`

## Пример

```csharp
var network = new AgentNetwork();
network.RegisterAgent("CodeAgent", new ContentFilter(new[] { "код" }));

var coordinator = new NetworkCoordinator(network, logger);
coordinator.Start();
```
