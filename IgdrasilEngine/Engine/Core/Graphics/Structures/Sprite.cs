namespace IgdrasilEngine.Engine.Graphics;

public class Sprite : IDrawable
{
    public readonly Texture Texture;
    public Sprite(Texture texture)
    {
        Texture = texture;
    }
    // TODO: Sprite structure
    public void Draw(RenderContext context, RenderState state)
    {
        throw new NotImplementedException();
    }
}