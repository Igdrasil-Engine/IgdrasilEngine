# 🐢 GuidingTurtle

**Мощный генератор документации для .NET проектов с поддержкой гибридной структуры.**

GuidingTurtle - это современный инструмент для автоматической генерации HTML-документации из исходного кода .NET проектов. Он объединяет XML-комментарии из кода с Markdown-файлами документации, создавая единую интерактивную документацию с навигацией, поиском и перекрёстными ссылками.

## ✨ Ключевые возможности

- **🔄 Гибридная структура** - Комбинирует XML-комментарии (API Reference) с Markdown файлами (руководства и туториалы)
- **📁 Встроенная документация** - Документация хранится рядом с кодом, внутри проектов
- **🔗 Автоматические перекрёстные ссылки** - Автоматическое связывание API документации с гайдами
- **📝 YAML метаданные** - Поддержка frontmatter в Markdown для организации контента
- **🗺️ Автоматическая навигация** - Построение иерархического дерева навигации
- **🔍 Поиск по документации** - Client-side полнотекстовый поиск
- **⚡ Roslyn-парсинг** - Использует Microsoft.CodeAnalysis для глубокого анализа C# кода
- **🎨 Scriban шаблоны** - Гибкая кастомизация внешнего вида через шаблоны
- **🌐 Встроенный веб-сервер** - Локальный просмотр документации без дополнительных инструментов
- **🔧 Множественные проекты** - Поддержка генерации документации для всего solution
- **📦 Extensible** - Поддержка будущих языков программирования (Python, JavaScript, Lua и др.)

## 🏗️ Архитектура

### Структура документации

```
MySolution/
├── MyProject/
│   ├── Engine/
│   │   ├── Core/
│   │   │   ├── README.md           # Секция "Core"
│   │   │   ├── GettingStarted.md   # Гайд
│   │   │   ├── MyClass.cs          # API с XML-комментариями
│   │   │   └── ...
│   │   └── ...
│   └── MyProject.csproj
└── MySolution.sln
```

### Типы документации

1. **API Reference** - извлекается из XML-комментариев `///<summary>`
2. **Section Overview** - `README.md` или `index.md` в корне папки
3. **Guides/Tutorials** - остальные `.md` файлы в секции

### Frontmatter метаданные

```yaml
---
title: Getting Started with MyClass
category: Tutorials
tags: [beginner, setup]
order: 1
related-api:
  - MyClass
  - MyInterface
related-guides:
  - ./AdvancedUsage.md
---
```

## 🚀 Быстрый старт

### Установка

```bash
# Клонировать репозиторий
git clone https://github.com/your-org/guidingturtle.git
cd guidingturtle

# Собрать проект
dotnet build

# Запустить на примере
dotnet run --project GuidingTurtle -- path/to/your/solution.sln
```

### Первый запуск

1. **Подготовка конфигурации**: Создайте файл `guidingturtle.yml` в корне вашего solution:

```yaml
project:
  solution: "MySolution.sln"
  name: "My Project"
  version: "1.0.0"
  description: "Описание вашего проекта"
  homepage: "https://github.com/yourorg/yourproject"

generator:
  template-path: "./Templates"
  content-path: "./Docs"
  base-url: "/"

api:
  enable-api-extraction: true
  include-non-public-members: false

output:
  output-path: "./docs"

linker:
  api-path: "api"
  docs-path: "docs"
  enable-markdown-api-links: true
  enable-api-markdown-links: true
```

2. **Генерация документации**:

```bash
# Базовая генерация
dotnet run --project GuidingTurtle -- guidingturtle.yml

# С автоматическим запуском веб-сервера
dotnet run --project GuidingTurtle -- guidingturtle.yml --serve

# С очисткой предыдущих результатов
dotnet run --project GuidingTurtle -- guidingturtle.yml --clean
```

3. **Просмотр результата**: 
   - Откройте `./docs/index.html` в браузере
   - Или используйте `--serve` для автоматического запуска локального сервера на `http://localhost:8000`

## 📖 Полная документация

### Опции командной строки

