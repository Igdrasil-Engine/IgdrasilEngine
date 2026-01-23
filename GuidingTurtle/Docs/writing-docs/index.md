---
title: Написание документации
order: 3
---


GuidingTurtle поддерживает два типа документации: XML комментарии в коде и Markdown файлы.

## XML документация в коде

### Класс

```csharp
/// <summary>
/// Основной сервис для генерации документации
/// </summary>
public class DocumentationPipeline
{
}
```

### Метод

```csharp
/// <summary>
/// Генерирует документацию на основе конфигурации
/// </summary>
/// <param name="configPath">Путь к файлу конфигурации</param>
/// <returns>Объект с результатом генерации</returns>
/// <exception cref="FileNotFoundException">Если файл конфигурации не найден</exception>
public GenerationResult Generate(string configPath)
{
    // ...
}
```

### Свойство

```csharp
/// <summary>
/// Получает или задает имя проекта
/// </summary>
public string ProjectName { get; set; }
```

### Enum

```csharp
/// <summary>
/// Тип навигационного элемента
/// </summary>
public enum NavigationNodeType
{
    /// <summary>Корневой элемент</summary>
    Root,

    /// <summary>Папка с несколькими страницами</summary>
    Folder,

    /// <summary>Одиночная страница</summary>
    Page
}
```

## Markdown документация

### Структура файла

```markdown
---
title: Заголовок страницы
category: Category Name
tags: [tag1, tag2]
related-api:
  - ClassName1
  - ClassName2
---

# Заголовок страницы

Содержание документации...
```

### YAML Front Matter

| Поле | Тип | Обязательное | Описание |
|------|-----|-------------|---------|
| `title` | string | ✅ | Заголовок страницы |
| `category` | string | ❌ | Категория страницы |
| `tags` | array | ❌ | Теги для фильтрации |
| `related-api` | array | ❌ | Связанные классы из кода |

### Примеры

**Простая страница:**

```markdown
---
title: Установка
category: Tutorials
---

# Установка

Инструкции по установке...
```

**С ссылками на API:**

```markdown
---
title: HtmlGenerator
related-api:
  - HtmlGenerator
  - TemplateLoader
  - MarkdownPipeline
---

# HtmlGenerator

Класс `HtmlGenerator` отвечает за...
```

## Markdown синтаксис

### Заголовки

```markdown
# H1
## H2
### H3
#### H4
```

### Списки

```markdown
- Пункт 1
- Пункт 2
  - Подпункт 2.1
  - Подпункт 2.2
```

### Код

Inline код:

```markdown
Используйте класс `HtmlGenerator` для...
```

Блок кода:

````markdown
```csharp
var pipeline = new DocumentationPipeline(config);
var result = await pipeline.GenerateAsync();
```
````

### Таблицы

```markdown
| Название | Тип | Описание |
|----------|-----|---------|
| id | int | Уникальный идентификатор |
| name | string | Имя элемента |
```

### Ссылки

```markdown
[Текст ссылки](../other-page/)
[Ссылка на класс API](related-api:ClassName)
```

### Цитаты

```markdown
> Это цитата
> Может быть несколько строк
```

### Сильный и слабый акцент

```markdown
**жирный текст**
*курсив*
```

## Структурирование документации

### По папкам

```
docs/
├── index.md                    # Главная страница
├── getting-started/
│   └── index.md               # Раздел
├── guides/
│   ├── index.md
│   ├── advanced-setup/
│   │   └── index.md
│   └── troubleshooting/
│       └── index.md
└── api-reference/
    └── index.md
```

### Index файлы

Каждая папка должна содержать `index.md` — это содержимое страницы для этой папки:

```markdown
---
title: Guides
---

# Гайды

Это раздел с практическими гайдами.

## Подразделы

- [Advanced Setup](./advanced-setup/)
- [Troubleshooting](./troubleshooting/)
```

## Лучшие практики

### ✅ Делайте

- Используйте четкие, описательные заголовки
- Добавляйте примеры кода для каждой функции
- Ссылайтесь на связанные классы через `related-api`
- Организуйте контент иерархически
- Используйте таблицы для сравнения вариантов
- Добавляйте в XML комментарии `<summary>` для всех public элементов

### ❌ Не делайте

- Не оставляйте `title` пустым
- Не смешивайте темы в одном файле
- Не создавайте папки без `index.md`
- Не забывайте закрывать код блоки (backticks)
- Не используйте абсолютные пути для ссылок внутри документации

## Редактирование XML комментариев

При редактировании кода, помните:

1. XML комментарии должны быть на строке выше объявления
2. Используйте тег `<summary>` для описания
3. Параметры описываются через `<param name="...">Описание</param>`
4. Возвращаемое значение через `<returns>Описание</returns>`
5. Исключения через `<exception cref="...">Описание</exception>`

## Проверка документации

После изменения документации:

```bash
# Перегенерируйте документацию
dotnet run --project GuidingTurtle -- guidingturtle.yml

# Запустите локальный сервер для просмотра
dotnet run --project GuidingTurtle -- guidingturtle.yml --serve
```

Проверьте что все ссылки работают и текст отображается правильно.
