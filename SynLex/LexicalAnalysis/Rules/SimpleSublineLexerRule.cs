using SynLex.Utils;

namespace SynLex.LexicalAnalysis.Rules;

/// <summary>
/// Простое правило лексического анализа для совпадения с одним из вариантов строк.
/// Использует Trie для эффективного поиска самого длинного совпадения.
/// </summary>
public class SimpleSublineLexerRule(
    string[] variants,
    int type,
    Action<Dictionary<string, object>>? onMatch = null,
    Func<Dictionary<string, object>, TextPosition>? positionProvider = null
) : ILexerRule
{
    private readonly Trie _trie = new Trie().AddAll(variants);
    
    public (int shift, Token? token) Apply(string content, int position, Dictionary<string, object> context)
    {
        if (position >= content.Length)
            return (0, null);

        // Ищем самое длинное совпадение, начиная с текущей позиции
        var depth = _trie.ContainStartMaxDepth(content[position..]);
        if (depth < 0) 
            return (0, null);

        // Правило совпало
        onMatch?.Invoke(context);
        
        var position_obj = positionProvider?.Invoke(context) ?? new TextPosition(0, 0);
        var token = new Token(
            content[position..(position + depth)],
            type,
            position_obj
        );

        return (depth, token);
    }
}