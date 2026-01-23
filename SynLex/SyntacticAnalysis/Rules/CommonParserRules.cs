namespace SynLex.SyntacticAnalysis.Rules;

/// <summary>
/// Коллекция базовых правил парсера для распространённых конструкций
/// </summary>
public static class CommonParserRules
{
    /// <summary>
    /// Создаёт правило для бинарного оператора (left op right)
    /// </summary>
    /// <param name="operandType">Тип токена операнда</param>
    /// <param name="operatorType">Тип токена оператора</param>
    /// <param name="stopOnMatch">Блокировать дальнейшие варианты при совпадении</param>
    public static IParserRule BinaryOperator(int operandType, int operatorType, bool stopOnMatch = false) =>
        new BinaryOperatorRule(operandType, operatorType, stopOnMatch);

    /// <summary>
    /// Создаёт правило для унарного оператора (op operand)
    /// </summary>
    public static IParserRule UnaryOperator(int operatorType, int operandType, bool stopOnMatch = false) =>
        new UnaryOperatorRule(operatorType, operandType, stopOnMatch);

    /// <summary>
    /// Создаёт правило для постфиксного оператора (operand op)
    /// </summary>
    public static IParserRule PostfixOperator(int operandType, int operatorType, bool stopOnMatch = false) =>
        new PostfixOperatorRule(operandType, operatorType, stopOnMatch);

    /// <summary>
    /// Создаёт правило для скобочных выражений: (expression)
    /// </summary>
    public static IParserRule Parentheses(int leftParen, int rightParen, bool stopOnMatch = false) =>
        new ParenthesesRule(leftParen, rightParen, stopOnMatch);

    /// <summary>
    /// Создаёт правило для вызова функции: identifier(args...)
    /// </summary>
    public static IParserRule FunctionCall(int identifierType, int leftParen, int rightParen, 
        int commaSeparator, bool stopOnMatch = false) =>
        new FunctionCallRule(identifierType, leftParen, rightParen, commaSeparator, stopOnMatch);

    /// <summary>
    /// Создаёт правило для индексации массива: array[index]
    /// </summary>
    public static IParserRule ArrayIndex(int leftBracket, int rightBracket, bool stopOnMatch = false) =>
        new ArrayIndexRule(leftBracket, rightBracket, stopOnMatch);
}

/// <summary>
/// Правило для бинарных операторов: left op right
/// </summary>
public class BinaryOperatorRule : IParserRule
{
    private readonly int _operandType;
    private readonly int _operatorType;
    
    /// <summary>
    /// Указывает, нужно ли прекратить применение правил после совпадения
    /// </summary>
    public bool StopOnMatch { get; }

    /// <summary>
    /// Создаёт правило для бинарного оператора
    /// </summary>
    /// <param name="operandType">Тип токена операнда</param>
    /// <param name="operatorType">Тип токена оператора</param>
    /// <param name="stopOnMatch">Прекратить применение правил после совпадения</param>
    public BinaryOperatorRule(int operandType, int operatorType, bool stopOnMatch = false)
    {
        _operandType = operandType;
        _operatorType = operatorType;
        StopOnMatch = stopOnMatch;
    }

    /// <summary>
    /// Применяет правило к последовательности токенов
    /// </summary>
    /// <param name="tokens">Массив токенов</param>
    /// <param name="context">Контекст парсера</param>
    /// <returns>Кортеж: токен оператора и список подвыражений (или null если правило не применимо)</returns>
    public (Token? token, List<(int minIndex, int maxIndex)> subsets) Apply(
        IReadOnlyList<Token> tokens,
        ParserContext context)
    {
        var pos = context.Position;

        // Ищем паттерн: operand operator operand
        if (pos + 3 <= tokens.Count &&
            tokens[pos].Type == _operandType &&
            tokens[pos + 1].Type == _operatorType &&
            tokens[pos + 2].Type == _operandType)
        {
            context.Position = pos + 3;

            var subsets = new List<(int minIndex, int maxIndex)>
            {
                (pos, pos + 1),     // Левый операнд
                (pos + 2, pos + 3)  // Правый операнд
            };

            return (tokens[pos + 1], subsets);
        }

        return (null, []);
    }
}

/// <summary>
/// Правило для унарных операторов: op operand
/// </summary>
public class UnaryOperatorRule : IParserRule
{
    private readonly int _operatorType;
    private readonly int _operandType;
    
    /// <summary>
    /// Указывает, нужно ли прекратить применение правил после совпадения
    /// </summary>
    public bool StopOnMatch { get; }

