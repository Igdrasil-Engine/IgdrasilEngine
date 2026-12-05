using IgdrasilEngine.Engine.Bifrost.Enums;
using IgdrasilEngine.Engine.Bifrost.Forge;
using IgdrasilEngine.Engine.Bifrost.Primitives.Shaders;
using IgdrasilEngine.Engine.Bifrost.Shaders.Compilation;
using IgdrasilEngine.Engine.Bifrost.Shaders.Models;
using IgdrasilEngine.Engine.Bifrost.Shaders.Rune.Lowering;
using IgdrasilEngine.Engine.Bifrost.Shaders.Rune.Syntax;

namespace IgdrasilProjectTests.Tests.Unit;

[TestFixture]
public class ForgeMaterialCompilerTests
{
    [Test]
    public void CompilesSelectedPassThroughRuneLoweringAndPreservesWarnings()
    {
        var backend = new RecordingCompiler();
        var compiler = CreateCompiler(backend);
        var shader = new RuneShaderDefinition([Pass("Other"), Pass("Forward")]);
        var warnings = new List<string>();

        var material = compiler.Compile(shader, "Forward", warnings.Add);

        Assert.That(material.Vertex.Code, Is.EqualTo(new byte[] { 1, 2, 3, 4 }));
        Assert.That(material.Fragment.Format, Is.EqualTo("spirv"));
        Assert.That(backend.Requests, Has.Count.EqualTo(2));
        Assert.That(backend.Requests[0].DebugName, Does.Contain("Forward/VertexShader"));
        var lowered = new RuneSemanticToSlangLowerer().Lower(backend.Requests[0]);
        Assert.That(lowered.Stage.Code, Does.Contain("vertexBody"));
        Assert.That(lowered.Warnings, Is.Empty);
        Assert.That(backend.Requests[1].Language, Is.EqualTo(ShaderSourceLanguage.Slang));
        Assert.That(warnings, Has.Count.EqualTo(2));
        Assert.That(warnings[1], Does.Contain("Forward/FragmentShader: test warning"));
    }

    [Test]
    public void RuneFileStagesResolveRelativeToDefinitionAndReachSemanticLowerer()
    {
        var folder = Path.Combine(TestContext.CurrentContext.WorkDirectory, "forge-shader-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        var source = Path.Combine(folder, "vertex.slang");
        try
        {
            File.WriteAllText(source, "float4 vertexFromFile;");
            var shader = RuneShaderDefinition.Parse("Shader \"Files\"\n{\nPass \"Main\"\n{\nVertex = \"vertex.slang\"\nFragment = \"vertex.slang\"\n}\n}", Path.Combine(folder, "shader.rune"));
            var backend = new RecordingCompiler();
            CreateCompiler(backend).Compile(shader);
            var lowered = new RuneSemanticToSlangLowerer().Lower(backend.Requests[0]);
            Assert.That(lowered.Stage.Code, Does.Contain("float4 vertexFromFile;"));
            Assert.That(lowered.Warnings, Is.Empty);
        }
        finally
        {
            File.Delete(source);
            Directory.Delete(folder);
        }
    }

    [Test]
    public void RejectsAmbiguousOrMissingPassBeforeCompilation()
    {
        var backend = new RecordingCompiler();
        var compiler = CreateCompiler(backend);
        var shader = new RuneShaderDefinition([Pass("First"), Pass("Second")]);
        Assert.Throws<ArgumentException>(new TestDelegate(() => compiler.Compile(shader)));
        Assert.Throws<ArgumentException>(new TestDelegate(() => compiler.Compile(shader, "Missing")));
        Assert.That(backend.Requests, Is.Empty);
    }

    [Test]
    public void RejectsIncompleteOrDuplicateStagesBeforeCompilation()
    {
        var backend = new RecordingCompiler();
        var compiler = CreateCompiler(backend);
        var stages = Pass("Main").Stages;
        foreach (var invalid in new[] { new[] { stages[0] }, new[] { stages[0], stages[0] } })
            Assert.Throws<ArgumentException>(new TestDelegate(() => compiler.Compile(
                new RuneShaderDefinition([new ShaderPassDefinition("Main", invalid)]))));
        Assert.That(backend.Requests, Is.Empty);
    }

    [Test]
    public void PreservesCompilerDiagnosticsWithMaterialPassAndStageContext()
    {
        var backend = new RecordingCompiler { Fail = true };
        var error = Assert.Throws<ShaderCompilationException>(new TestDelegate(() =>
            CreateCompiler(backend).Compile(new RuneShaderDefinition("Broken", [], [], [Pass("Forward")]))));
        Assert.That(error!.Message, Does.Contain("Broken/Forward/VertexShader"));
        Assert.That(error.InnerException!.Message, Is.EqualTo("source line 7: syntax error"));
        Assert.That(backend.Requests, Has.Count.EqualTo(1));
    }

    [Test]
    public void PreservesCustomPropertiesAndLowersThemToForgeBindings()
    {
        var backend = new RecordingCompiler();
        var shader = new RuneShaderDefinition("Custom", [new ShaderPropertyDefinition(ShaderPropertyType.Float, "Value", "1")], [], [Pass("Main")]);
        var result = CreateCompiler(backend).Compile(shader);
        Assert.That(result.Properties, Is.EqualTo(shader.Properties));
        Assert.That(new RuneSemanticToSlangLowerer().Lower(backend.Requests[0]).Stage.Code,Does.Contain("vk::binding(3, 0)"));
    }

    private static ForgeMaterialCompiler CreateCompiler(RecordingCompiler backend) =>
        new(new ShaderCompilerLibrary([backend]), new ShaderCompilationTarget("Vulkan", ShaderArtifactFormat.SpirV));

    private static ShaderPassDefinition Pass(string name) => new(name,
    [
        new ShaderStageDefinition(ShaderType.VertexShader, ShaderSourceLanguage.Rune, "main", null, "float4 vertexBody;"),
        new ShaderStageDefinition(ShaderType.FragmentShader, ShaderSourceLanguage.Slang, "main", null, "float4 fragmentBody;")
    ]);

    private sealed class RecordingCompiler : IShaderCompiler
    {
        public List<ShaderCompilationRequest> Requests { get; } = [];
        public bool Fail { get; init; }
        public string Name => "Recording compiler";
        public string BackendName => "Vulkan";
        public int Priority => 1;
        public bool CanCompile(ShaderCompilationRequest request) => true;
        public ShaderCompilationResult Compile(ShaderCompilationRequest request)
        {
            Requests.Add(request);
            if (Fail) throw new ShaderCompilationException("source line 7: syntax error");
            return new ShaderCompilationResult(Name, request.Target,
                [new CompiledShaderArtifact(request.Stage.Type, ShaderArtifactFormat.SpirV, [1, 2, 3, 4], "main", BackendName, Name, null)],
                ["test warning"]);
        }
    }
}
