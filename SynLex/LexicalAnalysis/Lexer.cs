namespace SynLex.LexicalAnalysis;

/// <summary>
/// Лексер - преобразует исходный текст в последовательность токенов.
/// Применяет правила лексического анализа в порядке добавления.
/// </summary>
public class Lexer
{
    private readonly List<ILexerRule> _rules = [];
    
    public Lexer AddRule(ILexerRule rule)
    {
        _rules.Add(rule);
        return this;
    }

    /// <summary>
    /// Анализирует текст и преобразует его в последовательность токенов
    /// </summary>
    public LexerResult Analyze(string content)
    {
        List<Token> tokens = [];
        var context = new Dictionary<string, object>();
        var position = 0;
        var line = 1;
        var column = 1;
        var errors = new List<string>();

        while (position < content.Length)
        {
            var matched = false;

            foreach (var rule in _rules)
            {
                var (shift, token) = rule.Apply(content, position, context);
                
                // Если правило не совпало, пробуем следующее
                if (shift <= 0 || !token.HasValue) continue;

                // Правило совпало
                var tokenWithPosition = new Token(
                    token.Value.Content,
                    token.Value.Type,
                    new TextPosition(line, column)
                );
                tokens.Add(tokenWithPosition);

                // Обновляем позицию
                var matched_text = content[position..(position + shift)];
                position += shift;
                
                // Обновляем координаты строки/столбца
                foreach (var ch in matched_text)
                {
                    if (ch == '\n')
                    {
                        line++;
                        column = 1;
                    }
                    else
                    {
                        column++;
                    }
                }

                matched = true;
                break;
            }

            if (!matched)
            {
                var context_text = content.Substring(position, Math.Min(20, content.Length - position));
                errors.Add($"No rule matched at position {position} ({line}:{column}): '{context_text}...'");
                return new LexerResult(null, errors);
            }
        }

        return new LexerResult(tokens, errors);
    }
}

/// <summary>
/// Результат лексического анализа
/// </summary>
public record LexerResult(List<Token>? Tokens, List<string> Errors)
{
    public bool IsSuccess => Tokens != null && Errors.Count == 0;
}