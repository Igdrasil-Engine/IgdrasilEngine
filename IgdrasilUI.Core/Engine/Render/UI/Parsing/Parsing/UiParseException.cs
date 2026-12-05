namespace IgdrasilEngine.Engine.Render.UI.Parsing;

public class UiParseException(string message, int position) : Exception($"{message} at position {position}")
{
    public int Position { get; } = position;
}
