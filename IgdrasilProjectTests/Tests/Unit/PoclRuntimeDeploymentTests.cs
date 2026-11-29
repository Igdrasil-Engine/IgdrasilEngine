using IgdrasilEngine.Editor.Build;

namespace IgdrasilProjectTests.Tests.Unit;

[TestFixture]
public class PoclRuntimeDeploymentTests
{
    private string _root = null!;

    [SetUp]
    public void SetUp()
    {
        _root = Path.Combine(TestContext.CurrentContext.WorkDirectory, "pocl-deployment-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_root);
    }

    [TearDown]
    public void TearDown() => Directory.Delete(_root, true);

    [TestCase("json", "{\"targets\":[\"win-x64\",\"linux-x64\"],\"bundlePocl\":true,\"poclDistributionDirectory\":\"native/$(RuntimeIdentifier)\"}")]
    [TestCase("yaml", "targets: [win-x64, linux-x64]\nbundlePocl: true\npoclDistributionDirectory: native/$(RuntimeIdentifier)")]
    public void ManifestPropagatesPoclOptionsToEveryTarget(string extension, string content)
    {
        File.WriteAllText(Path.Combine(_root, "igdrasil.build." + extension), content);
        var requests = new ProjectBuildPipeline().CreateBuildRequests(Request());
        Assert.That(requests, Has.Count.EqualTo(2));
        foreach (var request in requests)
        {
            Assert.That(request.BundlePocl, Is.True);
            Assert.That(request.PoclDistributionDirectory, Is.EqualTo("native/$(RuntimeIdentifier)"));
        }
    }

    [Test]
    public void ExplicitRequestCanDisableManifestPackaging()
    {
        File.WriteAllText(Path.Combine(_root, "igdrasil.build.json"), "{\"bundlePocl\":true}");
        var request = new ProjectBuildPipeline().CreateBuildRequests(Request(enabled: false)).Single();
        Assert.That(request.BundlePocl, Is.False);
    }

    [Test]
    public async Task DisabledRuntimeDoesNotDownloadOrCreateOutput()
    {
        Assert.That(await PoclRuntimeDeployment.CopyAsync(Request()), Is.Empty);
        Assert.That(Directory.Exists(Path.Combine(_root, "dist")), Is.False);
    }

    [Test]
    public void IncompleteOverrideFailsBeforeDeployment()
    {
        Directory.CreateDirectory(Path.Combine(_root, "source"));
        var error = Assert.ThrowsAsync<FileNotFoundException>((Func<Task>)(async () =>
            await PoclRuntimeDeployment.CopyAsync(Request(enabled: true, source: "source"))));
        Assert.That(error!.Message, Does.Contain("incomplete"));
        Assert.That(Directory.Exists(Path.Combine(_root, "dist")), Is.False);
    }

    [Test]
    public void CopyPreservesTransitiveLibrariesKernelDataAndNotices()
    {
        var source = Path.Combine(_root, "source");
        foreach (var relative in new[] { "lib/libpocl.so.2", "lib/libLLVM.so.19.1", "bin/clang-19", "share/pocl/kernel-generic.bc", "licenses/llvm/LICENSE" })
        {
            var file = Path.Combine(source, relative);
            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            File.WriteAllText(file, relative);
        }
        File.WriteAllText(Path.Combine(source, ".complete"), "cache-only");
        var target = Path.Combine(_root, "dist");
        PoclRuntimeDeployment.CopyTree(source, target, default);
        Assert.That(File.ReadAllText(Path.Combine(target, "lib", "libLLVM.so.19.1")), Is.EqualTo("lib/libLLVM.so.19.1"));
        Assert.That(File.ReadAllText(Path.Combine(target, "share", "pocl", "kernel-generic.bc")), Is.EqualTo("share/pocl/kernel-generic.bc"));
        Assert.That(File.Exists(Path.Combine(target, "licenses", "llvm", "LICENSE")), Is.True);
        Assert.That(File.Exists(Path.Combine(target, ".complete")), Is.False);
    }

    private ProjectBuildRequest Request(bool? enabled = null, string? source = null) => new()
    {
        ProjectRoot = _root, TargetProjectPath = Path.Combine(_root, "Game.csproj"),
        StagingDirectory = Path.Combine(_root, "staging"), DistributionDirectory = Path.Combine(_root, "dist"),
        RuntimeIdentifier = "win-x64", BundlePocl = enabled, PoclDistributionDirectory = source
    };
}
