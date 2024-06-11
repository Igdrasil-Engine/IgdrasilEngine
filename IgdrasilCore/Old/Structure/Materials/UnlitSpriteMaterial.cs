using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Graphics.Structures.Shading;
using OpenTK.Graphics.OpenGL;

namespace IgdrasilEngine.Engine.Materials;

public class UnlitSpriteMaterial : Material
{
    private const string FragPath = "IgdrasilCore.Old.Structure.Shaders.TextureUnlit.TextureUnlit.frag";
    private const string VertPath = "IgdrasilCore.Old.Structure.Shaders.TextureUnlit.TextureUnlit.vert";
    public static readonly Shader UnlitSpriteShader;
    static UnlitSpriteMaterial()
    {
        var assembly = typeof(UnlitSpriteMaterial).Assembly;
        foreach (var name in assembly.GetManifestResourceNames())
            Console.WriteLine(name);
        
        UnlitSpriteShader = new Shader(new []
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

    public UnlitSpriteMaterial()
    {
        Shader = UnlitSpriteShader;
    }
}