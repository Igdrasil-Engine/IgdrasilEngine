namespace SynLex.VirtualMachine;

/// <summary>
/// Базовая инструкция виртуальной машины
/// </summary>
public record Instruction(OpCode OpCode, params object[] Operands)
{
    public override string ToString() =>
        Operands.Length > 0
            ? $"{OpCode} {string.Join(", ", Operands)}"
            : OpCode.ToString();
}

/// <summary>
/// Коды операций для стековой виртуальной машины
/// </summary>
public enum OpCode
{
    // Стековые операции
    Push,       // Push value
    Pop,        // Pop from stack
    Dup,        // Duplicate top of stack
    Swap,       // Swap top two values
    
    // Арифметика
    Add,        // a + b
    Sub,        // a - b
    Mul,        // a * b
    Div,        // a / b
    Mod,        // a % b
    Neg,        // -a
    
    // Логика
    And,        // a && b
    Or,         // a || b
    Not,        // !a
    Eq,         // a == b
    Ne,         // a != b
    Lt,         // a < b
    Le,         // a <= b
    Gt,         // a > b
    Ge,         // a >= b
    
    // Управление потоком
    Jump,       // Безусловный переход
    JumpIf,     // Переход если true
    JumpIfNot,  // Переход если false
    Call,       // Вызов функции
    Return,     // Возврат из функции
    
    // Переменные
    Load,       // Загрузить переменную
    Store,      // Сохранить переменную
    
    // Массивы
    NewArray,   // Создать массив
    LoadIndex,  // Загрузить элемент массива
    StoreIndex, // Сохранить элемент массива
    
    // Объекты
    NewObject,  // Создать объект
    LoadField,  // Загрузить поле объекта
    StoreField, // Сохранить поле объекта
    
    // Прочее
    Nop,        // Нет операции
    Halt,       // Остановить выполнение
    Print       // Вывод на консоль (для отладки)
}

/// <summary>
/// Стековая виртуальная машина для выполнения инструкций
/// </summary>
public class StackVM
{
    private readonly Stack<object> _stack = new();
    private readonly Dictionary<string, object> _variables = new();
    private readonly List<Instruction> _code;
    private int _ip; // Instruction Pointer

    public StackVM(List<Instruction> code)
    {
        _code = code;
        _ip = 0;
    }

    public object? Execute()
    {
        while (_ip < _code.Count)
        {
            var instruction = _code[_ip];
            ExecuteInstruction(instruction);
            _ip++;
        }

        return _stack.Count > 0 ? _stack.Peek() : null;
    }

    private void ExecuteInstruction(Instruction instruction)
    {
        switch (instruction.OpCode)
        {
            case OpCode.Push:
                _stack.Push(instruction.Operands[0]);
                break;

            case OpCode.Pop:
                _stack.Pop();
                break;

            case OpCode.Dup:
                _stack.Push(_stack.Peek());
                break;

            case OpCode.Swap:
            {
                var a = _stack.Pop();
                var b = _stack.Pop();
                _stack.Push(a);
                _stack.Push(b);
                break;
            }

            case OpCode.Add:
            {
                var b = Convert.ToDouble(_stack.Pop());
                var a = Convert.ToDouble(_stack.Pop());
                _stack.Push(a + b);
                break;
            }

            case OpCode.Sub:
            {
                var b = Convert.ToDouble(_stack.Pop());
                var a = Convert.ToDouble(_stack.Pop());
                _stack.Push(a - b);
                break;
            }

            case OpCode.Mul:
            {
                var b = Convert.ToDouble(_stack.Pop());
                var a = Convert.ToDouble(_stack.Pop());
                _stack.Push(a * b);
                break;
            }

            case OpCode.Div:
            {
                var b = Convert.ToDouble(_stack.Pop());
                var a = Convert.ToDouble(_stack.Pop());
                _stack.Push(a / b);
                break;
            }
            case OpCode.Mod:
            {
                var b = Convert.ToDouble(_stack.Pop());
                var a = Convert.ToDouble(_stack.Pop());
                _stack.Push(a % b);
                break;
            }
            
            case OpCode.Neg:
            {
                var a = Convert.ToDouble(_stack.Pop());
                _stack.Push(-a);
                break;
            }
            
            case OpCode.And:
            {
                var b = Convert.ToInt64(_stack.Pop());
                var a = Convert.ToInt64(_stack.Pop());
                _stack.Push(a & b);
                break;
            }
            case OpCode.Or:
            {
                var b = Convert.ToInt64(_stack.Pop());
                var a = Convert.ToInt64(_stack.Pop());
                _stack.Push(a | b);
                break;
            }
            case OpCode.Not:
                _stack.Push(~Convert.ToInt64(_stack.Pop()));
                break;
            case OpCode.Eq:
            {
                var b = _stack.Pop();
                var a = _stack.Pop();
                _stack.Push(Equals(a, b));
                break;
            }
            case OpCode.Ne:
            {
                var b = _stack.Pop();
                var a = _stack.Pop();
                _stack.Push(!Equals(a, b));
                break;
            }

            case OpCode.Load:
            {
                var varName = (string)instruction.Operands[0];
                _stack.Push(_variables[varName]);
                break;
            }

            case OpCode.Store:
            {
                var varName = (string)instruction.Operands[0];
                _variables[varName] = _stack.Pop();
                break;
            }

            case OpCode.Jump:
                _ip = (int)instruction.Operands[0] - 1; // -1 т.к. после switch будет _ip++
                break;

            case OpCode.JumpIf:
            {
                var condition = (bool)_stack.Pop();
                if (condition)
                    _ip = (int)instruction.Operands[0] - 1;
                break;
            }
            case OpCode.JumpIfNot:
            {
                var condition = (bool)_stack.Pop();
                if (!condition)
                    _ip = (int)instruction.Operands[0] - 1;
                break;
            }

            case OpCode.Print:
                Console.WriteLine(_stack.Peek());
                break;

            case OpCode.Halt:
                _ip = _code.Count; // Выход из цикла
                break;

            case OpCode.Nop:
                // Ничего не делаем
                break;

            case OpCode.Lt:
            case OpCode.Le:
            case OpCode.Gt:
            case OpCode.Ge:
            case OpCode.Call:
            case OpCode.Return:
            case OpCode.NewArray:
            case OpCode.LoadIndex:
            case OpCode.StoreIndex:
            case OpCode.NewObject:
            case OpCode.LoadField:
            case OpCode.StoreField:
            default:
                throw new NotSupportedException($"Instruction {instruction.OpCode} not implemented");
        }
    }

    public Stack<object> Stack => _stack;
    public Dictionary<string, object> Variables => _variables;
}
