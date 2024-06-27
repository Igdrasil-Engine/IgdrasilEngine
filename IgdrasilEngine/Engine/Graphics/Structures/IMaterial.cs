namespace IgdrasilEngine.Engine.Graphics.Structures;

public abstract class IMaterial : IDisposable
{
    public IShader Shader { get; }

    public abstract void Apply();
    
    public abstract void Dispose();
}