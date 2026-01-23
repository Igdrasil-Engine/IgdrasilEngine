using SynLex.SyntacticAnalysis;

namespace SynLex.Compilation.Rules;

/// <summary>
/// Простое правило компиляции, которое преобразует токены определенного типа
/// Преобразует листовые узлы AST (без подвыражений) в результирующие значения
/// </summary>
/// <typeparam name="T">Тип результата компиляции</typeparam>
/// <param name="targetTokenType">Тип токена, который обрабатывает это правило</param>
/// <param name="transformer">Функция преобразования AST-узла в результат. Если null, используется преобразование по умолчанию</param>
public class SimpleEvaluatorRule<T>(
    int targetTokenType,
    Func<AbstractSyntaxTree, T>? transformer = null
) : IEvaluatorRule<T>
{
    /// <summary>
    /// Применяет правило компиляции к узлу AST
    /// </summary>
    /// <param name="ast">Узел абстрактного синтаксического дерева</param>
    /// <param name="context">Контекст компиляции</param>
    /// <returns>Результат компиляции с флагом успеха и значением</returns>
    public CompilerRuleResult<T> Apply(AbstractSyntaxTree ast, EvaluatorContext context)
    {
        if (ast.Token.Type != targetTokenType)
            return CompilerRuleResult<T>.Fail;

        if (transformer != null)
            return new CompilerRuleResult<T>(true, transformer(ast));

        // Для типов, которые можно привести к T
        try
        {
            var converted = (T)Convert.ChangeType(ast.Token.Content, typeof(T));
            return new CompilerRuleResult<T>(true, converted);
        }
        catch
        {
            return CompilerRuleResult<T>.Fail;
        }
    }
}

/// <summary>
/// Правило компиляции для преобразования ветвистых узлов (с подвыражениями)
/// Преобразует узлы с дочерними элементами, используя результаты компиляции дочерних узлов
/// <typeparam name="T">Тип результата компиляции</typeparam>
/// <param name="targetTokenType">Тип токена, который обрабатывает это правило</param>
/// <param name="composer">Функция композиции результатов дочерних узлов в итоговый результат</param>
/// </summary>
public class CompositeEvaluatorRule<T>(
    int targetTokenType,
    Func<AbstractSyntaxTree, List<T>, T>? composer = null
) : IEvaluatorRule<T>
{
    /// <summary>
    /// Применяет правило компиляции к узлу AST с подвыражениями
    /// </summary>
    /// <param name="ast">Узел абстрактного синтаксического дерева</param>
    /// <param name="context">Контекст компиляции с результатами подвыражений</param>
    /// <returns>Результат компиляции с флагом успеха и значением</returns>
    public CompilerRuleResult<T> Apply(AbstractSyntaxTree ast, EvaluatorContext context)
    {
        if (ast.Token.Type != targetTokenType)
            return CompilerRuleResult<T>.Fail;

        if (composer != null && context.CompiledBranches.Count > 0)
        {
            // Преобразуем скомпилированные ветки в нужный тип
            var typedBranches = context.CompiledBranches
                .OfType<T>()
                .ToList();

            if (typedBranches.Count == context.CompiledBranches.Count)
                return new CompilerRuleResult<T>(true, composer(ast, typedBranches));
        }

        return CompilerRuleResult<T>.Fail;
    }
}
