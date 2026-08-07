---
title: SapphireCodegen
order: 0
---

# SapphireCodegen - Генератор кода на основе Scriban шаблонов

**SapphireCodegen** — это инструмент для автоматической генерации исходного кода C# на основе Scriban шаблонов. Он рекурсивно обходит папки проекта, находит файлы `.scriban` или `.sbn` и генерирует код с использованием параметров из конфигурационных файлов.

## Основные возможности

✅ Генерация кода из Scriban/Liquid шаблонов  
✅ Поддержка вариантов (variants) для генерации множественных файлов  
✅ Иерархическая система параметров (module → path → file)  
✅ Автоматическое обнаружение проектов (.csproj)  
✅ Параллельная обработка файлов и папок  
✅ Логирование с уровнями детализации  

## Быстрый старт

```bash
# Генерация кода из папки Templates
dotnet run --project SapphireCodegen -- -i ./Templates

# С подробным логированием
dotnet run --project SapphireCodegen -- -i ./Templates -v
```

## Структура проекта

```
MyProject/
├── Templates/                    # Корневая папка для генерации
│   ├── params.yml               # Параметры для всех вложенных папок
│   ├── MyClass.scriban          # Шаблон для генерации
│   ├── MyClass.yml              # Конфигурация вариантов
│   └── SubFolder/
│       ├── params.yml           # Переопределяет параметры родителя
│       └── AnotherClass.sbn     # Другой шаблон
└── MyProject.csproj
```

## Принцип работы

1. **Обнаружение проекта** - ищет `.csproj` для извлечения параметров
2. **Загрузка параметров** - читает `params.yml` в папках
3. **Поиск шаблонов** - находит файлы `.scriban` и `.sbn`
4. **Генерация кода** - компилирует шаблоны с параметрами
5. **Запись результатов** - сохраняет сгенерированные `.cs` файлы

## Разделы документации

### [Начало работы](./getting-started/)

Установка, первый запуск, базовые примеры.

### [Конфигурация](./configuration/)

Формат файлов params.yml, variants, параметры модулей.

### [Написание шаблонов](./writing-templates/)

Синтаксис Scriban, доступные переменные, функции.

### [Варианты (Variants)](./variants/)

Генерация множественных файлов из одного шаблона.

### [Примеры](./examples/)

Практические примеры использования.

### [Справочник API](./api-reference/)

Документация по классам и интерфейсам.

## Основные концепции

### 🎯 Шаблоны Scriban

Файлы `.scriban` или `.sbn` содержат код с встроенными выражениями:

```scriban
public class {{ class_name }}
{
    public string Name { get; set; }
}
```

### ⚙️ Иерархия параметров

Параметры наследуются и переопределяются на каждом уровне:

```
Module Parameters (из .csproj)
    ↓ (переопределяются)
Path Parameters (из params.yml)
    ↓ (переопределяются)
File Parameters (из MyClass.yml)
```

### 🔀 Система вариантов

Один шаблон может генерировать несколько файлов:

```yaml
# MyClass.yml
version: "1.0.0"
variants:
  StringValidator:
    type: string
  IntValidator:
    type: int
```

## Командная строка

```bash
SapphireCodegen [OPTIONS]

Опции:
  -i, --input       Папка для генерации кода (обязательно)
  -v, --verbose     Подробное логирование
  --help            Показать справку
```

## Логирование

Лог записывается в файл `codegen.log`:

```
[INFO] [Codegen] Starting code generation...
[INFO] [IO] Found project file at Project.csproj, loading parameters.
[INFO] [Codegen] Compiling variant StringValidator...
[INFO] [Codegen] Code generation completed.
```

## Интеграция в процесс сборки

Добавьте в `.csproj`:

```xml
<Target Name="GenerateCode" BeforeTargets="BeforeBuild">
  <Exec Command="dotnet run --project ../SapphireCodegen -- -i ./Templates" />
</Target>
```

## Примеры использования

**Генерация простого класса:**

```scriban
// MyClass.scriban
namespace {{ namespace }};

public class {{ class_name }}
{
    // Generated code
}
```

**Генерация с вариантами:**

```yaml
# Validator.yml
version: "1.0.0"
config:
  namespace: MyProject.Validators
variants:
  StringValidator:
    type: string
  IntValidator:
    type: int
```

## Дополнительно

- **Язык шаблонов:** Scriban (совместим с Liquid)
- **Поддержка:** .NET 8.0+
- **Параллелизм:** Автоматическая параллельная обработка
- **Рекурсивность:** Обходит все вложенные папки

---

**Проект:** Igdrasil Engine  
**Автор:** Alexander Izmailov  
**Собственность:** Igdrasil Project  
**Версия:** 1.0  
**Лицензия:** [Proprietary License](license)

© 2026 Alexander Izmailov. Все права защищены.  
Этот программный продукт является собственностью студии Igdrasil Project.
