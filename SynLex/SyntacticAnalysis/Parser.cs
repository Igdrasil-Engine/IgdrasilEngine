namespace SynLex.SyntacticAnalysis;

/// <summary>
/// Контекст парсинга - отслеживает позицию в потоке токенов и ошибки
/// </summary>
public class ParserContext
{
    public int Position { get; set; }
    
    /// <summary>
    /// Список ошибок, возникших во время парсинга
    /// </summary>
    public List<string> Errors { get; } = [];
    
    /// <summary>
    /// Пользовательский контекст для хранения дополнительных данных
    /// </summary>
    public Dictionary<string, object> UserContext { get; private set; } = [];

    /// <summary>
    /// Возвращает токен в текущей позиции
    /// </summary>
    public Token? CurrentToken(IReadOnlyList<Token> tokens) => 
        Position < tokens.Count ? tokens[Position] : null;

    /// <summary>
    /// Переходит к следующему токену
    /// </summary>
    public void Advance() => Position++;
    
    /// <summary>
    /// Добавляет ошибку в контекст парсинга
    /// </summary>
    public void AddError(string message) => Errors.Add(message);
    
    /// <summary>
    /// Создает клон контекста для backtracking
    /// </summary>
    public ParserContext Clone() => new()
    {
        Position = Position,
        UserContext = new Dictionary<string, object>(UserContext)
    };
}

/// <summary>
/// Парсер с поддержкой рекурсивного спуска и backtracking.
/// Применяет правила последовательно и пытается совпадение в каждой позиции.
/// Поддерживает вариативный парсинг - отслеживание всех возможных путей разбора.
/// </summary>
public class Parser
{
    /// <summary>
    /// Список правил парсинга
    /// </summary>
    private readonly List<IParserRule> _rules = [];
    
    /// <summary>
    /// Включение вариативного парсинга (возврат всех возможных вариантов)
    /// </summary>
    public bool EnableVariants { get; set; } = false;

    /// <summary>
    /// Добавляет правило парсинга
    /// </summary>
    public Parser AddRule(IParserRule rule)
    {
        _rules.Add(rule);
        return this;
    }
    
    /// <summary>
    /// Парсит последовательность токенов в AST (возвращает первый вариант)
    /// </summary>
    public ParserResult Analyze(IReadOnlyList<Token> tokens)
    {
        var variants = AnalyzeWithVariants(tokens);
        
        if (variants.Errors.Count > 0 && variants.Results.Count == 0)
            return new ParserResult(null, variants.Errors);
            
        if (variants.Results.Count == 0)
            return new ParserResult(null, new List<string> { "No parse results" });
            
        var errors = new List<string>(variants.Errors);
        if (variants.IsAmbiguous && !EnableVariants)
            errors.Add($"Ambiguous parse: {variants.Results.Count} variants found");
            
        return new ParserResult(variants.Results[0], errors);
    }

    /// <summary>
    /// Парсит последовательность токенов во все возможные варианты AST
    /// </summary>
    public ParserVariantsResult AnalyzeWithVariants(IReadOnlyList<Token> tokens)
    {
        var context = new ParserContext();
        var results = new List<AbstractSyntaxTree>();
        
        try
        {
            // Получаем все возможные варианты парсинга
            var variants = ParseTokensWithVariants(tokens, context, 0, tokens.Count);
            
            // Фильтруем только те, которые использовали все токены
            foreach (var (ast, endPosition) in variants)
            {
                if (endPosition == tokens.Count)
                    results.Add(ast);
                else
                    context.AddError($"Incomplete parse: stopped at position {endPosition}");
            }

            if (results.Count == 0 && context.Errors.Count == 0)
                context.AddError("No valid parse found");

            return new ParserVariantsResult(results, context.Errors);
        }
        catch (Exception ex)
        {
            context.AddError(ex.Message);
            return new ParserVariantsResult([], context.Errors);
        }
    }

