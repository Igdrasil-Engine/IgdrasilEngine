namespace SynLex.SyntacticAnalysis;

/// <summary>
/// Узел абстрактного синтаксического дерева (AST).
/// Содержит токен и дочерние ветки для представления иерархической структуры кода.
/// </summary>
/// <param name="token">Токен, представленный этим узлом</param>
/// <param name="branches">Дочерние узлы дерева</param>
public class AbstractSyntaxTree(Token token, params AbstractSyntaxTree[] branches)
{
    /// <summary>
    /// Токен, ассоциированный с этим узлом AST
    /// </summary>
    public Token Token { get; } = token;
    
    /// <summary>
    /// Коллекция дочерних узлов (ветвей) дерева
    /// </summary>
    public ICollection<AbstractSyntaxTree> Branches => branches;
}