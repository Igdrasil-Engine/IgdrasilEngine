namespace IgdrasilEngine.Engine.Utils.Compilation.Structures;

public readonly struct SyntaxToken(string content, int type, int line, int index)
{
    public string Content { get; } = content;
    public int Type { get; } = type;
    public int Line { get; } = line;
    public int Index { get; } = index;

    public override string ToString() => $"<{Line}:{Index}> {Type}({Content})";
}