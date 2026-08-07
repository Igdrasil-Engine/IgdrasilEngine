using SynLex.SyntacticAnalysis;

namespace SynLex.Compilation;

/// <summary>
/// Контекст компиляции с доступом к скомпилированным подузлам
/// </summary>
public class EvaluatorContext
{
    /// <summary>
    /// Пользовательский контекст для хранения дополнительных данных
    /// </summary>
    public Dictionary<string, object> UserContext { get; } = [];
    
    /// <summary>
    /// Список скомпилированных дочерних узлов
    /// </summary>
    public List<object> CompiledBranches { get; set; } = [];
}

/// <summary>
/// Компилятор преобразует AST в результирующий объект типа T
/// путем применения правил компиляции к каждому узлу дерева.
/// Поддерживает вариативную компиляцию - может вернуть множество результатов.
/// </summary>
public class Evaluator<T>
{
    /// <summary>
    /// Список правил компиляции
    /// </summary>
    private readonly List<IEvaluatorRule<T>> _rules = [];
    
    /// <summary>
    /// Фабрика значения по умолчанию
    /// </summary>
    private Func<T>? _defaultValue;
    
    /// <summary>
    /// Включение вариативной компиляции (возврат всех возможных результатов)
    /// </summary>
    public bool EnableVariants { get; set; } = false;

    public Evaluator<T> AddRule(IEvaluatorRule<T> rule)
    {
        _rules.Add(rule);
        return this;
    }

    /// <summary>
    /// Устанавливает значение по умолчанию, используемое когда ни одно правило не совпадает
    /// </summary>
    public Evaluator<T> SetDefaultValue(Func<T> defaultValueFactory)
    {
        _defaultValue = defaultValueFactory;
        return this;
    }

    /// <summary>
    /// Компилирует AST в объект типа T (возвращает первый вариант)
    /// </summary>
    public EvaluatorResult<T> Compile(AbstractSyntaxTree ast)
    {
        var variants = CompileWithVariants(ast);
        
        if (variants.Errors.Count > 0 && variants.Results.Count == 0)
            return new EvaluatorResult<T>(default, variants.Errors);
            
        if (variants.Results.Count == 0)
            return new EvaluatorResult<T>(default, ["No compilation results"]);
            
        return new EvaluatorResult<T>(variants.Results[0], variants.Errors);
    }

    /// <summary>
    /// Компилирует AST во все возможные варианты типа T
    /// </summary>
    public EvaluatorVariantsResult<T> CompileWithVariants(AbstractSyntaxTree ast)
    {
        var context = new EvaluatorContext();
        var errors = new List<string>();

        try
        {
            var results = CompileNodeWithVariants(ast, context);
            
            if (results.Count == 0 && _defaultValue != null)
                results.Add(_defaultValue());
                
            if (results.Count > 1 && !EnableVariants)
                errors.Add($"Ambiguous compilation: {results.Count} variants found");
                
            return new EvaluatorVariantsResult<T>(results, errors);
        }
        catch (Exception ex)
        {
            errors.Add(ex.Message);
            return new EvaluatorVariantsResult<T>([], errors);
        }
    }

    private List<T> CompileNodeWithVariants(AbstractSyntaxTree node, EvaluatorContext context)
    {
        // Сначала компилируем все подузлы (каждое может дать несколько вариантов)
        var branchVariants = new List<List<object>>();
        
        foreach (var branch in node.Branches)
        {
            var compiledBranch = CompileNodeWithVariants(branch, context);
            if (compiledBranch.Count == 0)
            {
                // Ветка схлопнулась - нет валидных результатов
                return [];
            }
            branchVariants.Add(compiledBranch.Cast<object>().ToList());
        }

        // Генерируем все комбинации подузлов (декартово произведение)
        var branchCombinations = GenerateCombinations(branchVariants);
        
        // Применяем правила ко всем комбинациям
        var results = new List<T>();
        
        foreach (var combination in branchCombinations)
        {
            context.CompiledBranches = combination;
            
            // Пробуем применить каждое правило
            foreach (var rule in _rules)
            {
                var result = rule.Apply(node, context);
                if (result.Success)
                {
                    results.Add(result.Value);
                    if (!EnableVariants)
                        return results; // Возвращаем первый вариант
                }
            }
        }

        // Если ни одно правило не совпало, используем значение по умолчанию
        if (results.Count == 0 && _defaultValue != null)
            results.Add(_defaultValue());

        return results;
    }

    /// <summary>
    /// Генерирует все комбинации из списков вариантов (декартово произведение)
    /// </summary>
    private List<List<object>> GenerateCombinations(List<List<object>> variants)
    {
        if (variants.Count == 0)
            return [[]]; // Один пустой вариант

        if (variants.Count == 1)
            return variants[0].Select(v => new List<object> { v }).ToList();

        var result = new List<List<object>>();
        var restCombinations = GenerateCombinations(variants[1..]);
        
        foreach (var first in variants[0])
        {
            foreach (var rest in restCombinations)
            {
                var combination = new List<object> { first };
                combination.AddRange(rest);
                result.Add(combination);
            }
        }
        
        return result;
    }
}

/// <summary>
/// Результат компиляции (один вариант)
/// </summary>
public record EvaluatorResult<T>(T? Result, List<string> Errors)
{
    public bool IsSuccess => Result != null && Errors.Count == 0;
}

/// <summary>
/// Результат вариативной компиляции (множество вариантов)
/// </summary>
public record EvaluatorVariantsResult<T>(List<T> Results, List<string> Errors)
{
    public bool IsSuccess => Results.Count > 0;
    public bool IsAmbiguous => Results.Count > 1;
}