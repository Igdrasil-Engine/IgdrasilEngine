# Унифицированная виртуальная машина (Unified VM)

## Описание

Унифицированная виртуальная машина SynLex - это полностью настраиваемый механизм выполнения инструкций, который работает по той же философии правил, что и `Evaluator<T>`.

**Основная идея**: Вместо того чтобы встраивать логику выполнения каждой инструкции в VM, логика инкапсулирована в настраиваемых правилах (`IVMExecutionRule`), которые можно легко расширять, переопределять или заменять.

## Архитектура

```
┌─────────────────────────────────────────────────────────┐
│  Унифицированная виртуальная машина                     │
├─────────────────────────────────────────────────────────┤
│                                                         │
│  VirtualMachine                                         │
│  ├── List<IVMExecutionRule>  (правила)                 │
│  ├── VMExecutionContext      (контекст)                │
│  └── Execute()               (цикл выполнения)         │
│                                                         │
│  VirtualMachine<T>                                     │
│  ├── VirtualMachine          (обер)                    │
│  ├── Func<object?, T>        (конвертер результата)    │
│  └── Execute<T>()            (типизированное выполнение) │
│                                                         │
└─────────────────────────────────────────────────────────┘
```

## Компоненты

### 1. VirtualMachine - базовая VM

```csharp
public class VirtualMachine
{
    private readonly List<IVMExecutionRule> _rules;
    
    public VirtualMachine AddRule(IVMExecutionRule rule);
    public VirtualMachine SetDefaultHandler(...);
    public VMExecutionResult Execute(List<Instruction> code);
    public VMExecutionResult ExecuteWithContext(VMExecutionContext context);
}
```

### 2. IVMExecutionRule - правило выполнения

```csharp
public interface IVMExecutionRule
{
    bool CanExecute(Instruction instruction);
    VMExecutionResult Execute(Instruction instruction, VMExecutionContext context);
}
```

Три способа реализации:

#### Простое правило (SimpleVMExecutionRule)
```csharp
var addRule = new SimpleVMExecutionRule(
    OpCode.Add,
    (instruction, context) => {
        var b = context.Stack.Pop();
        var a = context.Stack.Pop();
        context.Stack.Push((double)a + (double)b);
        return new VMExecutionResult(true);
    });
```

#### Базовый класс (OpCodeExecutionRule)
```csharp
public class AddRule : OpCodeExecutionRule
{
    protected override OpCode TargetOpCode => OpCode.Add;
    
    public override VMExecutionResult Execute(Instruction instr, VMExecutionContext ctx)
    {
        var b = Convert.ToDouble(ctx.Stack.Pop());
        var a = Convert.ToDouble(ctx.Stack.Pop());
        ctx.Stack.Push(a + b);
        return new VMExecutionResult(true);
    }
}
```

#### Встроенные правила (VMBuiltinRules)
```csharp
vm.AddRule(VMBuiltinRules.PushRule())
  .AddRule(VMBuiltinRules.AddRule())
  .AddRule(VMBuiltinRules.MulRule());
```

### 3. VMExecutionContext - контекст выполнения

```csharp
public class VMExecutionContext
{
    public int InstructionPointer { get; set; }
    public Stack<object> Stack { get; }
    public Dictionary<string, object> Variables { get; }
    public Dictionary<string, object> UserContext { get; }
    public List<Instruction> Code { get; set; }
}
```

### 4. VMExecutionResult - результат выполнения

```csharp
public record VMExecutionResult(
    bool Success,
    object? Value = null,
    string? Error = null);

public record VMExecutionResult<T>(
    bool Success,
    T? Value = default,
    string? Error = null);
```

## Встроенные правила

| Правило | OpCode | Описание |
|---------|--------|---------|
| `PushRule()` | Push | Загружает значение на стек |
| `PopRule()` | Pop | Удаляет верхний элемент |
| `DupRule()` | Dup | Дублирует верхний элемент |
| `SwapRule()` | Swap | Меняет местами 2 верхних элемента |
| `AddRule()` | Add | Складывает два верхних числа |
| `SubRule()` | Sub | Вычитает два верхних числа |
| `MulRule()` | Mul | Умножает два верхних числа |
| `DivRule()` | Div | Делит два верхних числа |
| `ModRule()` | Mod | Остаток от деления |
| `NegRule()` | Neg | Унарный минус |
| `LoadRule()` | Load | Загружает переменную |
| `StoreRule()` | Store | Сохраняет в переменную |
| `JumpRule()` | Jump | Безусловный переход |
| `JumpIfRule()` | JumpIf | Условный переход |

## Примеры использования

### Пример 1: Базовая арифметика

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
Console.WriteLine(result.Value);  // Output: 30
```

### Пример 2: Работа с переменными

```csharp
var vm = new VirtualMachine()
    .AddRule(VMBuiltinRules.PushRule())
    .AddRule(VMBuiltinRules.StoreRule())
    .AddRule(VMBuiltinRules.LoadRule())
    .AddRule(VMBuiltinRules.AddRule());

var code = new List<Instruction>
{
    new(OpCode.Push, 10),
    new(OpCode.Store, "x"),
    new(OpCode.Push, 20),
    new(OpCode.Store, "y"),
    new(OpCode.Load, "x"),
    new(OpCode.Load, "y"),
    new(OpCode.Add)
};

