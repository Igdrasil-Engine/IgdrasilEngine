using IgdrasilEngine.Engine.Bifrost.Enums;
using IgdrasilEngine.Engine.Bifrost.Primitives.Shaders;
using IgdrasilEngine.Engine.Bifrost.Shaders.Compilation;
using IgdrasilEngine.Engine.Bifrost.Shaders.Models;
using IgdrasilEngine.Engine.Bifrost.Shaders.Rune.Lowering;
using IgdrasilEngine.Engine.Bifrost.Vulkan.Shaders.Compilation;

namespace IgdrasilProjectTests.Tests.Unit;

[TestFixture]
public class ShaderCompilerLibraryTests
{
    [Test]
    public void ShaderStageDefinition_DefaultsToRuneMain()
    {
        var stage = new ShaderStageDefinition(ShaderType.VertexShader, "triangle.rune", "entry main {}");

        using (Assert.EnterMultipleScope())
        {
            Assert.That(stage.Language, Is.EqualTo(ShaderSourceLanguage.Rune));
            Assert.That(stage.EntryPoint, Is.EqualTo("main"));
        }
    }

    [Test]
    public void ShaderCompilerLibrary_SelectsHighestPriorityMatchingCompiler()
    {
        var target = new ShaderCompilationTarget("TestBackend", ShaderArtifactFormat.SourceText);
        var stage = new ShaderStageDefinition(
            ShaderType.VertexShader,
            ShaderSourceLanguage.Rune,
            "main",
            null,
            "entry main {}");
        var request = new ShaderCompilationRequest(target, stage, "TestStage");

        var lowPriority = new FakeShaderCompiler("Low", "TestBackend", ShaderSourceLanguage.Rune, 10);
        var highPriority = new FakeShaderCompiler("High", "TestBackend", ShaderSourceLanguage.Rune, 100);
        var library = new ShaderCompilerLibrary([lowPriority, highPriority]);

        var compiler = library.Resolve(request);

        Assert.That(compiler.Name, Is.EqualTo("High"));
    }

    [Test]
    public void VulkanLibrary_ResolvesSlangCompilerForSlangStages()
    {
        var library = VulkanShaderCompilerLibraryFactory.CreateDefault();
        var target = new ShaderCompilationTarget("Vulkan", ShaderArtifactFormat.SpirV, VulkanShaderCompilationProfiles.SpirV);
        var stage = new ShaderStageDefinition(
            ShaderType.FragmentShader,
            ShaderSourceLanguage.Slang,
            "main",
            null,
            "float4 main() : SV_Target { return 1.0; }");
        var request = new ShaderCompilationRequest(target, stage, "FragmentStage");

        var compiler = library.Resolve(request);

        Assert.That(compiler, Is.TypeOf<VulkanSlangShaderCompiler>());
    }

    [Test]
    public void VulkanLibrary_ResolvesRuneCompilerForRuneStages()
    {
        var library = VulkanShaderCompilerLibraryFactory.CreateDefault();
        var target = new ShaderCompilationTarget("Vulkan", ShaderArtifactFormat.SpirV, VulkanShaderCompilationProfiles.SpirV);
        var stage = new ShaderStageDefinition(
            ShaderType.VertexShader,
            ShaderSourceLanguage.Rune,
            "main",
            null,
            "entry main {}");
        var request = new ShaderCompilationRequest(target, stage, "VertexStage");

        var compiler = library.Resolve(request);

        Assert.That(compiler, Is.TypeOf<VulkanRuneShaderCompiler>());
    }

    [Test]
    public void RunePassthroughLowerer_ProducesSlangStage()
    {
        var lowerer = new RunePassthroughToSlangLowerer();
        var target = new ShaderCompilationTarget("Vulkan", ShaderArtifactFormat.SpirV, VulkanShaderCompilationProfiles.SpirV);
        var stage = new ShaderStageDefinition(
            ShaderType.VertexShader,
            ShaderSourceLanguage.Rune,
            "main",
            null,
            "float4 main() : SV_Position { return 0.0; }");

        var result = lowerer.Lower(new ShaderCompilationRequest(target, stage, "VertexStage"));
        TestContext.Out.WriteLine(result.Stage.Code);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.Stage.Language, Is.EqualTo(ShaderSourceLanguage.Slang));
            Assert.That(result.Stage.EntryPoint, Is.EqualTo("main"));
            Assert.That(result.Stage.Code, Is.EqualTo(stage.Code));
            Assert.That(result.Warnings, Is.Not.Empty);
        }
    }

    [Test]
    public void RuneSemanticLowerer_GeneratesMaterialAndEngineDeclarations()
    {
        var lowerer = new RuneSemanticToSlangLowerer();
        var target = new ShaderCompilationTarget("Vulkan", ShaderArtifactFormat.SpirV, VulkanShaderCompilationProfiles.SpirV);
        var stage = new ShaderStageDefinition(
            ShaderType.VertexShader,
            ShaderSourceLanguage.Rune,
            "main",
            null,
            string.Join('\n',
            [
                "Shader \"Semantic/Test\"",
                "{",
                "    Properties",
                "    {",
                "        Vector4 Tint = (1, 1, 1, 1)",
                "        Texture2D MainTex = \"white\"",
                "    }",
                "    Bindings",
                "    {",
                "        Property Tint -> color",
                "        Property MainTex -> tex",
                "        Engine ObjectToWorld -> model_matrix",
                "    }",
                "    Pass \"Main\"",
                "    {",
                "        Vertex = \"\"\"",
                "        float4 main(float3 position : POSITION) : SV_Position",
                "        {",
                "            return mul(model_matrix, float4(position, 1.0));",
                "        }",
                "        \"\"\"",
                "    }",
                "}"
            ]));

        var result = lowerer.Lower(new ShaderCompilationRequest(target, stage, "Main.Vertex"));
        TestContext.Out.WriteLine(result.Stage.Code);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.Stage.Language, Is.EqualTo(ShaderSourceLanguage.Slang));
            Assert.That(result.Stage.Code, Does.Contain("cbuffer RuneMaterialParameters"));
            Assert.That(result.Stage.Code, Does.Contain("float4 color;"));
            Assert.That(result.Stage.Code, Does.Contain("Texture2D tex;"));
            Assert.That(result.Stage.Code, Does.Contain("SamplerState texSampler;"));
            Assert.That(result.Stage.Code, Does.Contain("cbuffer RuneEngineParameters"));
            Assert.That(result.Stage.Code, Does.Contain("float4x4 model_matrix;"));
        }
    }

    private sealed class FakeShaderCompiler(
        string name,
        string backendName,
        ShaderSourceLanguage supportedLanguage,
        int priority) : IShaderCompiler
    {
        public string Name { get; } = name;
        public string BackendName { get; } = backendName;
        public int Priority { get; } = priority;

        public bool CanCompile(ShaderCompilationRequest request) =>
            request.BackendName.Equals(BackendName, StringComparison.OrdinalIgnoreCase)
            && request.Language == supportedLanguage;

        public ShaderCompilationResult Compile(ShaderCompilationRequest request)
        {
            var artifact = new CompiledShaderArtifact(
                request.Stage.Type,
                request.Target.PreferredFormat,
                [],
                request.EntryPoint,
                BackendName,
                Name,
                request.Target.Profile);

            return new ShaderCompilationResult(Name, request.Target, [artifact]);
        }
    }
}
