---
title: DotJava - JVM bytecode runtime для .NET
order: 0
---

**DotJava** — это библиотека для чтения Java bytecode, разбора `.class` / `.jar` артефактов и трансляции JVM-инструкций в исполняемые CLR-конструкции через `System.Reflection.Emit`. Она является низкоуровневой основой для `IgdrasilJavaScripting`, но может использоваться и отдельно как bytecode/runtime слой.

## Основные возможности

✅ Разбор `.class` файлов  
✅ Чтение constant pool и bootstrap methods  
✅ Загрузка `.jar` архивов  
✅ Построение динамической CLR assembly из Java-классов  
✅ Резолв Java-типов, полей и методов в CLR runtime  
✅ Трансляция JVM bytecode в `DynamicMethod`  
✅ Базовая поддержка `invokedynamic`, lambda-адаптеров и string concat runtime  
✅ Reflective fallback для методов, которые не были переведены напрямую  

## Быстрый старт

### Разобрать `.class`

```csharp
using DotJava;

var bytes = File.ReadAllBytes("Example.class");
var classFile = JavaClassFile.Parse(bytes);

Console.WriteLine(classFile.ThisClassName);
Console.WriteLine(classFile.MajorVersion);
Console.WriteLine(classFile.Methods.Count);
```

### Открыть `.jar`

```csharp
using DotJava;

var archive = JavaJarArchive.Open("example.jar");

foreach (var (internalName, classFile) in archive.Classes)
{
    Console.WriteLine(internalName);
}
```

### Построить CLR assembly

```csharp
using DotJava;

var archive = JavaJarArchive.Open("example.jar");
var builder = new JavaJarAssemblyBuilder();
var result = builder.BuildAssembly(archive, "Example.DynamicAssembly");

Console.WriteLine(result.Assembly.FullName);
Console.WriteLine(result.Types.Count);
Console.WriteLine(result.CompiledMethods.Count);
```

## Архитектура

```
DotJava
├── JavaClassFile - модель и parser для .class
├── JavaConstantPool - constant pool и member references
├── JavaJarArchive - загрузка .jar и ресурсов
├── JavaJarAssemblyBuilder - построение CLR assembly
├── JavaTranslator - перевод bytecode в DynamicMethod
├── ReflectionJavaRuntimeResolver - bridge Java descriptors -> CLR types/members
├── JavaCompiledMethodDispatcher - runtime dispatch для скомпилированных методов
├── JavaInvokeDynamicRuntime - runtime support для invokedynamic
└── JavaRuntimeHelpers - helper-операции для translated IL
```

## JavaClassFile

`JavaClassFile` представляет разобранный `.class` файл:

```csharp
var classFile = JavaClassFile.Parse(File.ReadAllBytes("Example.class"));

Console.WriteLine(classFile.ThisClassName);
Console.WriteLine(classFile.SuperClassName);
Console.WriteLine(classFile.AccessFlags);
```

Доступны:

- `MinorVersion`
- `MajorVersion`
- `ConstantPool`
- `AccessFlags`
- `ThisClassName`
- `SuperClassName`
- `Fields`
- `Methods`
- `BootstrapMethods`

### Методы и поля

```csharp
foreach (var method in classFile.Methods)
{
    Console.WriteLine($"{method.Name} {method.Descriptor}");
}

foreach (var field in classFile.Fields)
{
    Console.WriteLine($"{field.Name} {field.Descriptor}");
}
```

## Constant Pool

`JavaConstantPool` — основа для разрешения имён, дескрипторов, констант и member references.

Примеры полезных операций:

```csharp
var pool = classFile.ConstantPool;
var className = pool.GetClassName(classFile.ThisClassIndex);
var rawConstant = pool.ResolveRawConstant(1);
```

Поддерживаются типы:

- `JavaUtf8Info`
- `JavaIntegerInfo`
- `JavaFloatInfo`
- `JavaLongInfo`
- `JavaDoubleInfo`
- `JavaClassInfo`
- `JavaStringInfo`
- `JavaFieldrefInfo`
- `JavaMethodrefInfo`
- `JavaInterfaceMethodrefInfo`
- `JavaNameAndTypeInfo`
- `JavaMethodHandleInfo`
- `JavaMethodTypeInfo`
- `JavaInvokeDynamicInfo`
- `JavaModuleInfo`
- `JavaPackageInfo`

## JavaJarArchive

`JavaJarArchive` загружает классы и ресурсы из `.jar`:

```csharp
var archive = JavaJarArchive.Open("mod.jar");

Console.WriteLine(archive.Classes.Count);
Console.WriteLine(archive.Resources.Count);
```

### Создание вручную

Можно собрать archive вручную, например для одного `.class`:

```csharp
var classFile = JavaClassFile.Parse(File.ReadAllBytes("Example.class"));

var archive = JavaJarArchive.Create(
    new Dictionary<string, JavaClassFile>
    {
        [classFile.ThisClassName] = classFile
    });
```

## JavaJarAssemblyBuilder

`JavaJarAssemblyBuilder` создаёт динамическую CLR assembly из `JavaJarArchive`.

```csharp
var builder = new JavaJarAssemblyBuilder();
var result = builder.BuildAssembly(
    archive,
    "Game.JavaAssembly",
    new ReflectionJavaRuntimeResolver());
```

### Результат сборки

`JavaJarAssemblyBuildResult` содержит:

