using SynLex.Structures;

namespace SynLex.SyntacticAnalysis;

public class AbstractSyntaxTree(Token token, params AbstractSyntaxTree[] branches)
{
    public Token Token { get; } = token;
    public IEnumerable<AbstractSyntaxTree> Branches => branches;
}