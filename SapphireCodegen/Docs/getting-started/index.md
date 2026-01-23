---
title: Начало работы
order: 1
---

# Начало работы с SapphireCodegen

## Установка

SapphireCodegen — это .NET инструмент. Требуется .NET 8.0 SDK или выше.

```bash
# Проверьте версию .NET
dotnet --version

# Клонируйте репозиторий (если еще не сделано)
git clone <repository-url>
cd IgdrasilEngine/SapphireCodegen
```

## Первый запуск

### Шаг 1: Создайте структуру папок

```bash
mkdir Templates
cd Templates
```

### Шаг 2: Создайте простой шаблон

Создайте файл `Person.scriban`:

```scriban
namespace MyProject.Models;

public class Person
{
    public string Name { get; set; }
    public int Age { get; set; }
}
```

### Шаг 3: Запустите генератор

```bash
dotnet run --project ../SapphireCodegen -- -i ./Templates
```

Результат - файл `Person.cs` в папке `Templates`:

```csharp
namespace MyProject.Models;

public class Person
{
    public string Name { get; set; }
    public int Age { get; set; }
}
```

## Использование параметров

### Шаг 1: Параметризуйте шаблон

Измените `Person.scriban`:

```scriban
namespace {{ namespace }};

public class {{ class_name }}
{
    public string Name { get; set; }
    public int Age { get; set; }
}
```

### Шаг 2: Создайте файл конфигурации

Создайте `Person.yml`:

```yaml
version: "1.0.0"
config:
  namespace: MyProject.Models
  class_name: Person
```

### Шаг 3: Сгенерируйте код

```bash
dotnet run --project ../SapphireCodegen -- -i ./Templates
```

Результат:

```csharp
namespace MyProject.Models;

public class Person
{
    public string Name { get; set; }
    public int Age { get; set; }
}
```

## Генерация с вариантами

### Создайте шаблон валидатора

`Validator.scriban`:

```scriban
namespace {{ namespace }};

public class {{ class_name }}
{
    public bool Validate({{ type }} value)
    {
        return value != null;
    }
}
```

### Создайте конфигурацию вариантов

`Validator.yml`:

```yaml
version: "1.0.0"
config:
  namespace: MyProject.Validators
variants:
  StringValidator:
    type: string
  IntValidator:
    type: int
  DateTimeValidator:
    type: DateTime
```

### Запустите генератор

```bash
dotnet run --project ../SapphireCodegen -- -i ./Templates -v
```

Результат - 3 файла:
- `StringValidator.cs`
- `IntValidator.cs`
- `DateTimeValidator.cs`

## Использование с проектом

### Интеграция в .csproj

Добавьте в ваш `.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <Namespace>MyProject</Namespace>
  </PropertyGroup>
  
  <Target Name="GenerateCode" BeforeTargets="BeforeBuild">
    <Exec Command="dotnet run --project $(SolutionDir)SapphireCodegen -- -i $(ProjectDir)Templates" />
  </Target>
</Project>
```

Теперь код генерируется автоматически при сборке:

```bash
dotnet build
```

## Параметры из проекта

SapphireCodegen автоматически извлекает параметры из `.csproj`:

```xml
<PropertyGroup>
  <RootNamespace>MyProject</RootNamespace>
  <AssemblyName>MyProject.Core</AssemblyName>
</PropertyGroup>
```

Доступны в шаблонах как:

```scriban
namespace {{ root_namespace }}.Generated;

// Assembly: {{ assembly_name }}
```

## Иерархия параметров

Параметры наследуются в следующем порядке:

```
Templates/
├── params.yml                    # Уровень 1: Глобальные
│   namespace: MyProject
│
├── Models/
│   ├── params.yml               # Уровень 2: Папка (переопределяет)
│   │   namespace: MyProject.Models
│   │
│   └── Person.scriban
│       Person.yml               # Уровень 3: Файл (переопределяет)
│       namespace: MyProject.Models.Entities
```

## Подробное логирование

Используйте флаг `-v` для детального лога:

```bash
dotnet run --project SapphireCodegen -- -i ./Templates -v
```

Лог записывается в `codegen.log`:

```
[DEBUG] [IO] Found folder parameters file at Templates/params.yml
[INFO] [Codegen] Generating code in folder: Templates
[INFO] [IO] Found project file at MyProject.csproj
[DEBUG] [IO] Found variant configuration file at Person.yml
[INFO] [Codegen] Compiling variant Person...
```

## Решение проблем

### Ошибка: "Failed to generate code for file"

Проверьте синтаксис шаблона:

```bash
dotnet run --project SapphireCodegen -- -i ./Templates -v
```

Детали ошибки будут в логе.

### Параметры не подставляются

Убедитесь что:
1. Файл `.yml` имеет правильный формат
2. Параметры указаны в секции `config` или `variants`
3. Имена параметров совпадают с шаблоном

### Файлы не генерируются

Проверьте расширение файлов:
- `.scriban` ✅
- `.sbn` ✅
- `.liquid` ❌ (не поддерживается)

## Что дальше?

- [Конфигурация](../configuration/) - полный справочник параметров
- [Написание шаблонов](../writing-templates/) - синтаксис Scriban
- [Варианты](../variants/) - генерация множественных файлов
- [Примеры](../examples/) - практические кейсы
