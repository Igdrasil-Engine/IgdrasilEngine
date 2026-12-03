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
public class ForgeAutomaticCameraTests
{
    [Test]
    public void CameraBindingsDoNotRequireMaterialMatrixPropertiesAndSurvivePrecompiledBundles()
    {
        var shader = ForgeAutomaticCameraScenario.Definition();
        Assert.That(RuneShaderDefinition.Parse(shader.ToEditable(shader.Name!)),Is.EqualTo(shader));
        Assert.That(shader.Properties.All(property => property.Type != ShaderPropertyType.Matrix4x4),Is.True);
        var directory = Path.Combine(TestContext.CurrentContext.WorkDirectory,"auto-camera-"+Guid.NewGuid().ToString("N")); Directory.CreateDirectory(directory);
        try
        {
            var path = Path.Combine(directory,"camera.rune"); File.WriteAllText(path,shader.ToEditable(shader.Name!));
            var backend = new RecordingSpirVCompiler();
            var compiled = VulkanShaderAssetPrecompiler.Compile(path,new ShaderCompilerLibrary([backend]));
            foreach (var request in backend.Requests)
            {
                var lowered = new RuneSemanticToSlangLowerer().Lower(request).Stage.Code;
                Assert.That(lowered,Does.Contain("static float4x4 RuneProjection"));
                Assert.That(lowered,Does.Contain("static float4x4 RuneInverseProjection"));
                Assert.That(lowered,Does.Contain("#define Projection RuneProjection"));
            }
            var bundle = new AssetBundle(); var id = Guid.NewGuid(); bundle.Serialize(id,compiled);
            var serializer = new AssetBundleBinarySerializer();
            var loaded = (SpirVShaderDefinition)serializer.Deserialize(serializer.Serialize(bundle))!.Deserialize(id);
            Assert.That(loaded.Bindings,Is.EqualTo(shader.Bindings));
            Assert.That(loaded.RenderTargets,Is.EqualTo(shader.RenderTargets));
            Assert.That(loaded.Properties,Is.EqualTo(shader.Properties));
        }
        finally { Directory.Delete(directory,true); }
    }

    [TestCase("Projection",false,"#define CameraMatrix RuneProjection")]
    [TestCase("InverseProjection",false,"#define CameraMatrix RuneInverseProjection")]
    [TestCase("Projection",true,"#define CameraMatrix transpose(RuneProjection)")]
    public void EngineAliasesMapToAutomaticMatrices(string name, bool transpose, string expected)
    {
        var shader = ForgeAutomaticCameraScenario.Definition(); var pass = shader.Passes[0];
        var definition = new RuneShaderDefinition(shader.Name,[],[new(ShaderBindingSourceKind.Engine,name,"CameraMatrix",transpose)],[pass],shader.RenderTargets);
        var request = new ShaderCompilationRequest(new("Vulkan",ShaderArtifactFormat.SpirV),
            new(ShaderType.FragmentShader,ShaderSourceLanguage.Rune,"main",null,definition.ToEditable(shader.Name!))) { UseForgeParameters = true };
        Assert.That(new RuneSemanticToSlangLowerer().Lower(request).Stage.Code,Does.Contain(expected));
    }

    [Test]
    public void EngineAliasesRejectUnknownSourcesAndCollisionsWithMaterialProperties()
    {
        var shader = ForgeAutomaticCameraScenario.Definition();
        var compiler = new ForgeMaterialCompiler(new ShaderCompilerLibrary([new RecordingSpirVCompiler()]),new("Vulkan",ShaderArtifactFormat.SpirV));
        var collision = new RuneShaderDefinition(shader.Name,[new(ShaderPropertyType.Matrix4x4,"Projection","Identity")],shader.Bindings,shader.Passes,shader.RenderTargets);
        Assert.Throws<ArgumentException>((Action)(() => compiler.Compile(collision,"Scene")));
        var unknown = new RuneShaderDefinition(shader.Name,[],[new(ShaderBindingSourceKind.Engine,"UnknownCameraValue","Camera")],shader.Passes,shader.RenderTargets);
        Assert.Throws<NotSupportedException>((Action)(() => compiler.Compile(unknown,"Scene")));
    }
}
