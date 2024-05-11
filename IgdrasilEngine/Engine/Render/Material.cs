using IgdrasilEngine.Editor.Attributes;

namespace IgdrasilEngine.Engine.Render;

public class Material
{
    [EditInInspector] private Shader Shader;

    public virtual void Apply() {}
    public virtual void Reset() {}

    public Shader GetShader()
    {
        return Shader;
    }
}