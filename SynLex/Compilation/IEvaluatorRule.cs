using SynLex.SyntacticAnalysis;

namespace SynLex.Compilation;

/// <summary>
/// Результат применения правила компиляции.
/// </summary>
public readonly struct CompilerRuleResult<T>(bool success, T value)
{
    public bool Success { get; } = success;
    public T Value { get; } = value;

    public static CompilerRuleResult<T> Fail => new(false, default!);
}

/// <summary>
/// Правило компиляции, которое преобразует узел AST в значение типа T.
/// Возвращает результат с Success=false, если правило не применимо к узлу.
/// </summary>
public interface IEvaluatorRule<T>
{
    /// <summary>
    /// Применяет правило компиляции к узлу AST.
    /// Скомпилированные подузлы доступны через context.CompiledBranches
    /// </summary>
    /// <param name="ast">Узел AST для обработки</param>
    /// <param name="context">Контекст компиляции с доступом к подузлам</param>
    /// <returns>Результат применения правила</returns>
    public CompilerRuleResult<T> Apply(AbstractSyntaxTree ast, EvaluatorContext context);
}