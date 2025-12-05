using SynLex.Structures;

namespace SynLex.SyntacticAnalysis;

public interface IParserRule
{
    public (Token? token, List<(int minIndex, int maxIndex)> subsets) Apply(
        IReadOnlyList<Token> tokens, 
        Dictionary<string, object> context
    );
}