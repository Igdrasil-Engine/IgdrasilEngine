# Code Extractors - Архитектура

Система экстракторов кода для генерации документации поддерживает два режима работы:

## 🎯 Режимы работы

### 1. **Basic (по умолчанию)** - Без внешних зависимостей
Использует регулярные выражения для парсинга. Быстро, легко, но менее точно.

**Поддерживаемые языки:**
- ✅ C# (через Roslyn - уже в проекте)
- ✅ Java
- ✅ Python
- ✅ JavaScript/TypeScript
- ✅ Rust
- ✅ Lua

### 2. **Advanced** - С внешними парсерами
Использует полноценные парсеры для точного анализа AST.

**Требуются дополнительные пакеты:**
- 🐍 Python: `IronPython` (>= 3.4.0)
- 🟨 JavaScript: `Jint` (>= 3.0.0)
- 🌙 Lua: `MoonSharp` (>= 2.0.0)

## 📦 Использование

### Базовое использование (без зависимостей)

```csharp
using GuidingTurtle.Services;

var factory = new CodeExtractorFactory(); // По умолчанию Basic стратегия

// Из файла
var extractor = factory.CreateExtractor("MyClass.cs");

// Из строки
var extractor = factory.CreateExtractorFromSource(sourceCode, "python", "script.py");

// Использование
var items = extractor?.ExtractCodeItems();
foreach (var item in items ?? [])
{
    Console.WriteLine($"{item.Type} {item.Name}: {item.Signature}");
}
```

### Продвинутое использование (с внешними парсерами)

```csharp
// Глобально для всех экстракторов
var factory = new CodeExtractorFactory(ExtractionStrategy.Advanced);

// Или для конкретного файла
var extractor = factory.CreateExtractor("script.py", ExtractionStrategy.Advanced);
```

### Автоматический fallback

Если Advanced стратегия не работает (пакет не установлен), автоматически используется Basic:

```csharp
var factory = new CodeExtractorFactory(ExtractionStrategy.Advanced);
var extractor = factory.CreateExtractor("script.py");
// Попробует IronPythonCodeExtractor, при ошибке - PythonCodeExtractor
```

## 🏗️ Структура проекта

```
Services/
├── ICodeExtractor.cs                    # Интерфейс
├── CodeExtractorFactory.cs              # Фабрика с выбором стратегии
├── ExtractionStrategy.cs                # Enum: Basic | Advanced
└── ApiExtractors/
    ├── CsharpCodeExtractor.cs           # C# (Roslyn)
    ├── JavaCodeExtractor.cs             # Java (Regex)
    ├── PythonCodeExtractor.cs           # Python (Regex)
    ├── JavaScriptCodeExtractor.cs       # JS/TS (Regex)
    ├── RustCodeExtractor.cs             # Rust (Regex)
    ├── LuaCodeExtractor.cs              # Lua (Regex)
    └── Advanced/
        ├── IronPythonCodeExtractor.cs   # Python (IronPython AST)
        ├── JintCodeExtractor.cs         # JS (Jint)
        └── MoonSharpCodeExtractor.cs    # Lua (MoonSharp)
```

## 📋 Установка дополнительных пакетов (опционально)

Для использования Advanced режима добавьте в `.csproj`:

```xml
<ItemGroup>
  <!-- Для Python -->
  <PackageReference Include="IronPython" Version="3.4.1" />
  
  <!-- Для JavaScript/TypeScript -->
  <PackageReference Include="Jint" Version="3.1.5" />
  
  <!-- Для Lua -->
  <PackageReference Include="MoonSharp" Version="2.0.0" />
</ItemGroup>
```

## ⚡ Сравнение стратегий

| Функция | Basic (Regex) | Advanced (Парсеры) |
|---------|---------------|-------------------|
| Скорость | 🟢 Быстро | 🟡 Средне |
| Точность | 🟡 Хорошо | 🟢 Отлично |
| Зависимости | 🟢 Нет | 🔴 Нужны пакеты |
| Generic типы | 🔴 Ограничено | 🟢 Полная поддержка |
| Nested классы | 🟡 Частично | 🟢 Полностью |
| Комментарии | 🟢 Да | 🟢 Да + структура |

## 🎓 Примеры

### Извлечение Python класса

```csharp
var factory = new CodeExtractorFactory(ExtractionStrategy.Advanced);
var extractor = factory.CreateExtractor("mymodule.py");

foreach (var item in extractor.ExtractCodeItems())
{
    var summary = extractor.GetCodeItemSummary(item.Name);
    var signature = extractor.GetCodeItemSignature(item.Name);
    var location = extractor.GetCodeLocation(item.Name);
    
    Console.WriteLine($"{signature}");
    Console.WriteLine($"  {summary.Description}");
    Console.WriteLine($"  Location: {location?.FilePath}:{location?.StartLine}");
}
```

### Работа с несколькими языками

```csharp
var factory = new CodeExtractorFactory();
var files = new[] { "Code.cs", "module.py", "script.js", "lib.rs" };

foreach (var file in files)
{
    var extractor = factory.CreateExtractor(file);
    if (extractor != null)
    {
        Console.WriteLine($"\n=== {file} ===");
        foreach (var item in extractor.ExtractCodeItems())
        {
            Console.WriteLine($"  {item.Type}: {item.Signature}");
        }
    }
}
```

## 🔧 Расширение

Для добавления нового языка:

1. Создайте класс, реализующий `ICodeExtractor`
2. Добавьте методы в `CodeExtractorFactory`:
   ```csharp
   private ICodeExtractor CreateMyLanguageExtractor(string filePath, ExtractionStrategy strategy)
   {
       return strategy switch
       {
           ExtractionStrategy.Advanced => new MyLanguageAdvancedExtractor(filePath),
           _ => new MyLanguageBasicExtractor(filePath)
       };
   }
   ```
3. Обновите `CreateExtractor` для нового расширения файла
