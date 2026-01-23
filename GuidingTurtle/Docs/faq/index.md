---
title: Часто задаваемые вопросы
order: 5
---


## Установка и запуск

### Q: Какая версия .NET требуется?

**A:** GuidingTurtle требует .NET 8.0 SDK или выше. Проверьте версию:

```bash
dotnet --version
```

### Q: Как установить GuidingTurtle?

**A:** Клонируйте репозиторий и соберите проект:

```bash
git clone <repository-url>
cd GuidingTurtle
dotnet build
```

Затем запустите с конфигурацией:

```bash
dotnet run --project GuidingTurtle -- guidingturtle.yml
```

### Q: Как запустить веб-сервер для просмотра?

**A:** Добавьте флаг `--serve`:

```bash
dotnet run --project GuidingTurtle -- guidingturtle.yml --serve
```

Откройте http://localhost:8080

### Q: Можно ли использовать другой порт?

**A:** Да, добавьте параметр:

```bash
dotnet run --project GuidingTurtle -- guidingturtle.yml --serve --port 3000
```

## Конфигурация

### Q: Где должен быть файл guidingturtle.yml?

**A:** Обычно в корне проекта. Вы можете указать путь явно:

```bash
dotnet run --project GuidingTurtle -- ./config/guidingturtle.yml
```

### Q: Как указать несколько решений (sln) файлов?

**A:** Укажите один основной в конфигурации. Если нужно несколько:

```yaml
api:
  enabled: true
  solution-path: "./MainSolution.sln"
```

В дальнейшем планируется поддержка нескольких проектов.

### Q: Какие пути должны быть относительными?

**A:** Все пути в конфигурации относительны к файлу `guidingturtle.yml`:

```yaml
generator:
  content-path: "./docs"              # OK: ./docs рядом с конфигом
  content-path: "/absolute/path"      # NO: абсолютный путь
```

### Q: Как исключить некоторые файлы из анализа?

**A:** В конфигурации проекта (в папке с кодом):

```yaml
# В самом C# проекте
exclude-patterns:
  - "*.Generated.cs"
  - "*Test.cs"
```

## Markdown документация

### Q: Почему моя папка docs не обрабатывается?

**A:** Убедитесь что в папке есть `index.md`:

```
docs/
├── index.md          # ТРЕБУЕТСЯ
├── guides/
│   └── index.md      # ТРЕБУЕТСЯ для каждой папки
```

### Q: Структура папок = структура документации?

**A:** Да! Именно так работает `MarkdownLoader`:

```
docs/
├── index.md                           # http://site.com/
├── getting-started/
│   └── index.md                      # http://site.com/getting-started/
└── guides/
    ├── index.md                      # http://site.com/guides/
    └── advanced/
        └── index.md                  # http://site.com/guides/advanced/
```

### Q: Как написать заголовок страницы?

**A:** Используйте YAML frontmatter в начале файла:

```markdown
---
title: Мой заголовок
category: Tutorials
tags: [beginner, setup]
---

# Это другой заголовок (для содержимого)
```

`title` из frontmatter используется в навигации, тот что в `# заголовок` — в самом контенте.

### Q: Как связать документацию с классом API?

**A:** Используйте `related-api` в frontmatter:

```markdown
---
title: HtmlGenerator Guide
related-api:
  - HtmlGenerator
  - TemplateLoader
  - MarkdownPipeline
---
```

## Генерация API документации

### Q: Почему XML комментарии не появляются?

**A:** Убедитесь что:

1. Строительный проект имеет `<GenerateDocumentationFile>true</GenerateDocumentationFile>`
2. Комментарии написаны выше объявления элемента
3. `api.enabled: true` в конфигурации

```csharp
/// <summary>
/// Это будет документировано
/// </summary>
public class MyClass { }
```

### Q: Какой синтаксис для XML комментариев?

**A:** Основные теги:

```csharp
/// <summary>Краткое описание</summary>
/// <remarks>Подробное описание</remarks>
/// <param name="param1">Описание параметра</param>
/// <returns>Что возвращает</returns>
/// <exception cref="ArgumentException">Когда выбрасывается</exception>
public void Method(string param1) { }
```

