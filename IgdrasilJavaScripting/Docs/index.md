---
title: IgdrasilJavaScripting - Java и Kotlin для Igdrasil Engine
order: 0
---

**IgdrasilJavaScripting** — это интеграция Java-экосистемы в Igdrasil Engine через `DotJava`, компиляцию `javac`/`kotlinc` и runtime bridge для модулей движка. Пакет поддерживает несколько сценариев: выполнение готовых `.jar`/`.class`, загрузку jar-модулей, запуск Java/Kotlin исходников и string-based scripting pipeline через `JavaSourceEngine`.

## Основные возможности

✅ Выполнение `.jar` и `.class` артефактов  
✅ Загрузка Java-модулей в `JavaEngine`  
✅ Компиляция Java исходников в jar через `JavaCompilation`  
✅ Поддержка Kotlin исходников через `kotlinc`  
✅ Host bridge `igdrasil.scripting.JavaHost` для доступа к модулям Igdrasil  
✅ Выполнение исходников из строки, файла или `Stream`  
✅ String-based adapter `JavaSourceEngine` для общих scripting pipeline  
✅ Асинхронные `Compile` / `Evaluate` / `Execute` API  

## Быстрый старт

```csharp
using IgdrasilEngine.Engine.Scripting.Java;

var engine = new JavaEngine("GameJava");

var result = engine.EvaluateJavaSource(
    """
    package demo;

    public class Script {
        public static Object run() {
            return "Hello from Java";
        }
    }
    """,
    "Script.java");

Console.WriteLine(result);
```

## Архитектура

```
IgdrasilJavaScripting
├── JavaEngine - движок для jar/class/stream/source/file
├── JavaSourceEngine - string-based adapter для scripting pipeline
├── JavaCompilation - компиляция Java/Kotlin исходников в jar/class output
├── JavaExecutable - compiled script wrapper
├── JavaArtifactExecutable - wrapper для jar/class байтов
├── JavaModuleInterface - регистрация значений, функций, классов и enum
├── JavaHostRuntime - CLR bridge для JavaHost.get/has/invoke
└── JavaJarModule - обертка для jar-модулей
```

## Модели выполнения

### 1. Готовые артефакты

Если у вас уже есть `.jar` или `.class`, используйте `JavaEngine` как артефактный runtime:

```csharp
using var stream = File.OpenRead("script.jar");
var result = engine.Evaluate(stream);
```

### 2. Исходники Java/Kotlin

Если нужно выполнить исходник, `JavaEngine` сначала компилирует его через `JavaCompilation`, а затем запускает как jar:

```csharp
var result = engine.EvaluateJavaSource(
    """
    package demo;

    public class Calc {
        public static Object run() {
            return 2 + 2;
        }
    }
    """,
    "Calc.java");
```

### 3. String-based snippets

Если общий код ожидает `IScriptEngine<object, string, JavaModuleInterface>`, используйте `JavaSourceEngine`:

```csharp
var sourceEngine = new JavaSourceEngine("GameJava");
var result = sourceEngine.Evaluate("""1 + 2 + 3""");
Console.WriteLine(result); // 6
```

## JavaEngine

`JavaEngine` — основной runtime для Java-артефактов и source-based запуска.

### Выполнение jar/class через Stream

```csharp
using var jarStream = File.OpenRead("mod.jar");
var result = engine.Evaluate(jarStream);
```

### Выполнение Java исходника

```csharp
var result = engine.EvaluateJavaSource(
    """
    package demo;

    public class HostAccess {
        public static Object run() {
            return igdrasil.scripting.JavaHost.get("HelloWorld.greet");
        }
    }
    """,
    "HostAccess.java");
```

### Выполнение Java файла

```csharp
var result = engine.EvaluateJavaFile("Scripts/HostAccess.java");
```

### Компиляция в reusable script

```csharp
var script = engine.CompileJavaSource(
    """
    package demo;

    public class Counter {
        public static Object run() {
            return 42;
        }
    }
    """,
    "Counter.java");

var result = script.Evaluate();
```

## JavaSourceEngine

`JavaSourceEngine` нужен для интеграции с общими системами, которые работают со строковыми скриптами.

### Выполнение snippet-выражения

```csharp
var sourceEngine = new JavaSourceEngine("GameJava");
var result = sourceEngine.Evaluate("""igdrasil.scripting.JavaHost.get("HelloWorld.greet")""");
```

### Выполнение snippet-инструкции

```csharp
sourceEngine.Execute("""igdrasil.scripting.JavaHost.invoke("HelloWorld.greetFun")""");
```

### Выполнение полного compilation unit

Если в строке уже лежит полноценный Java source, `JavaSourceEngine` распознает это и выполнит как compilation unit:

```csharp
var result = sourceEngine.Evaluate(
    """
    package demo;

    public class Script {
        public static Object run() {
            return "full source";
        }
    }
    """);
```

## JavaCompilation

`JavaCompilation` — отдельный статический фасад для компиляции, если вы хотите отделить build step от runtime step.

