using IgdrasilEngine.Engine.Bifrost.Enums;
using IgdrasilEngine.Engine.Bifrost.Shaders.Models;
using IgdrasilEngine.Engine.Bifrost.Shaders.Rune.Syntax;

namespace IgdrasilProjectTests.Tests.Unit;

[TestFixture]
public class RuneShaderDefinitionTests
{
    [Test]
    public void RuneShaderDefinition_ParsesLegacyDslShape()
    {
        var source = string.Join('\n',
        [
            "Shader \"Mapped/Unlit\"",
            "{",
            "    Properties",
            "    {",
            "        Vector4 Tint \"Main Tint\" = (1, 0.5, 0.25, 1)",
            "        Texture2D MainTex = \"white\"",
            "    }",
            "",
            "    Bindings",
            "    {",
            "        Property Tint -> color",
            "        Property MainTex -> tex",
            "        Engine ObjectToWorld -> model_matrix transpose",
            "    }",
            "",
            "    Pass \"Forward\"",
            "    {",
            "        Vertex = \"\"\"",
            "        float4 main() : SV_Position",
            "        {",
            "            return 0.0;",
            "        }",
            "        \"\"\"",
            "        Fragment = \"\"\"",
            "        float4 main() : SV_Target",
            "        {",
            "            return 1.0;",
            "        }",
            "        \"\"\"",
            "    }",
            "}"
        ]);

        TestContext.Out.WriteLine(source);
        var shader = RuneShaderDefinition.Parse(source);
        foreach (var script in shader.Scripts)
            TestContext.Out.WriteLine(script.Code);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(shader.Name, Is.EqualTo("Mapped/Unlit"));
            Assert.That(shader.Properties, Has.Count.EqualTo(2));
            Assert.That(shader.Bindings, Has.Count.EqualTo(3));
            Assert.That(shader.Passes, Has.Count.EqualTo(1));
            Assert.That(shader.Passes[0].Name, Is.EqualTo("Forward"));
            Assert.That(shader.Passes[0].Stages, Has.Count.EqualTo(2));
            Assert.That(shader.Passes[0].Stages[0].Type, Is.EqualTo(ShaderType.VertexShader));
            Assert.That(shader.Passes[0].Stages[0].Language, Is.EqualTo(ShaderSourceLanguage.Rune));
            Assert.That(shader.Passes[0].Stages[1].Type, Is.EqualTo(ShaderType.FragmentShader));
            Assert.That(shader.Passes[0].Stages[1].Language, Is.EqualTo(ShaderSourceLanguage.Rune));
        }
    }

    [Test]
    public void RuneShaderDefinition_RoundTripsEditableText()
    {
        var source = string.Join('\n',
        [
            "Shader \"RoundTrip/Test\"",
            "{",
            "    Pass \"Main\"",
            "    {",
            "        Vertex = \"\"\"",
            "        float4 main() : SV_Position",
            "        {",
            "            return 0.0;",
            "        }",
            "        \"\"\"",
            "    }",
            "}"
        ]);

        TestContext.Out.WriteLine(source);
        var parsed = RuneShaderDefinition.Parse(source);
        foreach (var script in parsed.Scripts)
            TestContext.Out.WriteLine(script.Code);
        var reparsed = RuneShaderDefinition.Parse(parsed.ToEditable(parsed.Name!));

        Assert.That(reparsed, Is.EqualTo(parsed));
    }
}
