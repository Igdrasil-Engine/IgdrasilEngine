namespace SynLex.SyntacticAnalysis;

/// <summary>
/// Правило парсера, которое определяет, как обрабатывать последовательность токенов.
/// Возвращает новый токен синтаксиса и диапазоны для рекурсивного парсинга подвыражений.
/// </summary>
public interface IParserRule
{
    /// <summary>
    /// Блокирует дальнейший перебор правил при успешном совпадении.
    /// Используется для установки приоритета правил - блокирующее правило
    /// прерывает поиск других вариантов даже при EnableVariants = true.
    /// </summary>
    bool StopOnMatch => false;

    /// <summary>
    /// Применяет правило к потоку токенов в текущей позиции.
    /// </summary>
    /// <param name="tokens">Все токены входного потока</param>
    /// <param name="context">Контекст парсинга с текущей позицией</param>
    /// <returns>
    /// token: синтаксический токен (null если правило не совпало)
    /// subsets: диапазоны [min, max) для рекурсивного парсинга подвыражений
    /// </returns>
    public (Token? token, List<(int minIndex, int maxIndex)> subsets) Apply(
        IReadOnlyList<Token> tokens, 
        ParserContext context
    );
}