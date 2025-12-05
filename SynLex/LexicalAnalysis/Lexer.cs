using SynLex.Structures;

namespace SynLex.LexicalAnalysis;

public class Lexer
{
    private readonly List<ILexerRule> _rules = [];
    public Lexer AddRule(ILexerRule rule)
    {
        _rules.Add(rule);
        return this;
    }
    public IEnumerable<Token> Analyze(string content)
    {
        List<Token> tokens = [];
        var context = new Dictionary<string, object>();
        var position = 0;
        while (position < content.Length)
        {
            var matched = false;
            foreach (var rule in _rules)
            {
                var (shift, token) = rule.Apply(content, position, context);
                if (shift <= 0 || !token.HasValue) continue;
                position += shift;
                tokens.Add(token.Value);
                matched = true;
                break;
            }

            if (!matched)
                throw new Exception("No rule matched at position " + position);
        }
        return tokens;
    }
}