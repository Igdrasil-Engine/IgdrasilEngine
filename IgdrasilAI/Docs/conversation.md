---
title: IgdrasilAI Conversation Layer
description: Сообщения, история чата, конверторы
category: Modules
tags: [AI, Conversation, Messages]
---

# Conversation

Слой диалога: `Message`, истории чата, конверторы форматов.

## Компоненты

- `Message` — record (Role, Content)
- `IChatHistory`, `SimpleChatHistory`, `SharedChatHistory`
- `MessagePool` — общий пул сообщений
- `IMessageConverter<T>` и форматы: String, ChatML, Instruct, Alpaca, Llama2

## Пример

```csharp
var history = new SimpleChatHistory();
history.AddMessage(Message.User("Привет"));

var converter = new StringMessageConverter();
var encoded = converter.Encode(Message.User("Привет"));
```
