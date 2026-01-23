---
title: GuidingTurtle - Генератор статической документации
order: 0
---

**GuidingTurtle** — это статический генератор документации для проектов на C#/.NET. Он объединяет документацию из XML комментариев в коде и Markdown файлов в красиво оформленные статические HTML страницы.

## Что он может делать?

✅ Генерировать документацию API из XML комментариев  
✅ Обрабатывать Markdown документацию  
✅ Строить навигацию и иерархию контента  
✅ Создавать полнотекстовый поисковый индекс  
✅ Рендерить HTML с помощью Scriban шаблонов  
✅ Запускать локальный веб-сервер для просмотра  

## Быстрый старт

```bash
# 1. Создание конфигурации
cat > guidingturtle.yml << EOF
project:
  name: "My Project"
api:
  enabled: true
  solution-path: "./MySolution.sln"
generator:
  content-path: "./docs"
output:
  path: "./output"
EOF

# 2. Создание Markdown папки
mkdir -p docs
echo "# Welcome" > docs/index.md

# 3. Запуск генератора
dotnet run --project GuidingTurtle -- guidingturtle.yml --serve
```

Готовая документация доступна по адресу http://localhost:8080

## Структура документации

Папки в `docs/` автоматически становятся разделами:

```
docs/
├── index.md              # Главная страница
├── getting-started/
│   └── index.md         # Раздел "Getting Started"
└── guides/
    └── index.md         # Раздел "Guides"
```

Каждая папка = одна страница в навигации!

## Основные разделы документации

### [Начало работы](./getting-started/)

Установка, первый запуск, базовые команды.

### [Конфигурация](./configuration/)

Полный справочник параметров YAML конфигурации.

### [Написание документации](./writing-docs/)

Как писать XML комментарии в коде и оформлять Markdown.

### [Архитектура](./architecture/)

Подробное объяснение как работают компоненты GuidingTurtle.

### [Часто задаваемые вопросы](./faq/)

Ответы на распространенные вопросы и решение проблем.

### [Справочник API](./api-reference/)

Основные классы и интерфейсы системы.

## Ключевые концепции

### 📁 Иерархия папок = Структура сайта

Каждая папка с `index.md` становится страницей:

```
docs/guides/advanced/index.md → /guides/advanced/
```

### 📝 Markdown с YAML frontmatter

```markdown
---
title: My Page
category: Tutorials
tags: [beginner, setup]
related-api:
  - ClassName1
  - ClassName2
---

# Содержание страницы
```

### 🔗 Автоматическое связывание

Документация автоматически связывается с API кодом.

### 🔍 Полнотекстовый поиск

JavaScript индекс генерируется автоматически для всех страниц.

## Рекомендуемый порядок чтения

1. [Начало работы](./getting-started/) — установка и первый запуск
2. [Написание документации](./writing-docs/) — как оформлять документацию
3. [Конфигурация](./configuration/) — настройка всех параметров
4. [Архитектура](./architecture/) — как это работает изнутри
5. [Часто задаваемые вопросы](./faq/) — решение проблем
6. [Справочник API](./api-reference/) — подробное описание классов

## Примеры использования

**Для документирования проекта:**

```bash
# В папке вашего проекта
dotnet run --project GuidingTurtle -- guidingturtle.yml --serve
```

**Для генерации на CI/CD:**

```bash
dotnet run --project GuidingTurtle -- guidingturtle.yml
# Результат в папке output/
```

**Для развертывания:**

```bash
# output/ содержит статические HTML файлы
# Залейте их на веб-сервер
cp -r output/* /var/www/html/docs/
```

## Дополнительно

- **Документация в коде:** Используйте XML комментарии (`/// <summary>`) для API
- **Кэширование:** Включено по умолчанию для ускорения генерации
- **Кастомные шаблоны:** Поддержка Scriban шаблонов для оформления
- **GitHub Pages:** Легко разворачивается через Actions

---

**Разработано для:** Igdrasil Engine и проектов Igdrasil Project  
**Автор:** Alexander Izmailov  
**Собственность:** Igdrasil Project  
**Язык:** C# / .NET 8.0+  
**Лицензия:** [Proprietary License](license)

© 2026 Alexander Izmailov. Все права защищены.  
Этот программный продукт является собственностью студии Igdrasil Project.