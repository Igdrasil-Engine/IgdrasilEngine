namespace IgdrasilEngine.Engine.Utils.Compilation.Structures;

public class AbstractSyntaxTree(SyntaxToken token, params AbstractSyntaxTree[] branches)
{
    public SyntaxToken Token { get; } = token;
    public IEnumerable<AbstractSyntaxTree> Branches => branches;
}