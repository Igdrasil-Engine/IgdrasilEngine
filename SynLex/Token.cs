namespace SynLex;

/// <summary>
/// Позиция в исходном тексте: строка и столбец
/// </summary>
public readonly struct TextPosition(int line, int column)
{
    public int Line { get; } = line;
    public int Column { get; } = column;
    
    public override string ToString() => $"({Line}:{Column})";
}

/// <summary>
/// Представляет лексему с типом и позицией в исходном коде
/// </summary>
public readonly struct Token(string content, int type, TextPosition position)
{
    public string Content { get; } = content;
    public int Type { get; } = type;
    public TextPosition Position { get; } = position;

    public override string ToString() => $"{Position} {Type}({Content})";
}