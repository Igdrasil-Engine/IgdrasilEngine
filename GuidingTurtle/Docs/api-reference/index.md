---
title: Справочник API
order: 6
---


Основные классы и интерфейсы GuidingTurtle.

## Ядро

### DocumentationPipeline

Главный оркестратор генерации документации.

```csharp
public class DocumentationPipeline
{
    public async Task<GenerationResult> GenerateAsync(GeneratorConfig config)
}
```

**Использование:**

```csharp
var config = new GeneratorConfig { /* ... */ };
var pipeline = new DocumentationPipeline(config);
var result = await pipeline.GenerateAsync();
```

## Анализ кода

### ProjectConverter

Анализирует исходный код C# используя Roslyn.

```csharp
public class ProjectConverter
{
    public async Task<ContentTree> ConvertAsync()
}
```

**Функции:**
- Парсинг C# файлов
- Извлечение типов и членов
- Чтение XML комментариев

### Models

Модели для представления кода:

- `CodeItem` — класс, метод, свойство
- `CodeItemType` — enum типов элементов
- `CodeLocation` — расположение в исходном коде
- `Summary` — XML комментарий

## Загрузка контента

### MarkdownLoader

Загружает Markdown файлы и построение иерархии.

```csharp
public class MarkdownLoader
{
    public ContentTree Load(string path)
}
```

**Особенность:** Структура папок = структура документации

### ContentTree

Иерархическая структура:

```csharp
public class ContentTree
{
    public string Name { get; set; }
    public string? Content { get; set; }
    public Dictionary<string, ContentTree> Children { get; set; }
}
```

## Обработка

### DocumentationLinker

Связывание документации и API кода.

```csharp
public class DocumentationLinker
{
    public void LinkDocumentation()
}
```

## Навигация и поиск

### NavigationService

Построение навигационного дерева.

```csharp
public class NavigationService
{
    public Navigation BuildNavigation()
}
```

**Возвращает:** `Navigation` объект с иерархией.

### Navigation & NavigationNode

```csharp
public class Navigation
{
    public NavigationNode Root { get; set; }
}

public class NavigationNode
{
    public string Id { get; set; }
    public string Title { get; set; }
    public string? Href { get; set; }
    public List<NavigationNode> Children { get; set; }
}
```

### SearchIndexBuilder

Генерирует индекс для поиска.

```csharp
public class SearchIndexBuilder
{
    public string GenerateIndex()
}
```

**Возвращает:** JSON строка с индексом.

## Рендеринг

### HtmlGenerator

Преобразует Markdown в HTML.

```csharp
public class HtmlGenerator
{
    public async Task<string> RenderPageAsync(
        ContentTree content,
        Navigation navigation,
        string templateName = "page")
}
```

**Использование:**
- Парсинг Markdown
- Чтение YAML frontmatter
- Рендеринг Scriban шаблонов
- Обработка ошибок

### Конфигурационные классы

#### GeneratorConfig

```csharp
public class GeneratorConfig
{
    public required string ContentPath { get; set; }
    public required string OutputPath { get; set; }
    // ...
}
```

#### ProjectConfig

```csharp
public class ProjectConfig
{
    public required string Name { get; set; }
    public string? Description { get; set; }
}
```

#### ApiConfig

```csharp
public class ApiConfig
{
    public bool Enabled { get; set; }
    public string? SolutionPath { get; set; }
}
```

## Веб-сервер

### StaticServer

Встроенный веб-сервер для локального просмотра.

```csharp
public class StaticServer
{
    public async Task StartAsync()
}
```

**Доступные функции:**
- Статическая подача файлов
- MIME типы
- Error handling

## Вспомогательные классы

### YamlHelper

Помощник для работы с YAML:

```csharp
public static class YamlHelper
{
    public static TResult? Deserialize<TResult>(string yaml)
    public static string Serialize<T>(T obj)
}
```

### MarkdownPipeline

Конфигурация Markdig для парсинга:

```csharp
public static class MarkdownPipeline
{
    public static MarkdownDocument Parse(string markdown)
}
```

---

**Дополнительно:**
- [Архитектура](../architecture/) — подробное объяснение взаимодействия компонентов
- [Написание документации](../writing-docs/) — как документировать собственный код
