using System.Runtime.InteropServices;
using IgdrasilEngine.Engine.Bifrost.Enums;
using IgdrasilEngine.Engine.Bifrost.Forge;
using IgdrasilEngine.Engine.Bifrost.Forge.Interop;
using IgdrasilEngine.Engine.Bifrost.Primitives.Shaders;
using IgdrasilEngine.Engine.Bifrost.Shaders.Compilation;
using IgdrasilEngine.Engine.Bifrost.Shaders.Models;
using IgdrasilEngine.Engine.Bifrost.Shaders.Rune.Lowering;
using IgdrasilEngine.Engine.Bifrost.Shaders.Rune.Syntax;
using IgdrasilEngine.Engine.IO.AssetBundle;
using IgdrasilEngine.Engine.IO.AssetBundle.Serializers;
using IgdrasilEngine.Editor.Tools;

namespace IgdrasilProjectTests.Tests.Unit;

[TestFixture]
public class ForgeRenderPassTests
{
    private const string Source = """"
        Shader "DepthComposite"
        {
            Pass "Composite"
            {
                DepthTest Off
                DepthWrite Off
                DepthCompare GreaterOrEqual
                DepthTexture On
                ColorAttachments 2
                Samples 4
                DepthBounds 0.1 0.9
                Stencil
                {
                    Ref 3
                    ReadMask 0xff
                    WriteMask 15
                    Compare Equal
                    Pass Replace
                    Front
                    {
                        Fail Zero
                    }
                    Back
                    {
                        DepthFail IncrementWrap
                    }
                }
                Vertex = """
                float4 main(float3 p : POSITION) : SV_Position { return float4(p, 1); }
                """
                Fragment = """
                float4 main(float2 uv : TEXCOORD) : SV_Target { return RuneSampleDepth(uv).xxxx; }
                """
            }
        }
        """";

    [Test]
    public void RuneStateRoundTripsAndLowersDepthSampler()
    {
        var shader = RuneShaderDefinition.Parse(Source);
        var state = shader.Passes.Single().RenderState!;
        Assert.That(state.DepthTest, Is.False);
        Assert.That(state.DepthWrite, Is.False);
        Assert.That(state.DepthCompare, Is.EqualTo(CompareOperation.GreaterOrEqual));
        Assert.That(state.StencilFront.Fail, Is.EqualTo(StencilOperation.Zero));
        Assert.That(state.StencilBack.DepthFail, Is.EqualTo(StencilOperation.IncrementWrap));
        Assert.That(state.StencilFront.ReadMask, Is.EqualTo(255));
        Assert.That(RuneShaderDefinition.Parse(shader.ToEditable(shader.Name!)), Is.EqualTo(shader));
        var stage = new ShaderStageDefinition(ShaderType.FragmentShader, ShaderSourceLanguage.Rune, "main", null, Source);
        var lowered = new RuneSemanticToSlangLowerer().Lower(new ShaderCompilationRequest(new("Vulkan", ShaderArtifactFormat.SpirV), stage));
        Assert.That(lowered.Stage.Code, Does.Contain("[[vk::binding(2, 0)]] Sampler2D RuneDepth;"));
        Assert.That(lowered.Stage.Code, Does.Contain("RuneSampleDepth"));
        var compiler = new ForgeMaterialCompiler(new ShaderCompilerLibrary([new RecordingSpirVCompiler()]), new("Vulkan", ShaderArtifactFormat.SpirV));
        var material = compiler.Compile(shader, "Composite");
        Assert.That(material.Options!.UsesDepthTexture, Is.True);
        Assert.That(material.Options.StencilFront, Is.EqualTo(state.StencilFront));
        Assert.That(material.Options.DepthWrite, Is.False);
        Assert.That(material.Options.ColorAttachmentCount, Is.EqualTo(2));
        Assert.That(material.Options.Samples, Is.EqualTo(4));
    }

    [Test]
    public void PrecompiledAssetPreservesStateThroughBundle()
    {
        var folder = Path.Combine(TestContext.CurrentContext.WorkDirectory, "depth-asset-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        try
        {
            var path = Path.Combine(folder, "test.shader"); File.WriteAllText(path, Source);
            var shader = VulkanShaderAssetPrecompiler.Compile(path, new ShaderCompilerLibrary([new RecordingSpirVCompiler()]));
            var bundle = new AssetBundle(); var id = Guid.NewGuid(); bundle.Serialize(id, shader);
            var serializer = new AssetBundleBinarySerializer();
            var loaded = (SpirVShaderDefinition)serializer.Deserialize(serializer.Serialize(bundle))!.Deserialize(id);
            Assert.That(loaded.Passes.Single().RenderState, Is.EqualTo(shader.Passes.Single().RenderState));
            Assert.That(loaded.Passes.Single().Stages.All(stage => stage.Language == ShaderSourceLanguage.SpirV), Is.True);
        }
        finally { Directory.Delete(folder, true); }
    }

    [TestCase("DepthTexture Maybe")]
    [TestCase("DepthCompare Banana")]
    [TestCase("StencilTest 2")]
    [TestCase("DepthBounds 1 0")]
    [TestCase("Samples 3")]
    [TestCase("ColorAttachments 9")]
    public void InvalidRuneStateIsRejected(string declaration)
    {
        Assert.That((Action)(() => RuneShaderDefinition.Parse("Shader \"Bad\"\n{\nPass \"P\"\n{\n" + declaration + "\n}\n}")), Throws.Exception);
    }

    [Test]
    public void AbiAndIndependentStencilFacesMatchNativeLayout()
    {
        Assert.That(Marshal.SizeOf<ForgeNativeStencilFace>(), Is.EqualTo(28));
        Assert.That(Marshal.SizeOf<ForgeNativeDepthStencil>(), Is.EqualTo(88));
        Assert.That(Marshal.SizeOf<ForgeNativePassOptions>(), Is.EqualTo(32));
        var options = ForgeMaterialOptions.FromRenderState(RuneShaderDefinition.Parse(Source).Passes[0].RenderState!);
        var native = ForgeNativeDepthStencil.From(options);
        Assert.That(native.Front.Fail, Is.EqualTo((uint)StencilOperation.Zero));
        Assert.That(native.Back.DepthFail, Is.EqualTo((uint)StencilOperation.IncrementWrap));
        Assert.That(native.UsesDepthTexture, Is.EqualTo(1));
    }

    [Test]
    public void InvalidTargetsAndPassSettingsFailWithoutNativeCalls()
    {
        Assert.Throws<ArgumentOutOfRangeException>((Action)(() => new ForgeRenderTargetOptions(0,1).Validate()));
        Assert.Throws<ArgumentException>((Action)(() => new ForgeRenderTargetOptions(1,1) { ColorFormat = ForgeRenderTargetColorFormat.None, DepthFormat = ForgeRenderTargetDepthFormat.None }.Validate()));
        Assert.Throws<ArgumentOutOfRangeException>((Action)(() => new ForgeRenderPassOptions { ClearDepth = float.NaN }.Validate()));
        Assert.Throws<ArgumentOutOfRangeException>((Action)(() => new ForgeMaterialOptions { DepthCompare = (CompareOperation)99 }.Validate()));
        Assert.Throws<ArgumentOutOfRangeException>((Action)(() => new ForgeRenderTargetOptions(1,1) { Samples = 3 }.Validate()));
        Assert.Throws<ArgumentException>((Action)(() => new ForgeRenderTargetOptions(1,1) { ColorFormats = [ForgeRenderTargetColorFormat.None] }.Validate()));
    }
}