    /// <summary>
    /// Создаёт правило для унарного оператора
    /// </summary>
    /// <param name="operatorType">Тип токена оператора</param>
    /// <param name="operandType">Тип токена операнда</param>
    /// <param name="stopOnMatch">Прекратить применение правил после совпадения</param>
    public UnaryOperatorRule(int operatorType, int operandType, bool stopOnMatch = false)
    {
        _operatorType = operatorType;
        _operandType = operandType;
        StopOnMatch = stopOnMatch;
    }

    /// <summary>
    /// Применяет правило к последовательности токенов
    /// </summary>
    /// <param name="tokens">Массив токенов</param>
    /// <param name="context">Контекст парсера</param>
    /// <returns>Кортеж: токен оператора и список подвыражений (или null если правило не применимо)</returns>
    public (Token? token, List<(int minIndex, int maxIndex)> subsets) Apply(
        IReadOnlyList<Token> tokens,
        ParserContext context)
    {
        var pos = context.Position;

        if (pos + 2 <= tokens.Count &&
            tokens[pos].Type == _operatorType &&
            tokens[pos + 1].Type == _operandType)
        {
            context.Position = pos + 2;

            var subsets = new List<(int minIndex, int maxIndex)>
            {
                (pos + 1, pos + 2)  // Операнд
            };

            return (tokens[pos], subsets);
        }

        return (null, []);
    }
}

/// <summary>
/// Правило для постфиксных операторов: operand op
/// </summary>
public class PostfixOperatorRule : IParserRule
{
    private readonly int _operandType;
    private readonly int _operatorType;
    
    /// <summary>
    /// Указывает, нужно ли прекратить применение правил после совпадения
    /// </summary>
    public bool StopOnMatch { get; }

    /// <summary>
    /// Создаёт правило для постфиксного оператора
    /// </summary>
    /// <param name="operandType">Тип токена операнда</param>
    /// <param name="operatorType">Тип токена оператора</param>
    /// <param name="stopOnMatch">Прекратить применение правил после совпадения</param>
    public PostfixOperatorRule(int operandType, int operatorType, bool stopOnMatch = false)
    {
        _operandType = operandType;
        _operatorType = operatorType;
        StopOnMatch = stopOnMatch;
    }

    /// <summary>
    /// Применяет правило к последовательности токенов
    /// </summary>
    /// <param name="tokens">Массив токенов</param>
    /// <param name="context">Контекст парсера</param>
    /// <returns>Кортеж: токен оператора и список подвыражений (или null если правило не применимо)</returns>
    public (Token? token, List<(int minIndex, int maxIndex)> subsets) Apply(
        IReadOnlyList<Token> tokens,
        ParserContext context)
    {
        var pos = context.Position;

        if (pos + 2 <= tokens.Count &&
            tokens[pos].Type == _operandType &&
            tokens[pos + 1].Type == _operatorType)
        {
            context.Position = pos + 2;

            var subsets = new List<(int minIndex, int maxIndex)>
            {
                (pos, pos + 1)  // Операнд
            };

            return (tokens[pos + 1], subsets);
        }

        return (null, []);
    }
}

/// <summary>
/// Правило для скобочных выражений: (expression)
/// </summary>
public class ParenthesesRule : IParserRule
{
    private readonly int _leftParen;
    private readonly int _rightParen;
    
    /// <summary>
    /// Указывает, нужно ли прекратить применение правил после совпадения
    /// </summary>
    public bool StopOnMatch { get; }

    /// <summary>
    /// Создаёт правило для скобочных выражений
    /// </summary>
    /// <param name="leftParen">Тип токена открывающей скобки</param>
    /// <param name="rightParen">Тип токена закрывающей скобки</param>
    /// <param name="stopOnMatch">Прекратить применение правил после совпадения</param>
    public ParenthesesRule(int leftParen, int rightParen, bool stopOnMatch = false)
    {
        _leftParen = leftParen;
        _rightParen = rightParen;
        StopOnMatch = stopOnMatch;
    }

    /// <summary>
    /// Применяет правило к последовательности токенов
    /// </summary>
    /// <param name="tokens">Массив токенов</param>
    /// <param name="context">Контекст парсера</param>
    /// <returns>Кортеж: токен скобки и список подвыражений (или null если правило не применимо)</returns>
    public (Token? token, List<(int minIndex, int maxIndex)> subsets) Apply(
        IReadOnlyList<Token> tokens,
        ParserContext context)
    {
        var pos = context.Position;

        if (pos + 3 <= tokens.Count &&
            tokens[pos].Type == _leftParen &&
            tokens[pos + 2].Type == _rightParen)
        {
            context.Position = pos + 3;

            var subsets = new List<(int minIndex, int maxIndex)>
            {
                (pos + 1, pos + 2)  // Выражение внутри скобок
            };

            // Возвращаем токен левой скобки как маркер группировки
            return (tokens[pos], subsets);
        }

        return (null, []);
    }
}