```bash
GuidingTurtle <config-path> [options]

Параметры:
  <config-path>              Путь к YAML-файлу конфигурации (обязательный)

Опции:
  -v, --verbose             Подробный вывод с отладочной информацией и stack traces
  -o, --output <path>       Переопределить выходную директорию из конфигурации
  -c, --clean               Очистить выходную директорию перед генерацией
  -s, --serve               Запустить встроенный веб-сервер после генерации
  -p, --port <port>         Порт для веб-сервера (по умолчанию: 8000)
  --help                    Показать справку

Примеры:
  # Базовая генерация
  GuidingTurtle guidingturtle.yml

  # С очисткой и сервером
  GuidingTurtle guidingturtle.yml --clean --serve

  # С переопределением выходной директории
  GuidingTurtle guidingturtle.yml -o ./build/docs

  # Подробный режим с запуском на порту 3000
  GuidingTurtle guidingturtle.yml -v --serve -p 3000
```

### Логгирование

GuidingTurtle использует **IgdrasilLogger** для логгирования:
- Логи выводятся в консоль с цветовым кодированием
- Логи сохраняются в файл `guidingturtle.log`
- Verbose режим (`-v`) включает детальные debug логи
- Формат: `[Timestamp] - (Thread) [Logger] LEVEL: Message`

Пример вывода:
```
15-01-2026 19:23:59.777 - (DocGen) [GuidingTurtle] INFO: 🚀 Starting documentation generation...
15-01-2026 19:24:00.123 - (DocGen) [GuidingTurtle] INFO: 📋 Phase 1: Scanning solution structure...
```

### Создание конфигурации

При первом запуске автоматически создается `guidingturtle.yml` с настройками по умолчанию.

## ⚙️ Подробная конфигурация

GuidingTurtle использует YAML файл для конфигурации. Вот полный список доступных параметров:

### Секция `project`

```yaml
project:
  solution: "MySolution.sln"           # Путь к .sln файлу
  name: "My Amazing Project"           # Название проекта для документации
  version: "1.0.0"                     # Версия проекта
  description: "Project description"   # Краткое описание
  homepage: "https://example.com"      # URL домашней страницы проекта
  private-projects: []                 # Список приватных проектов
  include-private-projects: false      # Включать ли приватные проекты
```

### Секция `generator`

```yaml
generator:
  template-path: "./Templates"         # Путь к Scriban шаблонам
  default-template-name: "page"        # Имя шаблона по умолчанию
  error-template-name: "error"         # Шаблон для страниц ошибок
  project-template-name: "project"     # Шаблон для страниц проектов
  home-template-name: "home"           # Шаблон для главной страницы
  base-url: "/"                        # Базовый URL для ссылок
  content-path: "./Docs"               # Путь к Markdown документации
  index-page-names: ["index.md"]       # Имена файлов индексных страниц
```

### Секция `api`

```yaml
api:
  enable-api-extraction: true          # Включить извлечение API из кода
  include-non-public-members: false    # Включать ли private/protected члены
  doc-config:
    layout: "api"                      # Шаблон для API страниц
    title: "API Documentation"         # Заголовок секции API
    description: ""                    # Описание API секции
```

### Секция `output`

```yaml
output:
  output-path: "./docs"                # Путь для сгенерированных файлов
```

### Секция `linker`

```yaml
linker:
  api-path: "api"                      # Путь к API документации в URL
  docs-path: "docs"                    # Путь к Markdown документации в URL
  enable-markdown-api-links: true      # Включить ссылки из Markdown на API
  enable-api-markdown-links: true      # Включить ссылки из API на Markdown
  doc-reference-marker: ".doc"         # Маркер для ссылок на документацию
```

### Секция `cache`

```yaml
cache: {}                              # Зарезервировано для будущих функций
```

### Секция `navigation`

```yaml
navigation: {}                         # Зарезервировано для будущих функций
```

## 📝 Написание документации

### XML комментарии для API

```csharp
/// <summary>
/// Основной класс движка
/// </summary>
/// <remarks>
/// Используется для инициализации всех систем.
/// См. также [[EngineConfig]] для настройки.
/// </remarks>
/// <example>
/// <code>
/// var engine = new Engine();
/// engine.Initialize();
/// </code>
/// </example>
public class Engine
{
    /// <summary>
    /// Инициализирует движок
    /// </summary>
    public void Initialize() { }
}
```

### Markdown гайды

```markdown
---
title: Getting Started
category: Tutorials
tags: [beginner]
order: 1
related-api: [Engine, EngineConfig]
---

# Getting Started

Learn how to use [[Engine]] class...

## Basic Usage

See also: [Advanced Configuration](./AdvancedConfig.md)
```

### Cross-References

- `[[ClassName]]` - автоматическая ссылка на API
- `[Text](./Guide.md)` - ссылка на другой гайд
- `related-api` в frontmatter - связь с API
- `<seealso>` в XML - связь с гайдами

## 🔍 Поиск

Генератор создает client-side поисковый индекс:

