using IgdrasilEngine.Editor.Attributes;
using SFML.Graphics;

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