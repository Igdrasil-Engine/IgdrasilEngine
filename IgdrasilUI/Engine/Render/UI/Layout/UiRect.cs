namespace IgdrasilEngine.Engine.Render.UI.Layout;

public readonly record struct UiRect(float X, float Y, float Width, float Height)
{
    public static UiRect Empty { get; } = new(0, 0, 0, 0);

    public float Left => X;
    public float Top => Y;
    public float Right => X + Width;
    public float Bottom => Y + Height;
}