/// <summary>
/// Правило для вызова функции: identifier(args)
/// Упрощённая версия - обрабатывает только один аргумент
/// </summary>
public class FunctionCallRule : IParserRule
{
    private readonly int _identifierType;
    private readonly int _leftParen;
    private readonly int _rightParen;
    private readonly int _commaSeparator;
    
    /// <summary>
    /// Указывает, нужно ли прекратить применение правил после совпадения
    /// </summary>
    public bool StopOnMatch { get; }

    /// <summary>
    /// Создаёт правило для вызова функции
    /// </summary>
    /// <param name="identifierType">Тип токена идентификатора функции</param>
    /// <param name="leftParen">Тип токена открывающей скобки</param>
    /// <param name="rightParen">Тип токена закрывающей скобки</param>
    /// <param name="commaSeparator">Тип токена разделителя аргументов (запятая)</param>
    /// <param name="stopOnMatch">Прекратить применение правил после совпадения</param>
    public FunctionCallRule(int identifierType, int leftParen, int rightParen, 
        int commaSeparator, bool stopOnMatch = false)
    {
        _identifierType = identifierType;
        _leftParen = leftParen;
        _rightParen = rightParen;
        _commaSeparator = commaSeparator;
        StopOnMatch = stopOnMatch;
    }

    /// <summary>
    /// Применяет правило к последовательности токенов
    /// </summary>
    /// <param name="tokens">Массив токенов</param>
    /// <param name="context">Контекст парсера</param>
    /// <returns>Кортеж: токен идентификатора функции и список подвыражений (или null если правило не применимо)</returns>
    public (Token? token, List<(int minIndex, int maxIndex)> subsets) Apply(
        IReadOnlyList<Token> tokens,
        ParserContext context)
    {
        var pos = context.Position;

        // Паттерн: identifier ( ... )
        if (pos + 3 <= tokens.Count &&
            tokens[pos].Type == _identifierType &&
            tokens[pos + 1].Type == _leftParen)
        {
            // Ищем закрывающую скобку
            var depth = 1;
            var endPos = pos + 2;
            
            while (endPos < tokens.Count && depth > 0)
            {
                if (tokens[endPos].Type == _leftParen) depth++;
                else if (tokens[endPos].Type == _rightParen) depth--;
                
                if (depth == 0) break;
                endPos++;
            }

            if (depth == 0 && endPos < tokens.Count)
            {
                context.Position = endPos + 1;

                var subsets = new List<(int minIndex, int maxIndex)>();
                
                // Если есть аргументы между скобками
                if (endPos > pos + 2)
                {
                    subsets.Add((pos + 2, endPos));  // Аргументы
                }

                return (tokens[pos], subsets);  // Возвращаем идентификатор функции
            }
        }

        return (null, []);
    }
}

/// <summary>
/// Правило для индексации массива: expression[index]
/// </summary>
public class ArrayIndexRule : IParserRule
{
    private readonly int _leftBracket;
    private readonly int _rightBracket;
    
    /// <summary>
    /// Указывает, нужно ли прекратить применение правил после совпадения
    /// </summary>
    public bool StopOnMatch { get; }

    /// <summary>
    /// Создаёт правило для индексации массива
    /// </summary>
    /// <param name="leftBracket">Тип токена открывающей квадратной скобки</param>
    /// <param name="rightBracket">Тип токена закрывающей квадратной скобки</param>
    /// <param name="stopOnMatch">Прекратить применение правил после совпадения</param>
    public ArrayIndexRule(int leftBracket, int rightBracket, bool stopOnMatch = false)
    {
        _leftBracket = leftBracket;
        _rightBracket = rightBracket;
        StopOnMatch = stopOnMatch;
    }

    /// <summary>
    /// Применяет правило к последовательности токенов
    /// </summary>
    /// <param name="tokens">Массив токенов</param>
    /// <param name="context">Контекст парсера</param>
    /// <returns>Кортеж: токен оператора индексации и список подвыражений (или null если правило не применимо)</returns>
    public (Token? token, List<(int minIndex, int maxIndex)> subsets) Apply(
        IReadOnlyList<Token> tokens,
        ParserContext context)
    {
        var pos = context.Position;

        // Паттерн: expression [ index ]
        if (pos + 4 <= tokens.Count &&
            tokens[pos + 1].Type == _leftBracket &&
            tokens[pos + 3].Type == _rightBracket)
        {
            context.Position = pos + 4;

            var subsets = new List<(int minIndex, int maxIndex)>
            {
                (pos, pos + 1),     // Массив/объект
                (pos + 2, pos + 3)  // Индекс
            };

            return (tokens[pos + 1], subsets);  // Возвращаем '[' как оператор
        }

        return (null, []);
    }
}
