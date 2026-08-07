---
title: Конфигурация
order: 2
---

# Конфигурация SapphireCodegen

SapphireCodegen использует три уровня конфигурации: параметры модуля (из .csproj), параметры пути (params.yml) и параметры файла (вариантов).

## Параметры командной строки

```bash
dotnet run --project SapphireCodegen -- [OPTIONS]
```

| Опция | Короткий | Описание | Обязательно |
|-------|----------|---------|-------------|
| `--input` | `-i` | Путь к папке для генерации | ✅ Да |
| `--verbose` | `-v` | Подробное логирование | ❌ Нет |

### Примеры

```bash
# Базовая генерация
dotnet run --project SapphireCodegen -- -i ./Templates

# С подробным логом
dotnet run --project SapphireCodegen -- -i ./Templates -v
```

## Параметры модуля (из .csproj)

SapphireCodegen автоматически читает параметры из файла проекта:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <RootNamespace>MyProject</RootNamespace>
    <AssemblyName>MyProject.Core</AssemblyName>
    <TargetFramework>net8.0</TargetFramework>
  </PropertyGroup>
</Project>
```

Доступные переменные в шаблонах:

| Переменная | Источник | Пример значения |
|------------|----------|-----------------|
| `root_namespace` | RootNamespace | `MyProject` |
| `assembly_name` | AssemblyName | `MyProject.Core` |
| `target_framework` | TargetFramework | `net8.0` |

## Параметры пути (params.yml)

Файл `params.yml` в папке устанавливает параметры для всех вложенных файлов.

### Формат

```yaml
# Любые пары ключ-значение
namespace: MyProject.Models
author: John Doe
version: 1.0.0
use_nullable: true
```

### Пример структуры

```
Templates/
├── params.yml
│   namespace: MyProject
│   author: Team
│
├── Models/
│   ├── params.yml           # Переопределяет namespace
│   │   namespace: MyProject.Models
│   │
│   └── Person.scriban
```

В шаблоне `Person.scriban`:

```scriban
// Author: {{ author }}       ← из Templates/params.yml
namespace {{ namespace }};    ← из Models/params.yml (переопределено)
```

## Параметры файла (конфигурация вариантов)

Файл `.yml` рядом с `.scriban` файлом настраивает варианты.

### Базовый формат

```yaml
version: "1.0.0"
config:
  # Параметры для одиночной генерации
  class_name: MyClass
  namespace: MyProject
```

### Формат с вариантами

```yaml
version: "1.0.0"
config:
  # Общие параметры для всех вариантов
  namespace: MyProject.Validators
variants:
  StringValidator:
    type: string
    check_empty: true
  IntValidator:
    type: int
    min_value: 0
```

## Иерархия переопределения

Параметры переопределяются в следующем порядке (последний = высший приоритет):

```
1. Module Parameters (.csproj)
      ↓
2. Path Parameters (params.yml)
      ↓
3. File Config (MyClass.yml → config)
      ↓
4. Variant Parameters (MyClass.yml → variants → VariantName)
```

### Пример

```
.csproj:
  root_namespace: MyProject

Templates/params.yml:
  namespace: MyProject.Generated

Models/params.yml:
  namespace: MyProject.Models

Person.yml:
  config:
    namespace: MyProject.Models.Entities
  variants:
    Admin:
      namespace: MyProject.Models.Admin  ← Финальное значение для Admin
```

## Встроенные переменные

### Автоматические переменные

| Переменная | Описание | Пример значения |
|------------|---------|-----------------|
| `variant_name` | Имя текущего варианта | `StringValidator` |
| `variants` | Список всех вариантов | `["StringValidator", "IntValidator"]` |
| `path` | Путь к папке шаблона | `D:\Templates\Models` |
| `filepath` | Полный путь к выходному файлу | `D:\Templates\Models\Person.cs` |

### Использование в шаблонах

```scriban
// Generated from variant: {{ variant_name }}
// Available variants: {{ variants | array.join ", " }}
// Output path: {{ filepath }}

namespace {{ namespace }};

public class {{ variant_name }}
{
    // ...
}
```

## Примеры конфигураций

### Простая генерация без вариантов

**params.yml:**
```yaml
namespace: MyProject.Models
```

**Person.scriban:**
```scriban
namespace {{ namespace }};

public class Person { }
```

**Результат:** `Person.cs`

### Генерация с вариантами

**Validator.yml:**
```yaml
version: "1.0.0"
config:
  namespace: MyProject.Validators
  base_class: ValidatorBase
variants:
  StringValidator:
    type: string
  IntValidator:
    type: int
```

**Validator.scriban:**
```scriban
namespace {{ namespace }};

public class {{ variant_name }} : {{ base_class }}
{
    public bool Validate({{ type }} value) { }
}
```

**Результат:** 
- `StringValidator.cs`
- `IntValidator.cs`

### Сложная иерархия

```
MyProject/
├── MyProject.csproj
│   <RootNamespace>MyProject</RootNamespace>
│
├── Templates/
│   ├── params.yml
│   │   author: Team
│   │   version: 1.0
│   │
│   ├── Models/
│   │   ├── params.yml
│   │   │   namespace: MyProject.Models
│   │   │
│   │   └── Entity.scriban
│   │       Entity.yml
│   │         config:
│   │           base_class: EntityBase
│   │
│   └── Services/
│       ├── params.yml
│       │   namespace: MyProject.Services
│       │
│       └── Service.scriban
```

В `Entity.scriban`:

```scriban
// Author: {{ author }}           ← Templates/params.yml
// Version: {{ version }}          ← Templates/params.yml
namespace {{ namespace }};         ← Models/params.yml

public class Entity : {{ base_class }}  ← Entity.yml
{
    // Root: {{ root_namespace }}  ← MyProject.csproj
}
```

## Типы данных

### YAML поддерживает:

```yaml
string_value: "Hello"
int_value: 42
bool_value: true
float_value: 3.14
array_value:
  - item1
  - item2
object_value:
  nested_key: nested_value
null_value: null
```

### Доступ в Scriban:

```scriban
{{ string_value }}
{{ int_value }}
{{ bool_value }}
{{ array_value | array.first }}
{{ object_value.nested_key }}
```

## Логирование

### Уровни

| Уровень | Описание |
|---------|---------|
| ERROR | Ошибки генерации |
| WARNING | Предупреждения |
| INFO | Основные операции |
| DEBUG | Детальная информация (только с `-v`) |

### Пример лога

```
[INFO] [Codegen] Starting code generation...
[DEBUG] [IO] Found folder parameters file at Templates/params.yml
[INFO] [IO] Found project file at MyProject.csproj, loading parameters.
[DEBUG] [IO] Found variant configuration file at Person.yml, loading variants.
[INFO] [Codegen] Compiling variant Admin...
[INFO] [Codegen] Compiling variant User...
[INFO] [Codegen] Code generation completed.
```

## Отладка конфигурации

### Проверка параметров

Добавьте в шаблон:

```scriban
/*
DEBUG INFO:
namespace: {{ namespace }}
root_namespace: {{ root_namespace }}
variant_name: {{ variant_name }}
all_variants: {{ variants | array.join ", " }}
*/
```

### Просмотр всех переменных

```scriban
{{ for var in $ }}
// {{ var.key }} = {{ var.value }}
{{ end }}
```