- `search-index.json` - индекс всех страниц
- `search.js` - JavaScript для поиска
- Поиск по названиям, контенту, тегам
- Приоритезация результатов

## 📦 Архитектура и компоненты

### Основные сервисы

#### DocumentationPipeline
Главный оркестратор процесса генерации документации. Координирует работу всех остальных сервисов и управляет общим потоком обработки.

**Основные этапы:**
1. Загрузка проектов из solution
2. Извлечение API и Markdown документации
3. Связывание (линкинг) между API и документацией
4. Построение навигации
5. Генерация HTML страниц
6. Создание поискового индекса

#### ProjectConverter
Загружает и анализирует .NET проекты, извлекает информацию о типах, методах и других элементах кода.

**Возможности:**
- Парсинг .sln и .csproj файлов
- Использование Roslyn для анализа C# кода
- Извлечение XML-документации
- Поддержка множественных проектов

#### MarkdownLoader
Загружает Markdown файлы из файловой системы и строит иерархическое дерево контента.

**Особенности:**
- Рекурсивное сканирование директорий
- Поддержка index файлов (index.md, README.md)
- Построение дерева ContentTree

#### DocumentationLinker
Создаёт перекрёстные ссылки между API документацией и Markdown файлами.

**Функции:**
- Автоматическая замена `[<ClassName>]` на ссылки
- Обработка `<see cref="...">` тегов из XML
- Двунаправленное связывание (API ↔ Docs)

#### NavigationService
Строит иерархическое дерево навигации для всей документации.

**Структура:**
- Корневой уровень (проекты)
- API Reference секция
- Documentation секция
- Namespace и файловая иерархия

#### SearchIndexBuilder
Генерирует JSON индекс для client-side поиска по документации.

**Индексируемые данные:**
- Заголовки страниц
- Содержимое документов
- Теги и категории
- API элементы (классы, методы, свойства)

#### HtmlGenerator
Преобразует Markdown в HTML с использованием Scriban шаблонов.

**Возможности:**
- Markdown → HTML конвертация
- Scriban templating engine
- Кастомизируемые шаблоны
- YAML frontmatter обработка

#### StaticServer
Простой HTTP-сервер для локального просмотра документации.

**Функции:**
- Раздача статических файлов
- Автоматический index.html
- Поддержка MIME типов
- CORS поддержка

### Модели данных

#### ContentTree
Иерархическая структура для хранения контента (Markdown или API).

```csharp
public class ContentTree
{
    public string? Name { get; set; }
    public string? Content { get; set; }
    public IDictionary<string, ContentTree> Children { get; set; }
}
```

#### Navigation / NavigationNode
Дерево навигации для UI.

```csharp
public class NavigationNode
{
    public string Title { get; set; }
    public string? Href { get; set; }
    public NavigationNodeType Type { get; set; }
    public List<NavigationNode> Children { get; set; }
}
```

#### LoadedProject
Информация о загруженном .NET проекте.

```csharp
public class LoadedProject
{
    public ProjectType Type { get; set; }
    public string RootPath { get; set; }
    public string Name { get; set; }
    public IEnumerable<string> SourceFiles { get; set; }
}
```

## 🎨 Кастомизация шаблонов

