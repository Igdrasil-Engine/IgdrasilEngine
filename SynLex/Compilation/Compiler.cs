using SynLex.SyntacticAnalysis;

namespace SynLex.Compilation;

public class Compiler<T>
{ 
    private readonly List<ICompilerRule<T>> _rules = [];
    public Compiler<T> AddRule(ICompilerRule<T> rule)
    {
        _rules.Add(rule);
        return this;
    }

    public T Compile(AbstractSyntaxTree ast)
    {
        throw new NotImplementedException();
    }
}