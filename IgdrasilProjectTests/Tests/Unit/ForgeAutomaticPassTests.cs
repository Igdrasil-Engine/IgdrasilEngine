using IgdrasilEngine.Editor.Tools;
using IgdrasilEngine.Engine.Bifrost.Enums;
using IgdrasilEngine.Engine.Bifrost.Forge;
using IgdrasilEngine.Engine.Bifrost.Primitives.Shaders;
using IgdrasilEngine.Engine.Bifrost.Shaders.Compilation;
using IgdrasilEngine.Engine.Bifrost.Shaders.Models;
using IgdrasilEngine.Engine.Bifrost.Shaders.Rune.Lowering;
using IgdrasilEngine.Engine.Bifrost.Shaders.Rune.Syntax;
using IgdrasilEngine.Engine.IO.AssetBundle;
using IgdrasilEngine.Engine.IO.AssetBundle.Serializers;
using IgdrasilProjectTests.Tests.Integration;

namespace IgdrasilProjectTests.Tests.Unit;

[TestFixture]
public class ForgeAutomaticPassTests
{
    [Test]
    public void ScheduleRoundTripsAndOrdersPassesBeforeAllocatingGpuResources()
    {
        var shader = RuneShaderDefinition.Parse(ForgeAutomaticPassScenario.Source);
        var plan = new ForgeRenderPipelinePlan(shader);
        Assert.That(plan.Passes.Select(pass => pass.Name),Is.EqualTo(new[] { "Geometry","Composite","Display" }));
        Assert.That(shader.RenderTargets.Count,Is.EqualTo(2));
        Assert.That(shader.RenderTargets[0].GetOptions(100,50).Width,Is.EqualTo(50));
        Assert.That(shader.RenderTargets[0].GetOptions(100,50).Height,Is.EqualTo(25));
        Assert.That(RuneShaderDefinition.Parse(shader.ToEditable(shader.Name!)),Is.EqualTo(shader));
        var composite = shader.Passes.Single(pass => pass.Name == "Composite");
        Assert.That(composite.Stages.Count,Is.EqualTo(2));
        var stage = new ShaderStageDefinition(ShaderType.FragmentShader,ShaderSourceLanguage.Rune,"main",null,new RuneShaderDefinition([composite]).ToEditable(shader.Name!));
        var lowered = new RuneSemanticToSlangLowerer().Lower(new ShaderCompilationRequest(new("Vulkan",ShaderArtifactFormat.SpirV),stage));
        Assert.That(lowered.Stage.Code,Does.Contain("RuneSampleDepth"));
        Assert.That(lowered.Stage.Code,Does.Contain("RuneSampleColor"));
        var material = new ForgeMaterialCompiler(new ShaderCompilerLibrary([new RecordingSpirVCompiler()]),new("Vulkan",ShaderArtifactFormat.SpirV)).Compile(shader,"Composite");
        Assert.That(material.Options!.UsesDepthTexture,Is.True);
    }