GuidingTurtle использует [Scriban](https://github.com/scriban/scriban) для генерации HTML. Вы можете полностью кастомизировать внешний вид документации.

### Структура шаблонов

```
Templates/
├── _layout-home.sbn          # Основной layout для главной страницы
├── _layout-project.sbn       # Layout для страниц проектов
├── _layout-sidebar.sbn       # Layout с боковой панелью
├── home.sbn                  # Шаблон главной страницы
├── project.sbn               # Шаблон страницы проекта
├── page.sbn                  # Шаблон обычной страницы
├── api.sbn                   # Шаблон API страницы
├── _sidebar-styles.sbn       # Стили боковой панели
├── _content-styles.sbn       # Стили контента
├── _api-styles.sbn           # Стили API документации
└── _scripts.sbn              # JavaScript для поиска и навигации
```

### Доступные переменные в шаблонах

```liquid
{{ title }}                   # Заголовок страницы
{{ content }}                 # HTML контент
{{ navigation }}              # Объект навигации
{{ base_url }}                # Базовый URL
{{ layout }}                  # Имя layout шаблона
{{ description }}             # Описание страницы
{{ project_name }}            # Название проекта
{{ version }}                 # Версия проекта
```

### Пример кастомного шаблона

```html
<!-- my-custom-template.sbn -->
<!DOCTYPE html>
<html>
<head>
    <title>{{ title }} - {{ project_name }}</title>
    <style>
        /* Ваши стили */
    </style>
</head>
<body>
    <header>
        <h1>{{ project_name }}</h1>
        <nav>
            {{ include '_navigation.sbn' navigation }}
        </nav>
    </header>
    <main>
        {{ content }}
    </main>
    <footer>
        Generated by GuidingTurtle
    </footer>
</body>
</html>
```

Чтобы использовать кастомный шаблон, укажите его в frontmatter Markdown файла:

```yaml
---
layout: my-custom-template
title: My Page
---

# Content here
```

## 📊 Процесс генерации документации

GuidingTurtle следует чёткому пайплайну обработки:

```
┌─────────────────────────────────────────────────────────────┐
│ Stage 0: Загрузка проектов                                  │
├─────────────────────────────────────────────────────────────┤
│ • Парсинг .sln и .csproj файлов                            │
│ • Загрузка Roslyn workspace                                 │
│ • Идентификация исходных файлов                            │
│ • Извлечение метаданных проектов                           │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│ Stage 1: Извлечение контента                                │
├─────────────────────────────────────────────────────────────┤
│ • Парсинг C# кода через Roslyn                             │
│ • Извлечение XML-комментариев                              │
│ • Загрузка Markdown файлов                                 │
│ • Построение ContentTree                                    │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│ Stage 2: Линкинг и связывание                              │
├─────────────────────────────────────────────────────────────┤
│ • Разрешение [<ClassName>] ссылок                          │
│ • Обработка <see cref="..."> тегов                         │
│ • Создание двунаправленных связей                          │
│ • Генерация related-api и related-docs                     │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│ Stage 3: Построение навигации                               │
├─────────────────────────────────────────────────────────────┤
│ • Создание иерархического дерева                           │
│ • Группировка по namespaces                                 │
│ • Сортировка и приоритизация                               │
│ • Добавление breadcrumbs                                    │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│ Stage 4: Генерация HTML                                     │
├─────────────────────────────────────────────────────────────┤
│ • Markdown → HTML конвертация                              │
│ • Применение Scriban шаблонов                              │
│ • Генерация страниц API                                    │
│ • Генерация index и project страниц                        │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│ Stage 5: Создание поискового индекса                       │
├─────────────────────────────────────────────────────────────┤
│ • Индексация всех страниц                                  │
│ • Извлечение ключевых слов                                 │
│ • Генерация search-index.json                              │
│ • Создание search.js скрипта                               │
└─────────────────────────────────────────────────────────────┘
                            ↓
                    ✅ Документация готова!
```

### Детальные этапы

1. **Загрузка проектов**: Сканирование solution, идентификация проектов, загрузка конфигурации
2. **Извлечение API**: Roslyn анализ для получения классов, методов, свойств с XML-документацией
3. **Загрузка Markdown**: Рекурсивное чтение .md файлов с поддержкой YAML frontmatter
4. **Линкинг**: Создание связей между API элементами и документацией
5. **Навигация**: Построение иерархического меню с поддержкой категорий
6. **Генерация**: Рендер HTML через Scriban шаблоны
7. **Индексация**: Создание поискового индекса для client-side поиска
8. **Финализация**: Копирование ассетов, создание sitemap (опционально)

## 🔧 Системные требования

### Минимальные требования

- **.NET 8.0 SDK** или выше
- **MSBuild** (входит в .NET SDK)
- **Операционная система**: Windows 10/11, Linux, macOS
- **Память**: минимум 512 MB RAM
- **Дисковое пространство**: 100 MB для приложения + место для выходной документации

### Рекомендуемые требования

- **.NET 8.0 SDK** последней версии
- **4 GB RAM** для больших проектов
- **SSD** для быстрой обработки

### Зависимости

GuidingTurtle использует следующие NuGet пакеты:

- **Microsoft.CodeAnalysis.CSharp** - Roslyn для парсинга C#
- **Microsoft.Build** - MSBuild для загрузки проектов
- **Markdig** - Markdown парсер с расширениями
- **Scriban** - Templating engine для HTML
- **YamlDotNet** - YAML парсер для конфигурации и frontmatter
- **CommandLineParser** - Парсинг аргументов командной строки
- **IgdrasilLogging** - Логирование (внутренний проект)

## 🐛 Отладка и логирование

### Уровни логирования

```bash
# Базовое логирование (INFO и выше)
dotnet run --project GuidingTurtle -- config.yml

# Подробное логирование (DEBUG и выше)
dotnet run --project GuidingTurtle -- config.yml --verbose

# Логи сохраняются в guidingturtle.log
```

### Структура логов

```
[Timestamp] - (Thread) [Logger] LEVEL: Message

Пример:
15-01-2026 19:23:59.777 - (DocGen) [GuidingTurtle] INFO: ✓ Configuration loaded
15-01-2026 19:24:00.123 - (DocGen) [ProjectConverter] DEBUG: Scanning project: MyProject
15-01-2026 19:24:00.456 - (DocGen) [ApiExtractor] WARNING: XML comment missing for MyClass
```

### Типичные проблемы и решения

**Проблема**: "Project not found"
```
Решение: Проверьте путь к .sln файлу в конфигурации
         Убедитесь, что путь относительный или абсолютный корректен
```

**Проблема**: "Template not found"
```
Решение: Проверьте template-path в конфигурации
         Убедитесь, что .sbn файлы существуют в указанной папке
```

**Проблема**: "Out of memory"
```
Решение: Увеличьте heap size: export DOTNET_GCHeapHardLimit=4000000000
         Или разбейте генерацию на несколько проектов
```

## 🚀 Производительность

### Оптимизация

- **Кеширование**: Используйте кеш для повторной генерации (в разработке)
- **Параллелизм**: GuidingTurtle автоматически использует все CPU ядра
- **Incremental Build**: Генерация только изменённых файлов (планируется)

### Метрики производительности

Примерное время генерации на среднем ПК (Intel i5, 8GB RAM):

- **Малый проект** (5-10 классов): ~2-5 секунд
- **Средний проект** (50-100 классов): ~10-30 секунд
- **Большой проект** (500+ классов): ~2-5 минут
- **Enterprise solution** (10+ проектов, 1000+ классов): ~10-20 минут

## 🤝 Вклад в проект

Мы приветствуем вклад в GuidingTurtle! Вот как вы можете помочь:

### Способы участия

1. **Сообщения об ошибках**: Создайте issue с подробным описанием проблемы
2. **Предложения функций**: Опишите новую функцию через issue
3. **Pull Requests**: Отправьте PR с вашими улучшениями
4. **Документация**: Помогите улучшить документацию
5. **Примеры**: Создайте примеры использования

### Процесс разработки

```bash
# 1. Fork репозитория
git fork https://github.com/your-org/guidingturtle.git

# 2. Создайте feature branch
git checkout -b feature/amazing-feature

# 3. Внесите изменения и commit
git commit -m "Add amazing feature"

# 4. Push в ваш fork
git push origin feature/amazing-feature

# 5. Создайте Pull Request
```

### Стандарты кода

- Используйте C# 12 features
- Следуйте Microsoft coding conventions
- Добавляйте XML-комментарии ко всем public API
- Пишите unit тесты для новых функций
- Обновляйте README.md при необходимости

### Roadmap

**Версия 1.1** (Q2 2026)
- [ ] Поддержка Python проектов
- [ ] Поддержка JavaScript/TypeScript
- [ ] Incremental builds
- [ ] Темы оформления

**Версия 1.2** (Q3 2026)
- [ ] Поддержка Lua и Java
- [ ] Плагины и расширения
- [ ] GitHub Pages интеграция
- [ ] Автоматическое деплоиз CI/CD

**Версия 2.0** (Q4 2026)
- [ ] Web UI для конфигурации
- [ ] Облачная генерация
- [ ] Мультиязычная документация
- [ ] AI-ассистент для документации

## 📜 Лицензия

MIT License - используйте как хотите!

Copyright (c) 2026 IgdrasilEngine Team

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.

## 📞 Контакты и поддержка

- **GitHub**: [https://github.com/your-org/guidingturtle](https://github.com/your-org/guidingturtle)
- **Issues**: [https://github.com/your-org/guidingturtle/issues](https://github.com/your-org/guidingturtle/issues)
- **Email**: support@igdrasilengine.com
- **Discord**: [Join our community](https://discord.gg/igdrasil)

## 🙏 Благодарности

Спасибо всем, кто внёс вклад в развитие GuidingTurtle:

- **Roslyn Team** - за мощный C# анализатор
- **Scriban** - за гибкий templating engine
- **Markdig** - за отличный Markdown парсер
- **Open Source Community** - за вдохновение и поддержку

---

**Сделано с ❤️ командой IgdrasilEngine**

*GuidingTurtle - потому что хорошая документация не должна быть медленной! 🐢💨*
