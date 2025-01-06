namespace IgdrasilEngine.Engine.Graphics.Structures;

public interface ITexture : IDisposable
{
    public uint Width { get; }
    public uint Height { get; }
    public void Bind();
    public void Unbind();
}