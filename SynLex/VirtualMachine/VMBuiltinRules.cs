namespace SynLex.VirtualMachine;

/// <summary>
/// Встроенные правила выполнения для типичных операций
/// </summary>
public static class VMBuiltinRules
{
    /// <summary>
    /// Правило для Push - загружает значение на стек
    /// </summary>
    public static IVMExecutionRule PushRule() => new SimpleVMExecutionRule(
        OpCode.Push,
        (instruction, context) =>
        {
            context.Stack.Push(instruction.Operands[0]);
            return new VMExecutionResult(true);
        });

    /// <summary>
    /// Правило для Pop - удаляет значение со стека
    /// </summary>
    public static IVMExecutionRule PopRule() => new SimpleVMExecutionRule(
        OpCode.Pop,
        (instruction, context) =>
        {
            if (context.Stack.Count == 0)
                return new VMExecutionResult(false, null, "Stack is empty");
            context.Stack.Pop();
            return new VMExecutionResult(true);
        });

    /// <summary>
    /// Правило для Dup - дублирует верхнее значение стека
    /// </summary>
    public static IVMExecutionRule DupRule() => new SimpleVMExecutionRule(
        OpCode.Dup,
        (instruction, context) =>
        {
            if (context.Stack.Count == 0)
                return new VMExecutionResult(false, null, "Stack is empty");
            context.Stack.Push(context.Stack.Peek());
            return new VMExecutionResult(true);
        });

    /// <summary>
    /// Правило для Swap - меняет местами два верхних значения стека
    /// </summary>
    public static IVMExecutionRule SwapRule() => new SimpleVMExecutionRule(
        OpCode.Swap,
        (instruction, context) =>
        {
            if (context.Stack.Count < 2)
                return new VMExecutionResult(false, null, "Stack has less than 2 elements");
            
            var a = context.Stack.Pop();
            var b = context.Stack.Pop();
            context.Stack.Push(a);
            context.Stack.Push(b);
            return new VMExecutionResult(true);
        });

    /// <summary>
    /// Правило для Add - складывает два верхних числа на стеке
    /// </summary>
    public static IVMExecutionRule AddRule() => new SimpleVMExecutionRule(
        OpCode.Add,
        (instruction, context) =>
        {
            if (context.Stack.Count < 2)
                return new VMExecutionResult(false, null, "Stack has less than 2 elements");
            
            try
            {
                var b = Convert.ToDouble(context.Stack.Pop());
                var a = Convert.ToDouble(context.Stack.Pop());
                context.Stack.Push(a + b);
                return new VMExecutionResult(true);
            }
            catch (Exception ex)
            {
                return new VMExecutionResult(false, null, $"Add failed: {ex.Message}");
            }
        });

    /// <summary>
    /// Правило для Sub - вычитает два верхних числа на стеке
    /// </summary>
    public static IVMExecutionRule SubRule() => new SimpleVMExecutionRule(
        OpCode.Sub,
        (instruction, context) =>
        {
            if (context.Stack.Count < 2)
                return new VMExecutionResult(false, null, "Stack has less than 2 elements");
            
            try
            {
                var b = Convert.ToDouble(context.Stack.Pop());
                var a = Convert.ToDouble(context.Stack.Pop());
                context.Stack.Push(a - b);
                return new VMExecutionResult(true);
            }
            catch (Exception ex)
            {
                return new VMExecutionResult(false, null, $"Sub failed: {ex.Message}");
            }
        });

    /// <summary>
    /// Правило для Mul - умножает два верхних числа на стеке
    /// </summary>
    public static IVMExecutionRule MulRule() => new SimpleVMExecutionRule(
        OpCode.Mul,
        (instruction, context) =>
        {
            if (context.Stack.Count < 2)
                return new VMExecutionResult(false, null, "Stack has less than 2 elements");
            
            try
            {
                var b = Convert.ToDouble(context.Stack.Pop());
                var a = Convert.ToDouble(context.Stack.Pop());
                context.Stack.Push(a * b);
                return new VMExecutionResult(true);
            }
            catch (Exception ex)
            {
                return new VMExecutionResult(false, null, $"Mul failed: {ex.Message}");
            }
        });

    /// <summary>
    /// Правило для Div - делит два верхних числа на стеке
    /// </summary>
    public static IVMExecutionRule DivRule() => new SimpleVMExecutionRule(
        OpCode.Div,
        (instruction, context) =>
        {
            if (context.Stack.Count < 2)
                return new VMExecutionResult(false, null, "Stack has less than 2 elements");
            
            try
            {
                var b = Convert.ToDouble(context.Stack.Pop());
                var a = Convert.ToDouble(context.Stack.Pop());
                if (b == 0)
                    return new VMExecutionResult(false, null, "Division by zero");
                context.Stack.Push(a / b);
                return new VMExecutionResult(true);
            }
            catch (Exception ex)
            {
                return new VMExecutionResult(false, null, $"Div failed: {ex.Message}");
            }
        });

