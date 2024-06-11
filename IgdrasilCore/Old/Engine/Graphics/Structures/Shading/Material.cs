using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Graphics.StateProcessors;

namespace IgdrasilEngine.Engine.Graphics.Structures.Shading;

public class Material : GameObject, IDisposable
{
    [EditInInspector] public Shader? Shader = null;

    public virtual void Start() {}

    public virtual void SetProperties(RenderContext context) { }

    public void Dispose()
    {
        Shader?.Dispose();
    }
}