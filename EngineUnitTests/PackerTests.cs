using System.Security.Cryptography;
using IgdrasilAuto.Editor;
using IgdrasilAuto.Editor.Assets;
using IgdrasilAuto.Editor.Tools;
using IgdrasilAuto.Editor.Tools.Packing;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.IO.AssetBundle.Serializers;
using IgdrasilEngine.Engine.Utils;
using Silk.NET.OpenGL;

namespace EngineUnitTests;

[TestFixture]
public class PackerTests
{
    [Test]
    public void TestShaderAsset()
    {
        var shader = new ShaderProgram(new[]
        {
            new ShaderScript(ShaderType.VertexShader, 
                """
                #version 330 core

                layout(location = 0) in vec2 Position;
                layout(location = 1) in vec2 UV;

                uniform mat4 transform;
                uniform float zIndex;

                out vec2 uv;

                void main(void)
                {
                    uv = UV;
                
                    vec4 pos = transform * vec4(Position, zIndex, 1.0);
                    gl_Position = pos;
                }                             
                """),
                                              
            new ShaderScript(ShaderType.FragmentShader, 
                """
                #version 330

                out vec4 outputColor;

                uniform vec4 color;
                in vec2 uv;

                uniform sampler2D tex;

                void main()
                {
                    outputColor = texture(tex, uv) * color;
                }
                """)
        });

        var path = @"D:\Projects\C#Projects\Auximun\EngineUnitTests\TestData\test.shader";
        shader.Save(path);
        var result = new ShaderProgram(path);
        Assert.That(result, Is.EqualTo(shader));
    }

    [Test]
    public void TestPacking()
    {
        var path = @"D:\Projects\C#Projects\Auximun\EngineUnitTests\TestData";
        AssetManager.UpdateAssetRegistry(_ => 0);
        
        var sceneProp = AssetManager.GetProperties(@"D:\Projects\C#Projects\Auximun\EngineUnitTests\TestData\test.scene");
        sceneProp.Add("Type", "Container");
        sceneProp.Add("Serializer", "YAML");
        AssetManager.ChangeGuid(@"D:\Projects\C#Projects\Auximun\EngineUnitTests\TestData\test.scene", 
            Guid.Parse("b8188689-4cbe-4f9f-a1cc-3f0b6903514c"));
        
        var shaderProp = AssetManager.GetProperties(@"D:\Projects\C#Projects\Auximun\EngineUnitTests\TestData\test.shader");
        shaderProp.Add("Type", "Shader");

        AssetPacker.PackAssets(@"D:\Projects\C#Projects\Auximun\EngineUnitTests",
            new AssetBundleYamlSerializer());
    }
}