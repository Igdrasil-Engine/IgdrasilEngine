namespace SynLex.VirtualMachine;

/// <summary>
/// Результат выполнения инструкции виртуальной машиной
/// </summary>
public record VMExecutionResult(bool Success, object? Value = null, string? Error = null);

/// <summary>
/// Контекст выполнения виртуальной машины
/// </summary>
public class VMExecutionContext
{
    /// <summary>
    /// Пользовательский контекст для хранения дополнительных данных
    /// </summary>
    public Dictionary<string, object> UserContext { get; } = [];
    
    /// <summary>
    /// Текущий указатель инструкций
    /// </summary>
    public int InstructionPointer { get; set; }
    
    /// <summary>
    /// Стек значений
    /// </summary>
    public Stack<object> Stack { get; } = new();
    
    /// <summary>
    /// Хранилище переменных
    /// </summary>
    public Dictionary<string, object> Variables { get; } = [];
    
    /// <summary>
    /// Все инструкции для программы
    /// </summary>
    public required List<Instruction> Code { get; set; }
}

/// <summary>
/// Правило выполнения инструкции для виртуальной машины.
/// Аналог ICompilerRule, но для выполнения инструкций.
/// </summary>
public interface IVMExecutionRule
{
    /// <summary>
    /// Проверяет, может ли это правило обработать инструкцию
    /// </summary>
    bool CanExecute(Instruction instruction);
    
    /// <summary>
    /// Выполняет инструкцию в контексте
    /// </summary>
    VMExecutionResult Execute(Instruction instruction, VMExecutionContext context);
}

/// <summary>
/// Базовое правило выполнения для определенного OpCode
/// </summary>
public abstract class OpCodeExecutionRule : IVMExecutionRule
{
    protected abstract OpCode TargetOpCode { get; }
    
    public virtual bool CanExecute(Instruction instruction) => instruction.OpCode == TargetOpCode;
    
    public abstract VMExecutionResult Execute(Instruction instruction, VMExecutionContext context);
}

/// <summary>
/// Правило для инструкций с одной обработкой функцией
/// Простое правило VM, которое делегирует выполнение переданной функции
/// </summary>
public class SimpleVMExecutionRule : IVMExecutionRule
{
    private readonly OpCode _opCode;
    private readonly Func<Instruction, VMExecutionContext, VMExecutionResult> _executor;

    /// <summary>
    /// Создаёт простое правило выполнения VM
    /// </summary>
    /// <param name="opCode">Код операции, который обрабатывает это правило</param>
    /// <param name="executor">Функция выполнения инструкции</param>
    public SimpleVMExecutionRule(OpCode opCode, Func<Instruction, VMExecutionContext, VMExecutionResult> executor)
    {
        _opCode = opCode;
        _executor = executor;
    }

    /// <summary>
    /// Проверяет, может ли правило выполнить инструкцию
    /// </summary>
    /// <param name="instruction">Инструкция для проверки</param>
    /// <returns>true если код операции совпадает с целевым</returns>
    public bool CanExecute(Instruction instruction) => instruction.OpCode == _opCode;
    
    /// <summary>
    /// Выполняет инструкцию, делегируя обработку функции-исполнителю
    /// </summary>
    /// <param name="instruction">Инструкция для выполнения</param>
    /// <param name="context">Контекст выполнения VM</param>
    /// <returns>Результат выполнения инструкции</returns>
    public VMExecutionResult Execute(Instruction instruction, VMExecutionContext context) => _executor(instruction, context);
}
