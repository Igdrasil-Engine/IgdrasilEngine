namespace SynLex.Structures;

public readonly struct Token(string content, int type, int[] position)
{
    public string Content { get; } = content;
    public int Type { get; } = type;
    public int[] Position { get; } = position;

    public override string ToString() => $"<{string.Join(":", Position)}> {Type}({Content})";
}