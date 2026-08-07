---
title: IgdrasilAI Remote Models
description: OpenAI, Anthropic, Ollama
category: Modules
tags: [AI, OpenAI, Anthropic, Ollama]
---

# Remote Models

Удалённые LLM клиенты для OpenAI, Anthropic и Ollama.

## Компоненты

- `OpenAIModel`
- `AnthropicModel`
- `OllamaModel`

## Пример

```csharp
var model = new OpenAIModel(apiKey, "gpt-3.5-turbo");
model.OnNextToken += token => Console.Write(token);
await model.GenerateAsync(messages, maxTokens: 512);
```
