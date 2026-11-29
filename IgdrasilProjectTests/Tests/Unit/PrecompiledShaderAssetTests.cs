using IgdrasilEngine.Editor.Build;
using IgdrasilEngine.Editor.Tools;
using IgdrasilEngine.Engine.Bifrost.Primitives.Shaders;
using IgdrasilEngine.Engine.Bifrost.Shaders.Compilation;
using IgdrasilEngine.Engine.Bifrost.Shaders.Models;
using IgdrasilEngine.Engine.Bifrost.Vulkan.Shaders.Compilation;
using IgdrasilEngine.Engine.IO.AssetBundle;
using IgdrasilEngine.Engine.IO.AssetBundle.Serializers;

namespace IgdrasilProjectTests.Tests.Unit;

[TestFixture]
public class PrecompiledShaderAssetTests
{
    [Test]
    public void PackedPassesRoundTripAndCreateMaterialsWithoutSlang()
    {
        var directory = Path.Combine(TestContext.CurrentContext.WorkDirectory, "spirv-assets-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        try
        {
            var assets = Path.Combine(directory, "Assets");
            Directory.CreateDirectory(assets);
            File.WriteAllText(Path.Combine(assets, "test.shader"), """"
                Shader "Precompiled"
                {
                    Pass "Forward"
                    {
                        Vertex = """
                        float4 main(float3 position : POSITION) : SV_Position { return float4(position, 1); }
                        """
                        Fragment = """
                        float4 main() : SV_Target { return float4(1, 0, 0, 1); }
                        """
                    }
                    Pass "Depth"
                    {
                        Vertex = """
                        float4 main(float3 position : POSITION) : SV_Position { return float4(position, 1); }
                        """
                        Fragment = """
                        float4 main() : SV_Target { return float4(0, 0, 0, 1); }
                        """
                    }
                }
                """");
            var backend = new RecordingSpirVCompiler();
            var path = new ProjectAssetPackager().Pack(new AssetPackRequest
            {
                AssetDirectory = assets, OutputDirectory = directory, RootBundleName = "root.bin",
                VulkanShaderCompiler = new ShaderCompilerLibrary([backend])
            });
            var bundle = new AssetBundleBinarySerializer().Deserialize(File.ReadAllBytes(path))!;
            var shader = bundle.Guids.Select(guid => bundle.Deserialize(guid)).OfType<SpirVShaderDefinition>().Single();
            Assert.That(backend.Requests, Has.Count.EqualTo(4));
            Assert.That(shader.Passes.Select(pass => pass.Name), Is.EqualTo(new[] { "Forward", "Depth" }));
            foreach (var stage in shader.Passes.SelectMany(pass => pass.Stages))
            {
                Assert.That(stage.Code, Is.Null.Or.Empty);
                Assert.That(stage.SourcePath, Is.Null.Or.Empty);
                Assert.That(stage.Language, Is.EqualTo(ShaderSourceLanguage.SpirV));
                Assert.That(stage.SpirV, Is.EqualTo(RecordingSpirVCompiler.Bytecode));
            }
            var runtime = VulkanShaderCompilerLibraryFactory.CreateForgeCompiler("missing-slang-" + Guid.NewGuid());
            foreach (var pass in shader.Passes)
                Assert.That(runtime.Compile(shader, pass.Name).Vertex.Code, Is.EqualTo(RecordingSpirVCompiler.Bytecode));
        }
        finally { Directory.Delete(directory, true); }
    }

    [TestCase("json", "{\"precompileShaders\":true}")]
    [TestCase("yaml", "precompileShaders: true")]
    public async Task PrecompilationSettingsDisableDefaultCompilerPackaging(string extension, string content)
    {
        var directory = Path.Combine(TestContext.CurrentContext.WorkDirectory, "spirv-config-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        try
        {
            File.WriteAllText(Path.Combine(directory, "igdrasil.build." + extension), content);
            var request = new ProjectBuildPipeline().CreateBuildRequests(new ProjectBuildRequest
            {
                ProjectRoot = directory, TargetProjectPath = Path.Combine(directory, "Game.csproj"),
                DistributionDirectory = Path.Combine(directory, "dist"), StagingDirectory = Path.Combine(directory, "staging")
            }).Single();
            Assert.That(request.PrecompileShaders, Is.True);
            Assert.That(await SlangCompilerDeployment.CopyAsync(request), Is.Empty);
        }
        finally { Directory.Delete(directory, true); }
    }

    [Test]
    public void PrecompilationRequiresAssetPackingBeforeOutputCleanup()
    {
        var directory = Path.Combine(TestContext.CurrentContext.WorkDirectory, "spirv-validation-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        var sentinel = Path.Combine(directory, "keep.txt");
        File.WriteAllText(sentinel, "existing distribution");
        try
        {
            var error = Assert.ThrowsAsync<InvalidOperationException>((Func<Task>)(async () =>
                await new ProjectBuildPipeline().BuildAsync(new ProjectBuildRequest
                {
                    ProjectRoot = directory, TargetProjectPath = Path.Combine(directory, "Game.csproj"),
                    DistributionDirectory = directory, StagingDirectory = Path.Combine(directory, "staging"),
                    PackAssets = false, PrecompileShaders = true
                })));
            Assert.That(error!.Message, Does.Contain("asset packing"));
            Assert.That(File.ReadAllText(sentinel), Is.EqualTo("existing distribution"));
        }
        finally { Directory.Delete(directory, true); }
    }

    [Test]
    public void InvalidBytecodeIsRejected()
    {
        Assert.Throws<ArgumentException>((Action)(() => ShaderStageDefinition.FromSpirV(
            IgdrasilEngine.Engine.Bifrost.Enums.ShaderType.VertexShader, new byte[20])));
    }
}
