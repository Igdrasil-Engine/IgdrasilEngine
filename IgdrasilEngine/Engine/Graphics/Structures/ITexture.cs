namespace IgdrasilEngine.Engine.Graphics.Structures;

public interface ITexture : IDisposable
{
    public void Bind();
    public void Unbind();
}