### Q: Как документировать enum?

**A:** Используйте summary для типа и каждого значения:

```csharp
/// <summary>
/// Тип навигационного элемента
/// </summary>
public enum NavigationType
{
    /// <summary>Главная страница</summary>
    Home,
    
    /// <summary>Раздел с подпунктами</summary>
    Folder
}
```

### Q: Почему private методы не задокументированы?

**A:** Их можно (и нужно) документировать тем же способом:

```csharp
/// <summary>Приватный метод помощник</summary>
private void HelperMethod() { }
```

Они не появятся в публичной документации, но будут в исходном коде.

## Поиск и навигация

### Q: Где генерируется поисковый индекс?

**A:** Автоматически в виде JavaScript файла в выходной папке:

```
output/
├── index.html
└── search-index.js
```

### Q: Как работает поиск?

**A:** Клиентский JavaScript поиск по индексу. Работает без сервера в статических HTML файлах.

### Q: Почему некоторые страницы не в поиске?

**A:** Проверьте что страница имеет `title` в frontmatter:

```markdown
---
title: Найди меня    # ТРЕБУЕТСЯ для поиска
---
```

## Кэширование

### Q: Как очистить кэш?

**A:** Удалите папку кэша:

```bash
rm -r ./cache/gt
# или на Windows
rmdir /s cache\gt
```

### Q: Почему мои изменения не видны?

**A:** Кэш может быть устаревшим. Очистите его:

```bash
# Удалите кэш
rm -r ./cache

# Перегенерируйте
dotnet run --project GuidingTurtle -- guidingturtle.yml
```

### Q: Как отключить кэширование?

**A:** В конфигурации:

```yaml
cache:
  enabled: false
```

## Производительность

### Q: Генерация очень медленная

**A:** Проверьте:

1. Размер проекта C# (большие solution = больше времени)
2. Количество Markdown файлов
3. Включено ли кэширование (должно быть)

```yaml
cache:
  enabled: true      # ДА
  cache-path: "./cache/gt"
```

### Q: Как ускорить генерацию?

**A:** 

1. Включите кэширование
2. Исключите ненужные проекты из solution
3. Выключите API анализ если не нужна документация кода:

```yaml
api:
  enabled: false
```

## Вывод и развертывание

### Q: Как выгрузить сгенерированную документацию?

**A:** Содержимое папки `output/` — статические HTML файлы. Можно разместить где угодно:

```bash
# GitHub Pages
cp -r output/* docs/

# На веб-сервер
scp -r output/* user@server:/var/www/docs/
```

### Q: Как это работает в CI/CD?

**A:** Пример GitHub Actions:

```yaml
- name: Generate docs
  run: dotnet run --project GuidingTurtle -- guidingturtle.yml

- name: Deploy
  uses: peaceiris/actions-gh-pages@v3
  with:
    github_token: ${{ secrets.GITHUB_TOKEN }}
    publish_dir: ./output
```

### Q: Где будет доступна документация?

**A:** В папке `output/`. URL зависит от конфигурации веб-сервера:

```
http://localhost:8080/       # Локально
https://mysite.com/docs/     # На сервере
```

## Решение проблем

### Ошибка: "Directory not found"

Проверьте пути в конфигурации. Они должны существовать:

```yaml
generator:
  content-path: "./docs"     # Эта папка должна существовать
```

### Ошибка: "Solution not found"

Убедитесь что файл `.sln` существует и путь правильный:

```bash
ls *.sln  # Должно вывести файлы
```

### Ошибка при парсинге YAML

Проверьте синтаксис конфигурации. Используйте валидатор:

```yaml
# Неправильно
generator:
content-path: "./docs"   # Неправильное отступление

# Правильно
generator:
  content-path: "./docs"  # Правильное отступление (2 пробела)
```

### Не работает поиск

Убедитесь что:

1. Страницы имеют `title` в frontmatter
2. `search-index.js` существует в папке output
3. JavaScript включен в браузере

---

Не найдете ответ? [Создайте issue в репозитории](https://github.com/...)
