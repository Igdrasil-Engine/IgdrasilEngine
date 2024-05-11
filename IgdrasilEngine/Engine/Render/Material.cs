using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Graphics;

namespace IgdrasilEngine.Engine.Render;

public class Material : IDisposable
{
    [EditInInspector] private Shader _shader;

    public void Apply()
    {
        
        _shader.Apply();
    }

    public void Dispose()
    {
        _shader.Dispose();
    }
}