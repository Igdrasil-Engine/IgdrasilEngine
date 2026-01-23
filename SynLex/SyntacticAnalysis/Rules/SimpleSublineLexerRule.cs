namespace SynLex.SyntacticAnalysis.Rules;

/// <summary>
/// Простое правило парсера для совпадения с одним или несколькими токенами определенного типа.
/// </summary>
/// <param name="targetTokenType">Тип токена, который ищет это правило</param>
/// <param name="validator">Дополнительная функция проверки токена. Если null, проверяется только тип</param>
public class SimpleParserRule(
    int targetTokenType,
    Func<Token, bool>? validator = null
) : IParserRule
{
    /// <summary>
    /// Применяет правило к последовательности токенов
    /// </summary>
    /// <param name="tokens">Массив токенов</param>
    /// <param name="context">Контекст парсера</param>
    /// <returns>Кортеж: совпавший токен и пустой список подвыражений (или null если правило не применимо)</returns>
    public (Token? token, List<(int minIndex, int maxIndex)> subsets) Apply(
        IReadOnlyList<Token> tokens, 
        ParserContext context
    )
    {
        var currentToken = context.CurrentToken(tokens);

        // Проверяем, совпадает ли текущий токен с целевым типом
        if (currentToken == null || currentToken.Value.Type != targetTokenType)
            return (null, []);

        // Дополнительная проверка валидатором, если предоставлен
        if (validator != null && !validator(currentToken.Value))
            return (null, []);

        // Правило совпало - переходим к следующему токену
        var token = currentToken.Value;
        context.Advance();

        // Без подвыражений для простого правила
        return (token, []);
    }
}

/// <summary>
/// Правило парсера для совпадения последовательности и вызова обработчика
/// Ожидает последовательность токенов заданных типов в указанном порядке
/// <param name="tokenTypes">Массив типов токенов, которые должны идти последовательно</param>
/// <param name="resultProvider">Функция для создания результирующего токена из совпавших токенов. Если null, возвращается первый токен</param>
/// </summary>
public class SequenceParserRule(
    int[] tokenTypes,
    Func<List<Token>, Token>? resultProvider = null
) : IParserRule
{
    /// <summary>
    /// Применяет правило к последовательности токенов
    /// </summary>
    /// <param name="tokens">Массив токенов</param>
    /// <param name="context">Контекст парсера</param>
    /// <returns>Кортеж: результирующий токен и пустой список подвыражений (или null если правило не применимо)</returns>
    public (Token? token, List<(int minIndex, int maxIndex)> subsets) Apply(
        IReadOnlyList<Token> tokens,
        ParserContext context
    )
    {
        var startPos = context.Position;
        var matchedTokens = new List<Token>();

        // Пробуем совпадение для каждого типа в последовательности
        foreach (var tokenType in tokenTypes)
        {
            var currentToken = context.CurrentToken(tokens);
            if (currentToken == null || currentToken.Value.Type != tokenType)
            {
                // Не совпало - отступаем
                context.Position = startPos;
                return (null, []);
            }

            matchedTokens.Add(currentToken.Value);
            context.Advance();
        }

        // Все совпало
        var resultToken = resultProvider != null 
            ? resultProvider(matchedTokens) 
            : matchedTokens[0];

        return (resultToken, []);
    }
}

/// <summary>
/// Правило парсера для совпадения с одной из альтернатив
/// Проверяет, совпадает ли текущий токен с одним из указанных типов
/// <param name="alternativeTokenTypes">Массив допустимых типов токенов</param>
/// </summary>
public class AlternativeParserRule(
    params int[] alternativeTokenTypes
) : IParserRule
{
    /// <summary>
    /// Применяет правило к последовательности токенов
    /// </summary>
    /// <param name="tokens">Массив токенов</param>
    /// <param name="context">Контекст парсера</param>
    /// <returns>Кортеж: совпавший токен и пустой список подвыражений (или null если правило не применимо)</returns>
    public (Token? token, List<(int minIndex, int maxIndex)> subsets) Apply(
        IReadOnlyList<Token> tokens,
        ParserContext context
    )
    {
        var currentToken = context.CurrentToken(tokens);
        if (currentToken == null)
            return (null, []);

        if (alternativeTokenTypes.Contains(currentToken.Value.Type))
        {
            var token = currentToken.Value;
            context.Advance();
            return (token, []);
        }

        return (null, []);
    }
}