### Компиляция Java source

```csharp
var compilation = JavaCompilation.CompileJavaSource(
    """
    package demo;

    public class BuildOnly {
        public static Object run() {
            return "artifact";
        }
    }
    """,
    "BuildOnly.java");

using var artifact = compilation.OpenReadStream();
var result = engine.Evaluate(artifact);
```

### Компиляция Java файла

```csharp
var compilation = JavaCompilation.CompileJavaFile("Scripts/BuildOnly.java");
Console.WriteLine(compilation.OutputPath);
```

### Компиляция Kotlin source

```csharp
var compilation = JavaCompilation.CompileKotlinSource(
    """
    package demo

    object KotlinScript {
        @JvmStatic
        fun run(): Any? = "Hello from Kotlin"
    }
    """,
    "KotlinScript.kt");
```

## Host bridge

Во время выполнения Java-код может обращаться к зарегистрированным модулям Igdrasil через `igdrasil.scripting.JavaHost`.

### Доступные методы

- `JavaHost.get(path)` — получить значение модуля
- `JavaHost.has(path)` — проверить наличие значения
- `JavaHost.invoke(path, args...)` — вызвать функцию модуля

### Пример

```csharp
engine.RegisterModule(new HelloWorldModule<JavaModuleInterface>());

var result = engine.EvaluateJavaSource(
    """
    package demo;

    public class HostScript {
        public static Object run() {
            if (igdrasil.scripting.JavaHost.has("HelloWorld.greet")) {
                return igdrasil.scripting.JavaHost.get("HelloWorld.greet");
            }

            return null;
        }
    }
    """,
    "HostScript.java");
```

## Модули

### Регистрация модуля

```csharp
public class HelloWorldModule : Module<JavaModuleInterface>
{
    public override string Name => "HelloWorld";

    public override void Initialize(JavaModuleInterface moduleInterface)
    {
        moduleInterface.RegisterValue("greet", "[TEXT] Hello, World!");
        moduleInterface.RegisterFunction("greetFun", () => Console.WriteLine("[FUNCTION] Hello, World!"));
    }
}

engine.RegisterModule(new HelloWorldModule());
```

### Использование из Java

```java
package demo;

public class Script {
    public static Object run() {
        igdrasil.scripting.JavaHost.invoke("HelloWorld.greetFun");
        return igdrasil.scripting.JavaHost.get("HelloWorld.greet");
    }
}
```

## Загрузка jar-модулей

`JavaEngine` умеет загружать jar как модуль и публиковать его типы, assembly и ресурсы.

```csharp
using var jarStream = File.OpenRead("mod.jar");
var buildResult = engine.LoadModule("InventoryMod", jarStream);

var assembly = engine.GetValue<Assembly>("InventoryMod.assembly");
var resource = engine.GetValue<byte[]>("InventoryMod.resources.META-INF.MANIFEST.MF");
```

После загрузки доступны:

- `ModuleName.assembly`
- `ModuleName.<FullTypeName>`
- `ModuleName.resources.<ResourcePath>`
- `ModuleName.compiledMethods`
- `ModuleName.failedMethods`

## Entry point resolution

При выполнении jar/class движок ищет entry point в таком порядке:

1. `Main-Class` из `META-INF/MANIFEST.MF`
2. статические методы `main(string[])`
3. статические методы `main()`, `run()`, `evaluate()` и их PascalCase-варианты

Если entry point не найден, `Evaluate(...)` возвращает `JavaJarAssemblyBuildResult`.

## Асинхронное выполнение

```csharp
var result = await engine.EvaluateJavaSourceAsync(
    """
    package demo;

    public class AsyncScript {
        public static Object run() {
            return "async";
        }
    }
    """,
    "AsyncScript.java");
```

## Ограничения

- `JavaEngine` не реализует полноценную JVM и не поддерживает весь Java runtime.
- JNI сейчас не является частью runtime-модели.
- `kotlinc` должен быть установлен отдельно, если нужен Kotlin pipeline.
- Некоторые экзотические bytecode-paths могут требовать дополнительной реализации в `DotJava`.
- `JavaSourceEngine` ориентирован на короткие string-based сценарии и интеграционные pipeline, а не на полноценную замену jar/file execution.

## Рекомендации по использованию

- Используйте `JavaEngine`, если у вас есть `.jar`, `.class`, `Stream` или файловый source pipeline.
- Используйте `JavaSourceEngine`, если код должен интегрироваться в API, ожидающий `string`-скрипты.
- Используйте `JavaCompilation`, если build step нужно отделить от execution step.
- Для доступа к модулям Igdrasil из Java всегда используйте `igdrasil.scripting.JavaHost`.

## Обработка ошибок

```csharp
using IgdrasilEngine.Engine.Scripting.Exceptions;

try
{
    engine.EvaluateJavaFile("Scripts/Broken.java");
}
catch (ScriptCompilationException ex)
{
    Console.WriteLine(ex.Message);
    Console.WriteLine(ex.DiagnosticInfo);
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}
```
