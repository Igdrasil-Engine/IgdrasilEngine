---
title: Начало работы
order: -10
---

# Начало работы с GuidingTurtle

## Установка

GuidingTurtle — это .NET инструмент. Убедитесь, что у вас установлен .NET 8.0 SDK или выше.

```bash
# Клонируйте репозиторий
git clone <repository-url>

# Перейдите в папку проекта
cd GuidingTurtle

# Соберите проект
dotnet build
```

## Первый запуск

1. **Создайте файл конфигурации** `guidingturtle.yml`:

```yaml
project:
  name: "My Project"
  description: "Project description"
api:
  enabled: true
  solution-path: "./MySolution.sln"
generator:
  content-path: "./docs"
output:
  path: "./output"
```

2. **Разместите Markdown файлы** в папке `docs/`:

```
docs/
├── index.md
├── getting-started/
│   └── index.md
└── guides/
    └── index.md
```

3. **Запустите генератор**:

```bash
dotnet run --project GuidingTurtle -- guidingturtle.yml
```

4. **Просмотрите результат**:

```bash
# Запустите встроенный веб-сервер
dotnet run --project GuidingTurtle -- guidingturtle.yml --serve
```

Открыт http://localhost:8080

## Структура проекта

Типичный проект GuidingTurtle имеет следующую структуру:

```
my-project/
├── docs/                      # Markdown документация
│   ├── index.md              # Главная страница
│   ├── getting-started/      # Раздел
│   │   └── index.md
│   └── guides/
│       └── index.md
├── src/                       # Исходный код C#
│   └── MyProject.csproj
├── guidingturtle.yml          # Конфигурация
└── output/                    # Сгенерированная HTML документация
```

## Что дальше?

- Прочитайте [Конфигурацию](../configuration/) для полного справочника параметров
- Смотрите [Написание документации](../writing-docs/) для лучших практик
- Изучите [Архитектуру](../architecture/) для понимания как это работает

## Решение проблем

### GuidingTurtle не находит исходный код

Проверьте параметр `solution-path` в конфигурации. Путь должен быть относительным к файлу конфигурации.

### Документация не генерируется

Убедитесь, что путь к папке контента существует и содержит `.md` файлы или папки с `index.md`.

### Веб-сервер не запускается

Проверьте, свободен ли порт 8080. Можно указать другой порт в конфигурации.
