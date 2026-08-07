using IgdrasilEngine.Editor.Tools;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Graphics.Structures.Shaders;
using IgdrasilEngine.Engine.IO.AssetBundle.Serializers;
using IgdrasilEngine.Engine.IO.Assets;
using IgdrasilEngine.Engine.Mathematics.Vectors;
using Silk.NET.OpenGL;

namespace IgdrasilProjectTests.Tests.Unit;

[TestFixture]
public class PackerTests
{
    private const string Path = @"D:\Projects\CSharpProjects\IgdrasilEngine\IgdrasilProjectTests";
    [Test]
    public void TestShaderAsset()
    {
        var shader = new ShaderProgram([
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
        ]);

        const string path = $@"{Path}\Assets\test.shader";
        shader.Save(path);
        var result = new ShaderProgram(path);
        Assert.That(result, Is.EqualTo(shader));
    }

    [Test]
    public void TestShaderDslAssetWithBindingsRoundTrip()
    {
        var shader = new ShaderProgram(
            "Mapped/Unlit",
            [
                new ShaderPropertyDefinition(ShaderPropertyType.Vector4, "Tint", "(1, 0.5, 0.25, 1)", "Main Tint"),
                new ShaderPropertyDefinition(ShaderPropertyType.Texture2D, "MainTex", "\"white\"")
            ],
            [
                new ShaderBindingDefinition(ShaderBindingSourceKind.Property, "Tint", "color"),
                new ShaderBindingDefinition(ShaderBindingSourceKind.Property, "MainTex", "tex"),
                new ShaderBindingDefinition(ShaderBindingSourceKind.Engine, "ObjectToWorld", "model_matrix", true)
            ],
            [
                new ShaderPassDefinition("Forward",
                [
                    new ShaderStageDefinition(ShaderType.VertexShader, null,
                        """
                        #version 330 core
                        layout(location = 0) in vec3 Position;
                        uniform mat4 model_matrix;
                        void main()
                        {
                            gl_Position = model_matrix * vec4(Position, 1.0);
                        }
                        """),
                    new ShaderStageDefinition(ShaderType.FragmentShader, null,
                        """
                        #version 330 core
                        out vec4 outputColor;
                        uniform vec4 color;
                        void main()
                        {
                            outputColor = color;
                        }
                        """)
                ])
            ]);

        var path = System.IO.Path.Combine(Path, "Assets", "new_test.shader");
        shader.Save(path);
        var result = new ShaderProgram(path);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(result, Is.EqualTo(shader));
            Assert.That(result.Properties.Select(property => property.Name), Is.EqualTo(["Tint", "MainTex"]));
            Assert.That(
                result.Bindings.Select(binding => $"{binding.SourceKind}:{binding.SourceName}->{binding.TargetName}"),
                Is.EqualTo([
                    "Property:Tint->color",
                "Property:MainTex->tex",
                "Engine:ObjectToWorld->model_matrix"
                ]));
        }
    }

    [Test]
    public void TestLegacyXmlShaderAssetCanStillBeRead()
    {
        var path = System.IO.Path.Combine(Path, "Assets", "deprecated.shader.xml");
        File.WriteAllText(path,
            """
            <?xml version="1.0" encoding="utf-8"?>
            <program name="Legacy">
                <shader type="VertexShader">
                    #version 330 core
                    void main() { gl_Position = vec4(0.0); }
                </shader>
                <shader type="FragmentShader">
                    #version 330 core
                    out vec4 outputColor;
                    void main() { outputColor = vec4(1.0); }
                </shader>
            </program>
            """);

        var shader = new ShaderProgram(path);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(shader.Name, Is.EqualTo("Legacy"));
            Assert.That(shader.Scripts, Has.Count.EqualTo(2));
            Assert.That(shader.Scripts[0].Type, Is.EqualTo(ShaderType.VertexShader));
            Assert.That(shader.Scripts[1].Type, Is.EqualTo(ShaderType.FragmentShader));
        }
    }

    [Test]
    public void TestMaterialInitializeFromShaderDefinitionUsesDefaults()
    {
        ShaderDefinitionRegistry.Clear();
        var shader = new ShaderProgram(
            "Material/Test",
            [
                new ShaderPropertyDefinition(ShaderPropertyType.Vector4, "Tint", "(0.2, 0.4, 0.6, 1)"),
                new ShaderPropertyDefinition(ShaderPropertyType.Texture2D, "MainTex", "\"default.png\"")
            ],
            [
                new ShaderBindingDefinition(ShaderBindingSourceKind.Property, "Tint", "color"),
                new ShaderBindingDefinition(ShaderBindingSourceKind.Property, "MainTex", "tex")
            ],
            [
                new ShaderPassDefinition("Main",
                [
                    new ShaderStageDefinition(ShaderType.VertexShader, null, "#version 330 core\nvoid main(){gl_Position=vec4(0.0);}"),
                    new ShaderStageDefinition(ShaderType.FragmentShader, null, "#version 330 core\nout vec4 outputColor;\nvoid main(){outputColor=vec4(1.0);}")
                ])
            ]);

        var material = new Material(shader.Name!);
        material.SetValue("Tint", new FVector4(1f, 0f, 0f, 1f));

        material.InitializeFromShader();

        Assert.That(material.GetValue("Tint"), Is.TypeOf<FVector4>());
        var tint = (FVector4)material.GetValue("Tint")!;
        using (Assert.EnterMultipleScope())
        {
            Assert.That(tint.X, Is.EqualTo(1f));
            Assert.That(tint.Y, Is.Zero);
            Assert.That(tint.Z, Is.Zero);
            Assert.That(tint.W, Is.EqualTo(1f));
            Assert.That(material.GetValue("MainTex"), Is.EqualTo("default.png"));
            Assert.That(material.Properties.Keys, Does.Contain("Tint"));
            Assert.That(material.Properties.Keys, Does.Contain("MainTex"));
        }
    }

    [Test]
    [Ignore("Manual test")]
    public void TestPacking()
    {
        AssetManager.AssetDir = $@"{Path}\Assets";
        AssetManager.UpdateAssetRegistry(_ => 0);
        AssetPacker.PackAssets(Path, new AssetBundleYamlSerializer());
    }
}
