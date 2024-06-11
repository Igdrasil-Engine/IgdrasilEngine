using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Graphics.Structures.Shading;
using OpenTK.Graphics.OpenGL;

namespace IgdrasilEngine.Engine.Materials;

public class FontMaterial : Material
{
    private const string FragPath = "IgdrasilEngine.Engine.Shaders.Font.Font.frag";
    private const string VertPath = "IgdrasilEngine.Engine.Shaders.Font.Font.vert";
    public static readonly Shader FontShader;
    static FontMaterial()
    {
        var assembly = typeof(UnlitSpriteMaterial).Assembly;
        FontShader = new Shader(new []
        {
            (
                new StreamReader(assembly.GetManifestResourceStream(FragPath)!).ReadToEnd(),
                ShaderType.FragmentShader
            ),
            (
                new StreamReader(assembly.GetManifestResourceStream(VertPath)!).ReadToEnd(),
                ShaderType.VertexShader
            )
        });
        
    }

    public FontMaterial()
    {
        Shader = FontShader;
    }
}