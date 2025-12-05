using SynLex.SyntacticAnalysis;

namespace SynLex.Compilation;

public interface ICompilerRule<T>
{
    public T Apply(AbstractSyntaxTree ast, Dictionary<string, object> context);
}