using IgdrasilEngine.Editor.Tools;
using IgdrasilEngine.Engine.Bifrost.Forge;
using IgdrasilEngine.Engine.Bifrost.Primitives.Shaders;
using IgdrasilEngine.Engine.Bifrost.Shaders.Compilation;
using IgdrasilEngine.Engine.Bifrost.Shaders.Models;
using IgdrasilEngine.Engine.Bifrost.Shaders.Rune.Syntax;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.IO.AssetBundle;
using IgdrasilEngine.Engine.IO.AssetBundle.Serializers;
using IgdrasilEngine.Engine.Rendering;
using IgdrasilEngine.Engine.Rendering.Components;
using IgdrasilEngine.Engine.SceneManagement;
using IgdrasilEngine.Engine.Transformables;
using IgdrasilProjectTests.Tests.Integration;

namespace IgdrasilProjectTests.Tests.Unit;

[TestFixture]
public class ForgeIdentityTests
{
    [Test]
    public void FullKeysRemainUniqueStableAndReversible()
    {
        var registry = new ForgeObjectIdRegistry(); var entity = Guid.NewGuid();
        var ids = Enumerable.Range(0,10000).Select(index => registry.GetOrCreate(entity,index,ForgeObjectIdMode.EntityMesh)).ToArray();
        Assert.That(ids.Distinct().Count(),Is.EqualTo(ids.Length)); Assert.That(ids,Has.None.Zero);
        for (var index = 0; index < ids.Length; index++)
        {
            Assert.That(registry.GetOrCreate(entity,index,ForgeObjectIdMode.EntityMesh),Is.EqualTo(ids[index]));
            Assert.That(registry.TryResolve(ids[index],out var identity),Is.True);
            Assert.That(identity,Is.EqualTo(new ForgeObjectIdentity(entity,index)));
        }
        var grouped = registry.GetOrCreate(entity,0,ForgeObjectIdMode.Entity);
        Assert.That(registry.GetOrCreate(entity,999,ForgeObjectIdMode.Entity),Is.EqualTo(grouped));
        Assert.That(ids,Does.Not.Contain(grouped));
        Assert.That(registry.TryResolve(0,out _),Is.False);
        Assert.That(registry.GetOrCreate(Guid.NewGuid(),0,ForgeObjectIdMode.EntityMesh),Is.Not.EqualTo(ids[0]));
    }

    [Test]
    public void InvalidIdentityKeysAreRejected()
    {
        var registry = new ForgeObjectIdRegistry();
        Assert.Throws<ArgumentException>((Action)(() => registry.GetOrCreate(Guid.Empty)));
        Assert.Throws<ArgumentOutOfRangeException>((Action)(() => registry.GetOrCreate(Guid.NewGuid(),-1)));
        Assert.Throws<ArgumentOutOfRangeException>((Action)(() => registry.GetOrCreate(Guid.NewGuid(),0,(ForgeObjectIdMode)123)));
    }

    [Test]
    public void MeshIndicesSurviveVisibilityChangesAndRemovalWithoutReuse()
    {
        var scene = new Scene(); var entity = new Entity(); entity.AddComponent(new FTransform3D()); scene.Entities.Add(entity);
        var a = new MeshRenderer(); var b = new MeshRenderer { IsVisible = false };
        entity.AddComponent(a); entity.AddComponent(b); var renderer = new SceneRenderer();
        renderer.Capture(scene);
        Assert.That(a.MeshIndex,Is.EqualTo(0)); Assert.That(b.MeshIndex,Is.EqualTo(1));
        a.IsVisible = false; b.IsVisible = true; renderer.Capture(scene);
        Assert.That(a.MeshIndex,Is.EqualTo(0)); Assert.That(b.MeshIndex,Is.EqualTo(1));
        entity.RemoveComponent(b); var c = new MeshRenderer(); entity.AddComponent(c); new SceneRenderer().Capture(scene);
        Assert.That(c.MeshIndex,Is.EqualTo(2));
        c.MeshIndex = a.MeshIndex;
        Assert.Throws<InvalidOperationException>((Action)(() => renderer.Capture(scene)));
    }

    [Test]
    public void IntegerTargetsInputsAndPropertiesRoundTripThroughBuilderAndBundle()
    {
        var parsed = RuneShaderDefinition.Parse(ForgeIdentityScenario.Source);
        Assert.That(RuneShaderDefinition.Parse(parsed.ToEditable(parsed.Name!)),Is.EqualTo(parsed));
        Assert.That(new ForgeRenderPipelinePlan(parsed).Passes.Count,Is.EqualTo(3));
        var folder = Path.Combine(TestContext.CurrentContext.WorkDirectory,"ids-"+Guid.NewGuid().ToString("N")); Directory.CreateDirectory(folder);
        try
        {
            var path = Path.Combine(folder,"ids.rune"); File.WriteAllText(path,ForgeIdentityScenario.Source);
            var shader = VulkanShaderAssetPrecompiler.Compile(path,new ShaderCompilerLibrary([new RecordingSpirVCompiler()]));
            var bundle = new AssetBundle(); var id = Guid.NewGuid(); bundle.Serialize(id,shader);
            var serializer = new AssetBundleBinarySerializer();
            var loaded = (SpirVShaderDefinition)serializer.Deserialize(serializer.Serialize(bundle))!.Deserialize(id);
            Assert.That(loaded.RenderTargets,Is.EqualTo(parsed.RenderTargets));
            Assert.That(loaded.Passes.Select(pass => pass.Execution),Is.EqualTo(parsed.Passes.Select(pass => pass.Execution)));
            Assert.That(loaded.Passes[1].Execution!.InputIdsIndex,Is.EqualTo(1));
            using var parameters = new ForgeParameters([new(ShaderPropertyType.UIntTexture2D,"Identifiers","\"\"")]);
            Assert.That(parameters.Layout.TextureCount,Is.EqualTo(1));
            Assert.That(ShaderPropertyDefinition.ParseType("UIntTexture2D"),Is.EqualTo(ShaderPropertyType.UIntTexture2D));
        }
        finally { Directory.Delete(folder,true); }
    }

    [TestCase("InputIds \"Scene\" 1","InputIds \"Scene\" 0")]
    [TestCase("InputIds \"Scene\" 1","InputIds \"Copied\"")]
    [TestCase("InputIds \"Scene\" 1","InputIds \"Scene\" 7")]
    [TestCase("InputIds \"Scene\" 1","InputColor \"Scene\" 1")]
    public void InvalidIntegerInputsFailBeforeGpuWork(string before, string after) =>
        Assert.Throws<ArgumentException>((Action)(() => new ForgeRenderPipelinePlan(RuneShaderDefinition.Parse(ForgeIdentityScenario.Source.Replace(before,after,StringComparison.Ordinal)))));
}
