using SynLex.Structures;

namespace SynLex.SyntacticAnalysis;

public class Parser
{
    private readonly List<IParserRule> _rules = [];
    public Parser AddRule(IParserRule rule)
    {
        _rules.Add(rule);
        return this;
    }
    
    public AbstractSyntaxTree Analyze(IReadOnlyList<Token> tokens) => 
        Analyze(tokens.ToArray(), new Dictionary<string, object>());

    private AbstractSyntaxTree Analyze(
        Token[] tokens,
        Dictionary<string, object> context
    )
    {
        Token? syntaxToken = null;
        var branches = new List<AbstractSyntaxTree>();
        foreach (var rule in _rules)
        {
            var (token, subsets) = rule.Apply(tokens, context);
            if (!token.HasValue) continue;
            syntaxToken = token;
            foreach (var (minIndex, maxIndex) in subsets)
                branches.Add(Analyze(tokens[minIndex..maxIndex], context));
            break;
        }

        if (!syntaxToken.HasValue)
            throw new Exception($"No rule matched for tokens: [{string.Join(", ", tokens)}]");
        return new AbstractSyntaxTree(
            syntaxToken.Value,
            branches.ToArray()
        );
    }
}