    /// <summary>
    /// Правило для Mod - вычисляет остаток от деления
    /// </summary>
    public static IVMExecutionRule ModRule() => new SimpleVMExecutionRule(
        OpCode.Mod,
        (instruction, context) =>
        {
            if (context.Stack.Count < 2)
                return new VMExecutionResult(false, null, "Stack has less than 2 elements");
            
            try
            {
                var b = Convert.ToDouble(context.Stack.Pop());
                var a = Convert.ToDouble(context.Stack.Pop());
                context.Stack.Push(a % b);
                return new VMExecutionResult(true);
            }
            catch (Exception ex)
            {
                return new VMExecutionResult(false, null, $"Mod failed: {ex.Message}");
            }
        });

    /// <summary>
    /// Правило для Neg - применяет унарный минус к верхнему числу на стеке
    /// </summary>
    public static IVMExecutionRule NegRule() => new SimpleVMExecutionRule(
        OpCode.Neg,
        (instruction, context) =>
        {
            if (context.Stack.Count == 0)
                return new VMExecutionResult(false, null, "Stack is empty");
            
            try
            {
                var a = Convert.ToDouble(context.Stack.Pop());
                context.Stack.Push(-a);
                return new VMExecutionResult(true);
            }
            catch (Exception ex)
            {
                return new VMExecutionResult(false, null, $"Neg failed: {ex.Message}");
            }
        });

    /// <summary>
    /// Правило для Load - загружает переменную на стек
    /// </summary>
    public static IVMExecutionRule LoadRule() => new SimpleVMExecutionRule(
        OpCode.Load,
        (instruction, context) =>
        {
            var varName = (string)instruction.Operands[0];
            if (!context.Variables.ContainsKey(varName))
                return new VMExecutionResult(false, null, $"Variable '{varName}' not found");
            
            context.Stack.Push(context.Variables[varName]);
            return new VMExecutionResult(true);
        });

    /// <summary>
    /// Правило для Store - сохраняет значение со стека в переменную
    /// </summary>
    public static IVMExecutionRule StoreRule() => new SimpleVMExecutionRule(
        OpCode.Store,
        (instruction, context) =>
        {
            if (context.Stack.Count == 0)
                return new VMExecutionResult(false, null, "Stack is empty");
            
            var varName = (string)instruction.Operands[0];
            context.Variables[varName] = context.Stack.Pop();
            return new VMExecutionResult(true);
        });

    /// <summary>
    /// Правило для Jump - безусловный переход
    /// </summary>
    public static IVMExecutionRule JumpRule() => new SimpleVMExecutionRule(
        OpCode.Jump,
        (instruction, context) =>
        {
            var target = (int)instruction.Operands[0];
            context.InstructionPointer = target - 1; // -1 т.к. после выполнения будет ++
            return new VMExecutionResult(true);
        });

    /// <summary>
    /// Правило для JumpIf - переход если верхнее значение стека true
    /// </summary>
    public static IVMExecutionRule JumpIfRule() => new SimpleVMExecutionRule(
        OpCode.JumpIf,
        (instruction, context) =>
        {
            if (context.Stack.Count == 0)
                return new VMExecutionResult(false, null, "Stack is empty");
            
            var condition = (bool)context.Stack.Pop();
            if (condition)
            {
                var target = (int)instruction.Operands[0];
                context.InstructionPointer = target - 1;
            }
            return new VMExecutionResult(true);
        });

    /// <summary>
    /// Правило для Nop - пустая операция
    /// </summary>
    public static IVMExecutionRule NopRule() => new SimpleVMExecutionRule(
        OpCode.Nop,
        (instruction, context) => new VMExecutionResult(true));

    /// <summary>
    /// Правило для Halt - остановка выполнения
    /// </summary>
    public static IVMExecutionRule HaltRule() => new SimpleVMExecutionRule(
        OpCode.Halt,
        (instruction, context) =>
        {
            context.InstructionPointer = int.MaxValue;
            return new VMExecutionResult(true);
        });

    /// <summary>
    /// Правило для Print - вывод верхнего значения стека
    /// </summary>
    public static IVMExecutionRule PrintRule() => new SimpleVMExecutionRule(
        OpCode.Print,
        (instruction, context) =>
        {
            if (context.Stack.Count == 0)
                return new VMExecutionResult(false, null, "Stack is empty");
            
            Console.WriteLine(context.Stack.Peek());
            return new VMExecutionResult(true);
        });
}
