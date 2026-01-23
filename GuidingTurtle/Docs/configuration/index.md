---
title: Конфигурация
order: 2
---

# Конфигурация GuidingTurtle

GuidingTurtle настраивается через файл `guidingturtle.yml` в формате YAML.

## Структура конфигурации

```yaml
project:
  name: string
  description: string

api:
  enabled: boolean
  solution-path: string

generator:
  content-path: string

output:
  path: string

navigation:
  # ...

cache:
  # ...
```

## Раздел Project

Основная информация о проекте.

```yaml
project:
  name: "GuidingTurtle"
  description: "Static documentation generator for .NET projects"
```

| Параметр | Тип | Описание |
|----------|-----|---------|
| `name` | string | Имя проекта |
| `description` | string | Описание проекта |

## Раздел API

Настройки для анализа исходного кода C#.

```yaml
api:
  enabled: true
  solution-path: "./IgdrasilEngine.sln"
```

| Параметр | Тип | Описание |
|----------|-----|---------|
| `enabled` | boolean | Включить анализ кода |
| `solution-path` | string | Путь к файлу .sln |

## Раздел Generator

Настройки генератора документации.

```yaml
generator:
  content-path: "./docs"
  include-api: true
  include-docs: true
```

| Параметр | Тип | Описание |
|----------|-----|---------|
| `content-path` | string | Путь к папке с Markdown контентом |
| `include-api` | boolean | Включить API документацию |
| `include-docs` | boolean | Включить Markdown документацию |

## Раздел Output

Настройки выходных файлов.

```yaml
output:
  path: "./output"
  clean-before-generate: true
```

| Параметр | Тип | Описание |
|----------|-----|---------|
| `path` | string | Путь к выходной папке |
| `clean-before-generate` | boolean | Очистить папку перед генерацией |

## Раздел Navigation

Настройки навигации и структуры меню.

```yaml
navigation:
  include-api-in-navigation: true
  separate-api-namespaces: true
  expand-all-items: false
```

## Раздел Cache

Настройки кэширования для ускорения генерации.

```yaml
cache:
  enabled: true
  cache-path: "./cache"
```

## Пример полной конфигурации

```yaml
project:
  name: "Igdrasil Engine"
  description: "Modular game engine framework"

api:
  enabled: true
  solution-path: "./IgdrasilEngine.sln"

generator:
  content-path: "./GuidingTurtle/Docs"
  include-api: true
  include-docs: true

output:
  path: "./output"
  clean-before-generate: true

navigation:
  include-api-in-navigation: true
  separate-api-namespaces: false

cache:
  enabled: true
  cache-path: "./cache/gt"
```

## Переменные окружения

Некоторые параметры можно задать через переменные окружения:

- `GUIDING_TURTLE_CONTENT_PATH` — переопределит `generator.content-path`
- `GUIDING_TURTLE_OUTPUT_PATH` — переопределит `output.path`

## Относительные пути

Все пути в конфигурации относительны к файлу `guidingturtle.yml`:

```yaml
generator:
  content-path: "./docs"              # ./docs (рядом с конфигом)
  content-path: "../docs"             # docs в родительской папке
  content-path: "./projects/docs"     # docs в подпапке projects
```
