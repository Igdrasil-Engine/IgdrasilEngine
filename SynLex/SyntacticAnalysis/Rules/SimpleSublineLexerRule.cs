using SynLex.LexicalAnalysis;
using SynLex.Structures;
using SynLex.Utils;

namespace SynLex.SyntacticAnalysis.Rules;

public class SimpleParserRule(
) : IParserRule
{
    public (Token? token, List<(int minIndex, int maxIndex)> subsets) Apply(
        IReadOnlyList<Token> tokens, Dictionary<string, object> context
    ) {
        throw new NotImplementedException();
    }
}