using SynLex.Structures;
using SynLex.Utils;

namespace SynLex.LexicalAnalysis.Rules;

public class SimpleSublineLexerRule(
    string[] variants,
    int type,
    Action<Dictionary<string, object>>? onMatch = null,
    Func<Dictionary<string, object>, int[]>? positionProvider = null
) : ILexerRule
{
    private readonly Trie _trie = new Trie().AddAll(variants);
    
    public (int shift, Token? token) Apply(string content, int position, Dictionary<string, object> context)
    {
        var depth = _trie.ContainStartMaxDepth(content[position..]);
        if (depth < 0) return (0, null);
        onMatch?.Invoke(context);
        return (depth, new Token(
            content[position..(position + depth)],
            type,
            positionProvider?.Invoke(context) ?? [position]
        ));
    }
}