    /// <summary>
    /// Парсит токены с учетом всех возможных вариантов (граф вариантов)
    /// Возвращает все успешные AST с конечной позицией
    /// </summary>
    private List<(AbstractSyntaxTree ast, int endPosition)> ParseTokensWithVariants(
        IReadOnlyList<Token> tokens,
        ParserContext context,
        int startPosition,
        int endPosition
    )
    {
        if (startPosition >= endPosition)
            throw new Exception($"Empty token range [{startPosition}, {endPosition})");

        var variants = new List<(AbstractSyntaxTree, int)>();
        var subset = tokens.ToArray()[startPosition..endPosition];

        // Пробуем каждое правило
        foreach (var rule in _rules)
        {
            // Клонируем контекст для каждой ветки
            var branchContext = context.Clone();
            branchContext.Position = 0; // Относительная позиция в subset

            var (token, subsets) = rule.Apply(subset, branchContext);
            
            // Если правило не совпало, пробуем следующее
            if (!token.HasValue)
                continue;

            // Правило совпало - обрабатываем подвыражения
            if (subsets.Count == 0)
            {
                // Терминальный узел без подвыражений
                var ast = new AbstractSyntaxTree(token.Value);
                var finalPosition = startPosition + branchContext.Position;
                variants.Add((ast, finalPosition));
                
                // Блокирующее правило прерывает перебор
                if (rule.StopOnMatch)
                    return variants;
                
                if (!EnableVariants && variants.Count > 0)
                    return variants; // Возвращаем первый вариант
            }
            else
            {
                // Парсим подвыражения и генерируем их комбинации
                var branchVariants = new List<List<AbstractSyntaxTree>>();
                var allSubsetsValid = true;
                
                foreach (var (minIndex, maxIndex) in subsets)
                {
                    if (minIndex < 0 || maxIndex > subset.Length || minIndex >= maxIndex)
                    {
                        allSubsetsValid = false;
                        break;
                    }
                    
                    var absoluteMin = startPosition + minIndex;
                    var absoluteMax = startPosition + maxIndex;
                    var subVariants = ParseTokensWithVariants(tokens, branchContext, absoluteMin, absoluteMax)
                        .Where(v => v.endPosition == absoluteMax)
                        .ToList();
                    
                    if (subVariants.Count == 0)
                    {
                        // Ветка схлопнулась - невозможно распарсить подвыражение полностью
                        allSubsetsValid = false;
                        break;
                    }
                    
                    branchVariants.Add(subVariants.Select(v => v.ast).ToList());
                }

                if (allSubsetsValid)
                {
                    // Генерируем все комбинации подвыражений (декартово произведение)
                    var combinations = GenerateCombinations(branchVariants);
                    
                    foreach (var combination in combinations)
                    {
                        var ast = new AbstractSyntaxTree(token.Value, combination.ToArray());
                        var finalPosition = startPosition + branchContext.Position;
                        variants.Add((ast, finalPosition));
                        
                        if (!EnableVariants && variants.Count > 0)
                            return variants;
                    }
                    
                    // Блокирующее правило прерывает перебор после обработки всех комбинаций
                    if (rule.StopOnMatch && variants.Count > 0)
                        return variants;
                }
                // Если allSubsetsValid == false, эта ветка схлопывается
            }
        }

        // Возвращаем все найденные варианты (может быть пустым, если все ветки схлопнулись)
        return variants;
    }

    /// <summary>
    /// Генерирует все комбинации из списков вариантов (декартово произведение).
    /// Используется для генерации всех возможных комбинаций AST при вариативном парсинге.
    /// </summary>
    /// <param name="variants">Список списков вариантов AST</param>
    /// <returns>Все возможные комбинации</returns>
    private List<List<AbstractSyntaxTree>> GenerateCombinations(List<List<AbstractSyntaxTree>> variants)
    {
        if (variants.Count == 0)
            return [[]];

        if (variants.Count == 1)
            return variants[0].Select(v => new List<AbstractSyntaxTree> { v }).ToList();

        var result = new List<List<AbstractSyntaxTree>>();
        var restCombinations = GenerateCombinations(variants[1..]);
        
        foreach (var first in variants[0])
        {
            foreach (var rest in restCombinations)
            {
                var combination = new List<AbstractSyntaxTree> { first };
                combination.AddRange(rest);
                result.Add(combination);
            }
        }
        
        return result;
    }
}

/// <summary>
/// Результат парсинга с ошибками
/// </summary>
public record ParserResult(AbstractSyntaxTree? Ast, List<string> Errors)
{
    public bool IsSuccess => Ast != null && Errors.Count == 0;
}

/// <summary>
/// Результат вариативного парсинга (множество вариантов)
/// </summary>
public record ParserVariantsResult(List<AbstractSyntaxTree> Results, List<string> Errors)
{
    public bool IsSuccess => Results.Count > 0;
    public bool IsAmbiguous => Results.Count > 1;
}