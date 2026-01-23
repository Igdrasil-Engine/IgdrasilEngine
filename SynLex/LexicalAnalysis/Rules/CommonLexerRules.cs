using System.Text.RegularExpressions;

namespace SynLex.LexicalAnalysis.Rules;

/// <summary>
/// Коллекция базовых правил лексера для распространённых токенов
/// </summary>
public static class CommonLexerRules
{
    public static ILexerRule Identifier(int tokenType) =>
        new RegexLexerRule(@"[a-zA-Z_][a-zA-Z0-9_]*", tokenType);

    public static ILexerRule Integer(int tokenType) =>
        new RegexLexerRule(@"\d+", tokenType);

    public static ILexerRule Float(int tokenType) =>
        new RegexLexerRule(@"(\d+\.\d*|\d*\.\d+|\d+)([eE][+-]?\d+)?", tokenType);

    /// <summary>
    /// Правило для строковых литералов в двойных кавычках
    /// Поддерживает escape-последовательности: \", \\, \n, \t
    /// </summary>
    public static ILexerRule DoubleQuotedString(int tokenType) =>
        new RegexLexerRule(@"""(?:[^""\\]|\\.)*""", tokenType);

    /// <summary>
    /// Правило для строковых литералов в одинарных кавычках
    /// </summary>
    public static ILexerRule SingleQuotedString(int tokenType) =>
        new RegexLexerRule(@"'(?:[^'\\]|\\.)*'", tokenType);

    /// <summary>
    /// Правило для однострочных комментариев (//...)
    /// </summary>
    public static ILexerRule SingleLineComment(int tokenType) =>
        new RegexLexerRule(@"//[^\r\n]*", tokenType);

    /// <summary>
    /// Правило для многострочных комментариев (/* ... */)
    /// </summary>
    public static ILexerRule MultiLineComment(int tokenType) =>
        new RegexLexerRule(@"/\*(?:[^*]|\*(?!/))*\*/", tokenType);

    /// <summary>
    /// Правило для пробельных символов (пробел, табуляция)
    /// </summary>
    public static ILexerRule Whitespace(int tokenType) =>
        new SimpleSublineLexerRule(new[] { " ", "\t" }, tokenType);

    /// <summary>
    /// Правило для переводов строк (\n, \r\n)
    /// </summary>
    public static ILexerRule Newline(int tokenType) =>
        new RegexLexerRule(@"\r?\n", tokenType);

    /// <summary>
    /// Правило для шестнадцатеричных чисел (0x1A3F)
    /// </summary>
    public static ILexerRule HexInteger(int tokenType) =>
        new RegexLexerRule(@"0[xX][0-9a-fA-F]+", tokenType);

    /// <summary>
    /// Правило для двоичных чисел (0b1010)
    /// </summary>
    public static ILexerRule BinaryInteger(int tokenType) =>
        new RegexLexerRule(@"0[bB][01]+", tokenType);

    /// <summary>
    /// Правило для ключевых слов
    /// </summary>
    public static ILexerRule Keyword(string[] keywords, int tokenType) =>
        new KeywordLexerRule(keywords, tokenType);

    /// <summary>
    /// Правило для операторов
    /// </summary>
    public static ILexerRule Operators(string[] operators, int tokenType) =>
        new SimpleSublineLexerRule(operators, tokenType);
}

/// <summary>
/// Правило лексера для регулярных выражений
/// Применяет регулярное выражение к началу текста с текущей позиции
/// и создает токен при совпадении
/// </summary>
public class RegexLexerRule : ILexerRule
{
    private readonly Regex _regex;
    private readonly int _tokenType;

    /// <summary>
    /// Создаёт правило лексера на основе регулярного выражения
    /// </summary>
    /// <param name="pattern">Паттерн регулярного выражения (без якоря ^)</param>
    /// <param name="tokenType">Тип создаваемого токена</param>
    public RegexLexerRule(string pattern, int tokenType)
    {
        _regex = new Regex("^(" + pattern + ")", RegexOptions.Compiled);
        _tokenType = tokenType;
    }

    /// <summary>
    /// Применяет правило к тексту на заданной позиции
    /// </summary>
    /// <param name="content">Исходный текст</param>
    /// <param name="position">Текущая позиция в тексте</param>
    /// <param name="context">Контекст лексера</param>
    /// <returns>Кортеж: сдвиг позиции и созданный токен (или null если правило не применимо)</returns>
    public (int shift, Token? token) Apply(string content, int position, Dictionary<string, object> context)
    {
        if (position >= content.Length)
            return (0, null);

        var match = _regex.Match(content[position..]);
        if (!match.Success)
            return (0, null);

        var matchedText = match.Groups[1].Value;
        var token = new Token(matchedText, _tokenType, new TextPosition(1, position + 1));
        return (matchedText.Length, token);
    }
}

/// <summary>
/// Правило лексера для ключевых слов (проверяет границы слов)
/// Проверяет совпадение с набором ключевых слов, учитывая границы слов
/// </summary>
public class KeywordLexerRule : ILexerRule
{
    private readonly HashSet<string> _keywords;
    private readonly int _tokenType;
    private readonly Regex _wordBoundary;

    /// <summary>
    /// Создаёт правило лексера для ключевых слов
    /// </summary>
    /// <param name="keywords">Массив ключевых слов для поиска</param>
    /// <param name="tokenType">Тип создаваемого токена</param>
    public KeywordLexerRule(string[] keywords, int tokenType)
    {
        _keywords = new HashSet<string>(keywords);
        _tokenType = tokenType;
        
        // Создаём регулярное выражение для поиска слов
        var pattern = string.Join("|", keywords.Select(Regex.Escape));
        _wordBoundary = new Regex($"^({pattern})\\b", RegexOptions.Compiled);
    }

    /// <summary>
    /// Применяет правило к тексту на заданной позиции
    /// </summary>
    /// <param name="content">Исходный текст</param>
    /// <param name="position">Текущая позиция в тексте</param>
    /// <param name="context">Контекст лексера</param>
    /// <returns>Кортеж: сдвиг позиции и созданный токен (или null если правило не применимо)</returns>
    public (int shift, Token? token) Apply(string content, int position, Dictionary<string, object> context)
    {
        if (position >= content.Length)
            return (0, null);

        var match = _wordBoundary.Match(content[position..]);
        if (!match.Success)
            return (0, null);

        var matchedText = match.Groups[1].Value;
        var token = new Token(matchedText, _tokenType, new TextPosition(1, position + 1));
        return (matchedText.Length, token);
    }
}