var result = vm.Execute(code);
Console.WriteLine(result.Value);  // Output: 30
```

### Пример 3: Типизированный результат

```csharp
var vm = new VirtualMachine<string>()
    .AddRule(VMBuiltinRules.PushRule())
    .AddRule(VMBuiltinRules.AddRule())
    .SetResultConverter(val => $"Result: {val}");

var result = vm.Execute(code);
Console.WriteLine(result.Value);  // "Result: 50"
```

### Пример 4: Кастомное правило

```csharp
// Правило для возведения в квадрат
var squareRule = new SimpleVMExecutionRule(
    OpCode.Mul,
    (instruction, context) =>
    {
        var val = Convert.ToDouble(context.Stack.Pop());
        context.Stack.Push(val * val);
        return new VMExecutionResult(true);
    });

var vm = new VirtualMachine()
    .AddRule(VMBuiltinRules.PushRule())
    .AddRule(squareRule);

var code = new List<Instruction>
{
    new(OpCode.Push, 5),
    new(OpCode.Mul)  // 25
};

var result = vm.Execute(code);
```

### Пример 5: С контекстом выполнения

```csharp
var context = new VMExecutionContext
{
    Code = code
};
context.UserContext["name"] = "MyOperation";

var vm = new VirtualMachine()
    .AddRule(VMBuiltinRules.PushRule());

var result = vm.ExecuteWithContext(context);
Console.WriteLine($"Operation: {context.UserContext["name"]}");
```

## Сравнение с традиционной VM

### Традиционная VM
```csharp
switch(instruction.OpCode)
{
    case OpCode.Add:
        // Реализация Add
        break;
    case OpCode.Sub:
        // Реализация Sub
        break;
    // ... много case'ов
}
```

**Проблемы:**
- Монолитный код
- Сложно расширять
- Сложно тестировать отдельные операции

### Унифицированная VM (SynLex)
```csharp
vm.AddRule(VMBuiltinRules.AddRule())
  .AddRule(VMBuiltinRules.SubRule());
```

**Преимущества:**
- Модульная архитектура
- Легко расширять новыми правилами
- Каждое правило можно тестировать отдельно
- Можно заменять встроенные правила

## Интеграция с цепочкой компиляции

```
Текст → Лексер → Токены → Парсер → AST
                                      ↓
                              BytecodeCompiler
                                      ↓
                          List<Instruction>
                                      ↓
                         Unified VirtualMachine
                                      ↓
                                  Результат
```

```csharp
// Компилируем AST в bytecode
var compiler = new BytecodeCompiler();
var instructions = compiler.CompileNode(ast);

// Выполняем на VM
var vm = new VirtualMachine()
    .AddRule(VMBuiltinRules.PushRule())
    .AddRule(VMBuiltinRules.AddRule());

var result = vm.Execute(instructions);
```

## Обработка ошибок

```csharp
var result = vm.Execute(code);

if (!result.Success)
{
    Console.WriteLine($"Error: {result.Error}");
}
```

## Создание расширенного правила

```csharp
public class PowerRule : OpCodeExecutionRule
{
    protected override OpCode TargetOpCode => OpCode.Mul;

    public override VMExecutionResult Execute(
        Instruction instruction, 
        VMExecutionContext context)
    {
        if (context.Stack.Count < 2)
            return new VMExecutionResult(false, null, "Need 2 values");

        try
        {
            var exponent = Convert.ToInt32(context.Stack.Pop());
            var baseValue = Convert.ToDouble(context.Stack.Pop());
            var result = Math.Pow(baseValue, exponent);
            context.Stack.Push(result);
            return new VMExecutionResult(true);
        }
        catch (Exception ex)
        {
            return new VMExecutionResult(false, null, ex.Message);
        }
    }
}

// Использование
vm.AddRule(new PowerRule());
```

## Философия дизайна

1. **Правила вместо switch/case** - Каждая операция инкапсулирована в правило
2. **Композиция вместо наследования** - VM строится путем добавления правил
3. **Расширяемость** - Легко добавлять новые операции без изменения ядра
4. **Типизация** - `VirtualMachine<T>` для типизированных результатов
5. **Контекст** - `VMExecutionContext` для доступа к состоянию и пользовательским данным

## Файлы

- `VirtualMachine.cs` - основные классы VM
- `IVMExecutionRule.cs` - интерфейсы и базовые классы правил
- `VMBuiltinRules.cs` - встроенные правила (14+ операций)
- `Instruction.cs` - модель инструкции и OpCode enum

## Тесты

Примеры использования в [SynLexTests.cs](../../EngineUnitTests/SynLexTests.cs):
- `UnifiedVirtualMachine_ExecutesWithBuiltinRules`
- `UnifiedVirtualMachine_WithCustomRule`
- `UnifiedVirtualMachine_WithVariables`
- `UnifiedVirtualMachine_Generic_WithConverter`
- `UnifiedVirtualMachine_WithContext`
- `UnifiedVM_Example_*` (интеграционные примеры)

## Заключение

Унифицированная VM обеспечивает:

✅ **Гибкость** - настраиваемая система правил  
✅ **Модульность** - каждое правило - отдельный класс  
✅ **Расширяемость** - добавляйте правила без изменения ядра  
✅ **Тестируемость** - каждое правило можно тестировать отдельно  
✅ **Универсальность** - работает с любым bytecode  
✅ **Простота** - интуитивный API AddRule() и Execute()  

Это позволяет создавать как простые интерпретаторы, так и сложные системы обработки инструкций, все с одной и той же архитектурой.
