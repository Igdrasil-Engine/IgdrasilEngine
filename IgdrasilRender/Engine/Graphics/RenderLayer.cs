namespace IgdrasilEngine.Engine.Graphics;

/// <summary>
/// Слои рендеринга для объектов сцены
/// </summary>
[Flags]
public enum RenderLayer
{
    Default = 0,
    Transparent = 1,
}