    [Test]
    public void PrecompiledBundlePreservesTargetsScheduleBindingsAndGeneratedVertex()
    {
        var directory = Path.Combine(TestContext.CurrentContext.WorkDirectory,"auto-pass-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        try
        {
            var path = Path.Combine(directory,"pipeline.rune"); File.WriteAllText(path,ForgeAutomaticPassScenario.Source);
            var shader = VulkanShaderAssetPrecompiler.Compile(path,new ShaderCompilerLibrary([new RecordingSpirVCompiler()]));
            var bundle = new AssetBundle(); var id = Guid.NewGuid(); bundle.Serialize(id,shader);
            var serializer = new AssetBundleBinarySerializer();
            var loaded = (SpirVShaderDefinition)serializer.Deserialize(serializer.Serialize(bundle))!.Deserialize(id);
            Assert.That(loaded.RenderTargets,Is.EqualTo(shader.RenderTargets));
            Assert.That(loaded.Passes.Select(pass => pass.Execution),Is.EqualTo(shader.Passes.Select(pass => pass.Execution)));
            Assert.That(new ForgeRenderPipelinePlan(loaded).Passes.Select(pass => pass.Name),Is.EqualTo(new[] { "Geometry","Composite","Display" }));
            Assert.That(loaded.Passes.SelectMany(pass => pass.Stages).All(stage => stage.Language == ShaderSourceLanguage.SpirV),Is.True);
        }
        finally { Directory.Delete(directory,true); }
    }

    [TestCase("Target \"Output\"","Target \"Missing\"")]
    [TestCase("InputColor \"Scene\" 1","InputColor \"Scene\" 9")]
    [TestCase("InputDepth \"Scene\"","InputDepth \"Output\"")]
    [TestCase("Order 20","Order 5")]
    [TestCase("InputColor \"Scene\" 1","InputColor \"Output\" 0")]
    public void InvalidReferencesLayoutsOrderingAndFeedbackAreRejected(string before,string after)
    {
        var source = ForgeAutomaticPassScenario.Source.Replace(before,after,StringComparison.Ordinal);
        Assert.Throws<ArgumentException>((Action)(() => new ForgeRenderPipelinePlan(RuneShaderDefinition.Parse(source))));
    }

    [Test]
    public void MismatchedPassSampleCountIsRejected()
    {
        var shader = RuneShaderDefinition.Parse(ForgeAutomaticPassScenario.Source);
        var geometry = shader.Passes.Single(pass => pass.Name == "Geometry");
        var invalid = new ShaderPassDefinition(geometry.Name,geometry.Stages,geometry.RenderState! with { Samples = 2 },geometry.Execution);
        Assert.Throws<ArgumentException>((Action)(() => new ForgeRenderPipelinePlan(new RuneShaderDefinition(shader.Name,[],[],shader.Passes.Select(pass => pass == geometry ? invalid : pass),shader.RenderTargets))));
    }

    [Test]
    public void ReadAfterDiscardAndFirstPassLoadAreRejected()
    {
        var source = ForgeAutomaticPassScenario.Source.Replace("Draw Scene","Draw Scene\nColorStore DontCare",StringComparison.Ordinal);
        Assert.Throws<ArgumentException>((Action)(() => new ForgeRenderPipelinePlan(RuneShaderDefinition.Parse(source))));
        source = ForgeAutomaticPassScenario.Source.Replace("Draw Scene","Draw Scene\nDepthLoad Load",StringComparison.Ordinal);
        Assert.Throws<ArgumentException>((Action)(() => new ForgeRenderPipelinePlan(RuneShaderDefinition.Parse(source))));
    }

    [Test]
    public void DuplicateTargetsAndPassNamesAreRejected()
    {
        var shader = RuneShaderDefinition.Parse(ForgeAutomaticPassScenario.Source);
        Assert.Throws<ArgumentException>((Action)(() => new ForgeRenderPipelinePlan(new RuneShaderDefinition(shader.Name,[],[],shader.Passes,shader.RenderTargets.Concat(shader.RenderTargets)))));
        Assert.Throws<ArgumentException>((Action)(() => new ForgeRenderPipelinePlan(new RuneShaderDefinition(shader.Name,[],[],shader.Passes.Concat(shader.Passes),shader.RenderTargets))));
    }

    [Test]
    public void FixedSizeTargetsIgnoreViewportResizeAndClampSmallRelativeTargets()
    {
        var fixedTarget = new ShaderRenderTargetDefinition("Fixed",[ForgeRenderTargetColorFormat.Rgba8],width:32,height:16);
        Assert.That(fixedTarget.GetOptions(100,100).Width,Is.EqualTo(32));
        var small = new ShaderRenderTargetDefinition("Small",[ForgeRenderTargetColorFormat.Rgba8],scale:0.1f);
        Assert.That(small.GetOptions(1,1).Width,Is.EqualTo(1));
        Assert.Throws<ArgumentException>((Action)(() => new ShaderRenderTargetDefinition("Window",[ForgeRenderTargetColorFormat.Rgba8])));
        Assert.Throws<ArgumentException>((Action)(() => new ShaderRenderTargetDefinition("Invalid",[ForgeRenderTargetColorFormat.Rgba8],width:1)));
    }
}