- `Assembly` — созданная dynamic assembly
- `Types` — Java internal name -> CLR `Type`
- `Resources` — ресурсы из jar
- `CompiledMethods` — успешно переведённые методы
- `FailedMethods` — методы, перевод которых завершился ошибкой

```csharp
foreach (var methodKey in result.CompiledMethods)
{
    Console.WriteLine(methodKey);
}

foreach (var (methodKey, error) in result.FailedMethods)
{
    Console.WriteLine($"{methodKey}: {error.Message}");
}
```

## JavaTranslator

`JavaTranslator` переводит `JavaMethodDefinition` в `DynamicMethod`.

```csharp
var resolver = new ReflectionJavaRuntimeResolver();
var translator = new JavaTranslator();

var method = classFile.Methods.First(m => m.Name == "run");
var dynamicMethod = translator.TranslateMethod(classFile, method, resolver);
```

На уровне translation pipeline происходят:

1. разбор JVM-инструкций
2. моделирование operand stack и locals
3. создание IL через `ILGenerator`
4. регистрация branch labels
5. runtime-binding для method/field/type resolution

## Runtime Resolver

`IJavaRuntimeResolver` определяет, как Java runtime-сущности сопоставляются CLR runtime-сущностям.

Основные методы:

- `ResolveConstant(...)`
- `ResolveClassType(...)`
- `ResolveField(...)`
- `ResolveMethod(...)`
- `ResolveInvokeDynamicMethod(...)`
- `ResolvePrimitiveArrayType(...)`
- `ResolveDescriptorType(...)`

### ReflectionJavaRuntimeResolver

Стандартная реализация `ReflectionJavaRuntimeResolver` умеет:

- сопоставлять базовые Java-объекты и примитивы CLR-типам
- резолвить поля и методы через reflection
- регистрировать собственные type aliases
- регистрировать invokedynamic targets

```csharp
var resolver = new ReflectionJavaRuntimeResolver();
resolver.RegisterType("java/lang/String", typeof(string));
resolver.RegisterType("my/runtime/HostApi", typeof(MyHostApi));
```

## Descriptors

`JavaDescriptorParser` разбирает field/method descriptors JVM.

```csharp
var fieldDescriptor = JavaDescriptorParser.ParseFieldDescriptor("Ljava/lang/String;");
var methodDescriptor = JavaDescriptorParser.ParseMethodDescriptor("(ILjava/lang/String;)V");
```

`JavaTypeDescriptor` и `JavaMethodDescriptor` можно использовать для собственного runtime mapping.

## invokedynamic и functional adapters

В `DotJava` есть runtime-слой для части `invokedynamic` сценариев:

- string concatenation recipes
- lambda/metafactory bindings
- функциональные Java-интерфейсы (`Function`, `Supplier`, `Consumer`, `Predicate` и др.)

Публичные точки:

- `JavaInvokeDynamicRuntime`
- `JavaCompiledMethodDispatcher`
- интерфейсы `IJavaFunction`, `IJavaSupplier`, `IJavaConsumer`, `IJavaPredicate`, `IJavaBiFunction` и др.

## Runtime Helpers

`JavaRuntimeHelpers` содержит CLR-реализации операций, которые неудобно выразить напрямую bytecode-to-IL mapping’ом:

- `AllocateUninitializedObject`
- `LongCompare`
- `FloatCompareLess`
- `FloatCompareGreater`
- `DoubleCompareLess`
- `DoubleCompareGreater`
- `CreateJaggedArray`
- `InvokeDynamicStringConcat`

## Поддерживаемые сценарии

`DotJava` хорошо подходит для:

- разбора `.class` и `.jar`
- построения dynamic CLR assembly
- embedding Java bytecode runtime в .NET-приложение
- интеграции host API через custom resolver
- исследования и тестирования JVM bytecode на стороне .NET

## Ограничения

- Это не полноценная JVM и не JIT-компилятор HotSpot.
- Поддержка bytecode-инструкций всё ещё ограничена реализацией translator’а.
- Некоторые сценарии `invokedynamic`, reflection-heavy paths и нестандартные runtime-зависимости могут требовать дополнительного bridge-кода.
- JNI и полноценный Java standard library runtime не являются целями самого `DotJava`.

## Рекомендации по использованию

- Используйте `JavaClassFile`, если вам нужен анализ `.class`.
- Используйте `JavaJarArchive`, если источник — `.jar`.
- Используйте `JavaJarAssemblyBuilder`, если хотите получить CLR assembly.
- Используйте `ReflectionJavaRuntimeResolver` как базовую реализацию и расширяйте её через `RegisterType(...)`.
- Используйте `FailedMethods` из `JavaJarAssemblyBuildResult` как основной диагностический источник, если translation не завершился полностью.

## Обработка ошибок

```csharp
try
{
    var archive = JavaJarArchive.Open("broken.jar");
    var result = new JavaJarAssemblyBuilder().BuildAssembly(archive, "Broken.Dynamic");
}
catch (InvalidDataException ex)
{
    Console.WriteLine($"Invalid class/jar: {ex.Message}");
}
catch (TypeLoadException ex)
{
    Console.WriteLine($"Type materialization failed: {ex.Message}");
}
catch (NotSupportedException ex)
{
    Console.WriteLine($"Unsupported bytecode/runtime path: {ex.Message}");
}
```
