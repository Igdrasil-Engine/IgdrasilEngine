---
title: Архитектура
order: 4
---

# Архитектура GuidingTurtle

GuidingTurtle состоит из нескольких модулей, которые работают вместе для создания полной документации.

## Общий процесс

```
guidingturtle.yml (конфигурация)
           ↓
    DocumentationPipeline (оркестратор)
           ↓
    ┌──────┴──────┐
    ↓             ↓
ProjectConverter  MarkdownLoader
(анализ C#)       (чтение Markdown)
    ↓             ↓
    └──────┬──────┘
           ↓
DocumentationLinker
(связывание)
           ↓
    NavigationService
    (иерархия)
           ↓
    SearchIndexBuilder
    (поиск)
           ↓
    HtmlGenerator
    (HTML)
           ↓
    StaticServer (опционально)
```

## Основные компоненты

### DocumentationPipeline

Главный оркестратор всего процесса:

```csharp
public class DocumentationPipeline
{
    public async Task<GenerationResult> GenerateAsync(GeneratorConfig config)
}
```

1. Загружает конфигурацию
2. Инициализирует все сервисы
3. Запускает генерацию в правильном порядке
4. Возвращает результат

### ProjectConverter

Анализирует исходный код C# используя Roslyn:

```csharp
public class ProjectConverter(string solutionPath)
{
    public async Task<ContentTree> ConvertAsync()
}
```

- Парсит C# файлы
- Извлекает классы, методы, свойства
- Читает XML комментарии
- Построение дерева структуры

### MarkdownLoader

Загружает Markdown файлы и построение иерархии:

```csharp
public class MarkdownLoader(GeneratorConfig config)
{
    public ContentTree Load(string path)
}
```

**Ключевая особенность**: структура **папок** = структура **документации**

```
docs/
├── index.md              → ContentTree.Name = "docs"
├── guides/               → ContentTree.Children["guides"]
│   └── index.md         → содержимое guides
└── api/
    └── index.md         → содержимое api
```

### DocumentationLinker

Связывает документацию и API код:

```csharp
public class DocumentationLinker(ContentTree docs, ContentTree api)
{
    public void LinkDocumentation()
}
```

- Находит ссылки на классы в Markdown
- Создает перекрестные ссылки
- Валидирует ссылки

### NavigationService

Построение навигационного дерева для UI:

```csharp
public class NavigationService(ContentTree docs, ContentTree api)
{
    public Navigation BuildNavigation()
}
```

Результат:

```json
{
  "root": {
    "id": "root",
    "title": "Home",
    "children": [
      {
        "id": "getting-started",
        "title": "Getting Started",
        "href": "/getting-started/",
        "children": []
      },
      {
        "id": "api",
        "title": "API",
        "children": [...]
      }
    ]
  }
}
```

### SearchIndexBuilder

Генерирует JSON индекс для поиска:

```csharp
public class SearchIndexBuilder(ContentTree docs, ContentTree api)
{
    public string GenerateIndex()
}
```

Результат — JavaScript файл для клиентского поиска:

```javascript
window.__SEARCH_INDEX__ = {
  documents: [
    { id: "1", title: "Getting Started", content: "..." },
    { id: "2", title: "Configuration", content: "..." }
  ]
}
```

### HtmlGenerator

Преобразует Markdown в HTML используя Scriban:

```csharp
public class HtmlGenerator
{
    public async Task<string> RenderPageAsync(
        ContentTree content, 
        Navigation navigation,
        string templateName)
}
```

- Использует Markdown pipeline
- Парсит YAML frontmatter
- Рендерит Scriban шаблоны
- Обрабатывает ошибки

### StaticServer

Встроенный веб-сервер для локального просмотра:

```csharp
public class StaticServer(int port, string contentPath)
{
    public async Task StartAsync()
}
```

Доступно по адресу `http://localhost:8080`

## Модели данных

### ContentTree

Иерархическая структура контента:

```csharp
public class ContentTree
{
    public string Name { get; set; }
    public string? Content { get; set; }
    public Dictionary<string, ContentTree> Children { get; set; }
}
```

Представляет как Markdown папки, так и C# namespace.

### Navigation

Структурированная навигация для UI:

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

### SearchEntry

Один элемент в поисковом индексе:

```csharp
public class SearchEntry
{
    public string Id { get; set; }
    public string Title { get; set; }
    public string Content { get; set; }
    public string Url { get; set; }
}
```

## Процесс генерации

1. **Загрузка конфигурации** — парсинг `guidingturtle.yml`
2. **Анализ C#** — `ProjectConverter` читает исходный код
3. **Загрузка Markdown** — `MarkdownLoader` построение иерархии
4. **Линкование** — `DocumentationLinker` связывает API и docs
5. **Навигация** — `NavigationService` построение меню
6. **Поиск** — `SearchIndexBuilder` генерирует индекс
7. **Рендеринг** — `HtmlGenerator` создает HTML страницы
8. **Сервер** — `StaticServer` запуск локального веб-сервера (опционально)

## Расширения и кастомизация

### Кастомные шаблоны

Создайте папку `templates/` с Scriban файлами:

```
templates/
├── page.sbn
├── api.sbn
└── error.sbn
```

Указать в конфигурации:

```yaml
generator:
  template-path: "./templates"
```

### Плагины

Расширение функциональности через интерфейсы:

- `IMarkdownProcessor` — дополнительная обработка Markdown
- `IContentTransformer` — трансформация контента
- `ILinkResolver` — разрешение ссылок

## Производительность

### Кэширование

GuidingTurtle кэширует:
- Результаты анализа C#
- Загруженные Markdown файлы
- Построенную навигацию

```yaml
cache:
  enabled: true
  cache-path: "./cache/gt"
```

### Параллелизм

Несколько операций выполняются параллельно:
- Анализ разных проектов C#
- Рендеринг нескольких страниц
- Обработка Markdown файлов

## Интеграция в CI/CD

```bash
# В GitHub Actions, GitLab CI, и т.д.
dotnet run --project GuidingTurtle -- guidingturtle.yml

# Результаты в папке ./output
```
