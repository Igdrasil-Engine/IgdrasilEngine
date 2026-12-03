using IgdrasilEngine.Editor.Tools;
using IgdrasilEngine.Engine.Bifrost.Enums;
using IgdrasilEngine.Engine.Bifrost.Forge;
using IgdrasilEngine.Engine.Bifrost.Primitives.Shaders;
using IgdrasilEngine.Engine.Bifrost.Shaders.Compilation;
using IgdrasilEngine.Engine.Bifrost.Shaders.Models;
using IgdrasilEngine.Engine.Bifrost.Shaders.Rune.Syntax;
using IgdrasilEngine.Engine.Bifrost.Shaders.Rune.Lowering;
using IgdrasilEngine.Engine.IO.AssetBundle;
using IgdrasilEngine.Engine.IO.AssetBundle.Serializers;
using IgdrasilProjectTests.Tests.Integration;

namespace IgdrasilProjectTests.Tests.Unit;

[TestFixture]
public class ForgeComputePassTests
{
    [Test]
    public void MixedScheduleRoundTripsAndInfersComputeStages()
    {
        var shader = RuneShaderDefinition.Parse(ForgeComputePassScenario.Source);
        var plan = new ForgeRenderPipelinePlan(shader);
        Assert.That(plan.Passes.Select(pass => pass.Execution!.Draw),Is.EqualTo(new[] { ShaderPassDrawMode.Compute,ShaderPassDrawMode.Fullscreen,ShaderPassDrawMode.Compute,ShaderPassDrawMode.Compute,ShaderPassDrawMode.Fullscreen }));
        Assert.That(shader.RenderTargets[0].Storage,Is.True);
        Assert.That(shader.Passes.Single(pass => pass.Name == "Copy").Execution!.GroupsX,Is.EqualTo(32));
        Assert.That(RuneShaderDefinition.Parse(shader.ToEditable(shader.Name!)),Is.EqualTo(shader));
        var compiler = new ForgeMaterialCompiler(new ShaderCompilerLibrary([new RecordingSpirVCompiler()]),new("Vulkan",ShaderArtifactFormat.SpirV));
        Assert.That(compiler.CompileCompute(shader,"Generate").OutputFormat,Is.EqualTo(ForgeRenderTargetColorFormat.Rgba8));
        var generate = new RuneShaderDefinition(shader.Name,[],[],[shader.Passes[0]],shader.RenderTargets);
        var lowered = new RuneSemanticToSlangLowerer().Lower(new ShaderCompilationRequest(new("Vulkan",ShaderArtifactFormat.SpirV),
            new ShaderStageDefinition(ShaderType.ComputeShader,ShaderSourceLanguage.Rune,"main",null,generate.ToEditable(shader.Name!))));
        Assert.That(lowered.Stage.Code,Does.Contain("image_format(\"rgba8\")"));
        Assert.That(lowered.Stage.Code,Does.Contain("[numthreads(8, 8, 1)]"));
        Assert.That(lowered.Stage.Code,Does.Contain("RuneStore"));
    }

    [Test]
    public void ComputeMetadataAndBindingsSurvivePrecompiledBundle()
    {
        var directory = Path.Combine(TestContext.CurrentContext.WorkDirectory,"compute-pass-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(directory);
        try
        {
            var path = Path.Combine(directory,"pipeline.rune"); File.WriteAllText(path,ForgeComputePassScenario.Source);
            var shader = VulkanShaderAssetPrecompiler.Compile(path,new ShaderCompilerLibrary([new RecordingSpirVCompiler()]));
            var bundle = new AssetBundle(); var id = Guid.NewGuid(); bundle.Serialize(id,shader);
            var serializer = new AssetBundleBinarySerializer();
            var loaded = (SpirVShaderDefinition)serializer.Deserialize(serializer.Serialize(bundle))!.Deserialize(id);
            Assert.That(loaded.RenderTargets,Is.EqualTo(shader.RenderTargets));
            Assert.That(loaded.Passes.Select(pass => pass.Execution),Is.EqualTo(shader.Passes.Select(pass => pass.Execution)));
            Assert.That(new ForgeRenderPipelinePlan(loaded).Passes.Count,Is.EqualTo(5));
            Assert.That(loaded.Passes[0].Stages[0].Type,Is.EqualTo(ShaderType.ComputeShader));
            Assert.That(loaded.Passes[0].Stages[0].Language,Is.EqualTo(ShaderSourceLanguage.SpirV));
        }
        finally { Directory.Delete(directory,true); }
    }

    [TestCase("Storage On","Storage Off")]
    [TestCase("Threads 8 8 1","Threads 0 8 1")]
    [TestCase("Threads 8 8 1","Threads 8 8 2")]
    [TestCase("Dispatch 32 32 1","Dispatch 0 32 1")]
    [TestCase("OutputColor 1","OutputColor 9")]
    [TestCase("InputColor \"Intermediate\" 1","InputColor \"Intermediate\" 0")]
    [TestCase("InputColor \"Raster\"","InputColor \"Intermediate\" 1")]
    [TestCase("Draw Compute","Draw Scene")]
    public void InvalidComputePlansAreRejected(string before,string after)
    {
        Assert.Throws<ArgumentException>((Action)(() => new ForgeRenderPipelinePlan(RuneShaderDefinition.Parse(ForgeComputePassScenario.Source.Replace(before,after,StringComparison.Ordinal)))));
    }

    [Test]
    public void StorageRejectsMsaaSrgbAndMissingColor()
    {
        Assert.Throws<ArgumentException>((Action)(() => new ForgeRenderTargetOptions(16,16) { Storage = true, Samples = 4 }.Validate()));
        Assert.Throws<ArgumentException>((Action)(() => new ForgeRenderTargetOptions(16,16) { Storage = true, ColorFormat = ForgeRenderTargetColorFormat.Rgba8Srgb }.Validate()));
        Assert.Throws<ArgumentException>((Action)(() => new ForgeRenderTargetOptions(16,16) { Storage = true, ColorFormats = [] }.Validate()));
    }

    [Test]
    public void NumthreadsMustMatchDispatchMetadata()
    {
        var source = ForgeComputePassScenario.Source.Replace("[numthreads(4,4,1)]","[numthreads(8,8,1)]",StringComparison.Ordinal);
        var shader = RuneShaderDefinition.Parse(source);
        var copy = new RuneShaderDefinition(shader.Name,[],[],[shader.Passes.Single(pass => pass.Name == "Copy")],shader.RenderTargets);
        var request = new ShaderCompilationRequest(new("Vulkan",ShaderArtifactFormat.SpirV),
            new ShaderStageDefinition(ShaderType.ComputeShader,ShaderSourceLanguage.Rune,"main",null,copy.ToEditable(shader.Name!)));
        Assert.Throws<ShaderCompilationException>((Action)(() => new RuneSemanticToSlangLowerer().Lower(request)));
    }
}
