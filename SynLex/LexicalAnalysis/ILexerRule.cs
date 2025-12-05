using SynLex.Structures;

namespace SynLex.LexicalAnalysis;

public interface ILexerRule
{
    public (int shift, Token? token) Apply(
        string content, int position, 
        Dictionary<string, object> context
    );
}