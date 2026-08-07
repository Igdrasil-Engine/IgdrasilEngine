namespace SynLex.VirtualMachine;

/// <summary>
/// Унифицированная виртуальная машина с поддержкой настраиваемых правил выполнения.
/// Аналогична Evaluator, но для выполнения инструкций вместо преобразования AST.
/// </summary>
public class VirtualMachine
{
    private readonly List<IVMExecutionRule> _rules = [];
    private Func<Instruction, VMExecutionContext, VMExecutionResult>? _defaultHandler;

    /// <summary>
    /// Добавляет правило выполнения инструкции
    /// </summary>
    public VirtualMachine AddRule(IVMExecutionRule rule)
    {
        _rules.Add(rule);
        return this;
    }

    /// <summary>
    /// Устанавливает обработчик по умолчанию для неизвестных инструкций
    /// </summary>
    public VirtualMachine SetDefaultHandler(Func<Instruction, VMExecutionContext, VMExecutionResult> handler)
    {
        _defaultHandler = handler;
        return this;
    }

    /// <summary>
    /// Выполняет программу (список инструкций) и возвращает результат
    /// </summary>
    public VMExecutionResult Execute(List<Instruction> code)
    {
        var context = new VMExecutionContext { Code = code };
        return ExecuteWithContext(context);
    }

    /// <summary>
    /// Выполняет программу с предусмотренным контекстом выполнения
    /// </summary>
    public VMExecutionResult ExecuteWithContext(VMExecutionContext context)
    {
        while (context.InstructionPointer < context.Code.Count)
        {
            var instruction = context.Code[context.InstructionPointer];
            var result = ExecuteInstruction(instruction, context);

            if (!result.Success)
                return result;

            context.InstructionPointer++;
        }

        // Возвращаем верхнее значение со стека или null
        return new VMExecutionResult(
            true,
            context.Stack.Count > 0 ? context.Stack.Peek() : null);
    }

    /// <summary>
    /// Выполняет одну инструкцию
    /// </summary>
    private VMExecutionResult ExecuteInstruction(Instruction instruction, VMExecutionContext context)
    {
        // Пробуем найти подходящее правило
        var rule = _rules.FirstOrDefault(r => r.CanExecute(instruction));

        if (rule != null)
            return rule.Execute(instruction, context);

        // Если правила не найдены, используем обработчик по умолчанию
        if (_defaultHandler != null)
            return _defaultHandler(instruction, context);

        // Если ничего не подходит, возвращаем ошибку
        return new VMExecutionResult(false, null, $"No rule for instruction {instruction.OpCode}");
    }
}

/// <summary>
/// Обобщенная виртуальная машина с типизированным результатом
/// </summary>
public class VirtualMachine<T>
{
    private readonly VirtualMachine _vm = new();
    private Func<object?, T>? _converter;

    /// <summary>
    /// Добавляет правило выполнения инструкции
    /// </summary>
    public VirtualMachine<T> AddRule(IVMExecutionRule rule)
    {
        _vm.AddRule(rule);
        return this;
    }

    /// <summary>
    /// Устанавливает обработчик по умолчанию для неизвестных инструкций
    /// </summary>
    public VirtualMachine<T> SetDefaultHandler(Func<Instruction, VMExecutionContext, VMExecutionResult> handler)
    {
        _vm.SetDefaultHandler(handler);
        return this;
    }

    /// <summary>
    /// Устанавливает функцию преобразования результата в тип T
    /// </summary>
    public VirtualMachine<T> SetResultConverter(Func<object?, T> converter)
    {
        _converter = converter;
        return this;
    }

    /// <summary>
    /// Выполняет программу и преобразует результат в тип T
    /// </summary>
    public VMExecutionResult<T> Execute(List<Instruction> code)
    {
        var result = _vm.Execute(code);

        if (!result.Success)
            return new VMExecutionResult<T>(false, default, result.Error);

        try
        {
            var converted = _converter != null
                ? _converter(result.Value)
                : (T)Convert.ChangeType(result.Value, typeof(T))!;

            return new VMExecutionResult<T>(true, converted);
        }
        catch (Exception ex)
        {
            return new VMExecutionResult<T>(false, default, $"Conversion failed: {ex.Message}");
        }
    }

    /// <summary>
    /// Выполняет программу с контекстом и преобразует результат в тип T
    /// </summary>
    public VMExecutionResult<T> ExecuteWithContext(VMExecutionContext context)
    {
        var result = _vm.ExecuteWithContext(context);

        if (!result.Success)
            return new VMExecutionResult<T>(false, default, result.Error);

        try
        {
            var converted = _converter != null
                ? _converter(result.Value)
                : (T)Convert.ChangeType(result.Value, typeof(T))!;

            return new VMExecutionResult<T>(true, converted);
        }
        catch (Exception ex)
        {
            return new VMExecutionResult<T>(false, default, $"Conversion failed: {ex.Message}");
        }
    }
}

/// <summary>
/// Результат выполнения типизированной виртуальной машины
/// </summary>
public record VMExecutionResult<T>(bool Success, T? Value = default, string? Error = null);
