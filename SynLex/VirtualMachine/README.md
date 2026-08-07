# Унифицированная виртуальная машина SynLex

## Обзор

Унифицированная виртуальная машина (VM) SynLex - это настраиваемый механизм выполнения инструкций, который работает так же, как и `Evaluator<T>` для преобразования AST. Она использует систему правил для выполнения операций и может быть легко расширена.

## Архитектура

### Основные компоненты

- **`VirtualMachine`** - базовая VM для выполнения инструкций
- **`VirtualMachine<T>`** - типизированная VM с преобразованием результатов
- **`IVMExecutionRule`** - интерфейс для правила выполнения инструкции
- **`VMExecutionContext`** - контекст с состоянием стека и переменных
- **`VMBuiltinRules`** - встроенные правила для типичных операций

### Система правил

Каждое правило реализует `IVMExecutionRule` и определяет:
1. `CanExecute(instruction)` - может ли правило обработать инструкцию
2. `Execute(instruction, context)` - выполнить инструкцию в контексте

```csharp
public interface IVMExecutionRule
{
    bool CanExecute(Instruction instruction);
    VMExecutionResult Execute(Instruction instruction, VMExecutionContext context);
}
```

## Встроенные правила

VM поставляется с 14+ встроенными правилами:

| Правило | Операция |
|---------|----------|
| `PushRule()` | Загружает значение на стек |
| `PopRule()` | Удаляет значение со стека |
| `DupRule()` | Дублирует верхнее значение |
| `SwapRule()` | Меняет местами два верхних значения |
| `AddRule()` | Складывает два верхних числа |
| `SubRule()` | Вычитает два верхних числа |
| `MulRule()` | Умножает два верхних числа |
| `DivRule()` | Делит два верхних числа |
| `ModRule()` | Остаток от деления |
| `NegRule()` | Унарный минус |
| `LoadRule()` | Загружает переменную |
| `StoreRule()` | Сохраняет в переменную |
| `JumpRule()` | Безусловный переход |
| `JumpIfRule()` | Условный переход |

## Примеры использования

### Базовый пример

```csharp
var vm = new VirtualMachine()
    .AddRule(VMBuiltinRules.PushRule())
    .AddRule(VMBuiltinRules.AddRule())
    .AddRule(VMBuiltinRules.MulRule());

var code = new List<Instruction>
{
    new(OpCode.Push, 10),
    new(OpCode.Push, 5),
    new(OpCode.Add),      // 15
    new(OpCode.Push, 2),
    new(OpCode.Mul)       // 30
};

var result = vm.Execute(code);
Console.WriteLine(result.Value); // Output: 30
```

### Кастомное правило

```csharp
var squareRule = new SimpleVMExecutionRule(
    OpCode.Mul,
    (instruction, context) =>
    {
        var a = Convert.ToDouble(context.Stack.Pop());
        context.Stack.Push(a * a);
        return new VMExecutionResult(true);
    });

var vm = new VirtualMachine()
    .AddRule(VMBuiltinRules.PushRule())
    .AddRule(squareRule);
```

### Типизированная VM

```csharp
var vm = new VirtualMachine<string>()
    .AddRule(VMBuiltinRules.PushRule())
    .AddRule(VMBuiltinRules.AddRule())
    .SetResultConverter(value => $"Результат: {value}");

var result = vm.Execute(code);
Console.WriteLine(result.Value); // "Результат: 50"
```

### Работа с контекстом

```csharp
var context = new VMExecutionContext
{
    Code = code
};
context.UserContext["operationName"] = "Calculate";

var vm = new VirtualMachine()
    .AddRule(VMBuiltinRules.PushRule());

var result = vm.ExecuteWithContext(context);
```

## Сравнение с Evaluator<T>

Хотя `Evaluator<T>` и `VirtualMachine` служат разным целям, они имеют похожую архитектуру:

| Компонент | Evaluator<T> | VirtualMachine |
|-----------|-------------|-----------------|
| Входные данные | AbstractSyntaxTree | List<Instruction> |
| Обработка | ICompilerRule<T> | IVMExecutionRule |
| Результат | T | object/T |
| Контекст | CompilerContext | VMExecutionContext |

## Интеграция с BytecodeCompiler

VM работает с bytecode, сгенерированным `BytecodeCompiler`:

```csharp
// Компилируем AST в bytecode
var compiler = new BytecodeCompiler();
var instructions = compiler.CompileNode(ast);

// Выполняем bytecode на VM
var vm = new VirtualMachine()
    .AddRule(VMBuiltinRules.PushRule())
    .AddRule(VMBuiltinRules.AddRule());

var result = vm.Execute(instructions);
```

## Создание пользовательских правил

### Простое правило

```csharp
var customRule = new SimpleVMExecutionRule(
    OpCode.CustomOp,
    (instruction, context) =>
    {
        // Реализация операции
        return new VMExecutionResult(success: true);
    });
```

### Наследование OpCodeExecutionRule

```csharp
public class PowerRule : OpCodeExecutionRule
{
    protected override OpCode TargetOpCode => OpCode.Mul; // Используем Mul как Power

    public override VMExecutionResult Execute(Instruction instruction, VMExecutionContext context)
    {
        var exponent = Convert.ToInt32(context.Stack.Pop());
        var baseValue = Convert.ToDouble(context.Stack.Pop());
        context.Stack.Push(Math.Pow(baseValue, exponent));
        return new VMExecutionResult(true);
    }
}

vm.AddRule(new PowerRule());
```

## Обработка ошибок

```csharp
var result = vm.Execute(code);

if (!result.Success)
{
    Console.WriteLine($"Ошибка: {result.Error}");
}
```

## Расширяемость

VM легко расширяется для:

- **Новых операций** - просто добавьте правило
- **Отладки** - используйте `SetDefaultHandler()` для логирования
- **Оптимизации** - переопределите встроенные правила
- **Интеграции** - используйте `VMExecutionContext.UserContext` для данных

## Файлы

- `VirtualMachine.cs` - основные классы VM
- `IVMExecutionRule.cs` - интерфейсы и базовые классы
- `VMBuiltinRules.cs` - встроенные правила
- `Instruction.cs` - модель инструкции и OpCode

## Тесты

Примеры использования и тесты находятся в `EngineUnitTests/SynLexTests.cs` в разделе `#region VirtualMachine Unified Tests`.

## Заключение

Унифицированная VM обеспечивает гибкий и расширяемый способ выполнения кода, построенный на той же философии правил, что и `Evaluator<T>`. Это позволяет создавать как простые интерпретаторы, так и сложные системы обработки инструкций.
