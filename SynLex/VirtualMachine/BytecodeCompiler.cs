using SynLex.SyntacticAnalysis;

namespace SynLex.VirtualMachine;

/// <summary>
/// Пример компилятора AST → байткод для стековой виртуальной машины
/// </summary>
public class BytecodeCompiler
{
    private readonly Dictionary<int, Func<AbstractSyntaxTree, List<Instruction>>> _rules = new();

    public BytecodeCompiler AddRule(int tokenType, Func<AbstractSyntaxTree, List<Instruction>> generator)
    {
        _rules[tokenType] = generator;
        return this;
    }

    public List<Instruction> Compile(AbstractSyntaxTree ast)
    {
        var instructions = new List<Instruction>();
        CompileNode(ast, instructions);
        return instructions;
    }

    private void CompileNode(AbstractSyntaxTree node, List<Instruction> instructions)
    {
        // Сначала компилируем дочерние узлы
        foreach (var branch in node.Branches)
        {
            CompileNode(branch, instructions);
        }

        // Затем применяем правило для текущего узла
        if (_rules.TryGetValue(node.Token.Type, out var generator))
        {
            instructions.AddRange(generator(node));
        }
        else
        {
            throw new InvalidOperationException($"No rule for token type {node.Token.Type}");
        }
    }
}

/// <summary>
/// Базовые правила генерации байткода
/// </summary>
public static class BytecodeRules
{
    /// <summary>
    /// Правило для числовых литералов: генерирует PUSH значения
    /// </summary>
    public static Func<AbstractSyntaxTree, List<Instruction>> PushNumber() =>
        ast => new List<Instruction>
        {
            new(OpCode.Push, double.Parse(ast.Token.Content))
        };

    /// <summary>
    /// Правило для бинарной операции: дети уже на стеке, применяем оператор
    /// </summary>
    public static Func<AbstractSyntaxTree, List<Instruction>> BinaryOp(OpCode opCode) =>
        ast => new List<Instruction>
        {
            new(opCode)
        };

    /// <summary>
    /// Правило для унарной операции
    /// </summary>
    public static Func<AbstractSyntaxTree, List<Instruction>> UnaryOp(OpCode opCode) =>
        ast => new List<Instruction>
        {
            new(opCode)
        };

    /// <summary>
    /// Правило для загрузки переменной
    /// </summary>
    public static Func<AbstractSyntaxTree, List<Instruction>> LoadVariable() =>
        ast => new List<Instruction>
        {
            new(OpCode.Load, ast.Token.Content)
        };

    /// <summary>
    /// Правило для сохранения переменной
    /// </summary>
    public static Func<AbstractSyntaxTree, List<Instruction>> StoreVariable() =>
        ast => new List<Instruction>
        {
            new(OpCode.Store, ast.Token.Content)
        };
}
