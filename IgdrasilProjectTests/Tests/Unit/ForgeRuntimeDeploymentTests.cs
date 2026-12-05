using IgdrasilEngine.Editor.Build;
using IgdrasilEngine.Editor.Build.Graph;
using IgdrasilEngine.Editor.Build.Nodes;

namespace IgdrasilProjectTests.Tests.Unit;

[TestFixture]
public class ForgeRuntimeDeploymentTests
{
    private string _root = null!;

    [SetUp]
    public void SetUp() => _root = Path.Combine(Path.GetTempPath(), "forge-deployment-" + Guid.NewGuid().ToString("N"));

    [TearDown]
    public void TearDown()
    {
        if (Directory.Exists(_root))
            Directory.Delete(_root, recursive: true);
    }

    [TestCase("Debug")]
    [TestCase("Release")]
    public void CopiesBothLibrariesUsingProjectRelativeConfigurationPath(string configuration)
    {
        var native = Path.Combine(_root, "native", configuration);
        Directory.CreateDirectory(native);
        File.WriteAllText(Path.Combine(native, "Bifrost.dll"), configuration);
        File.WriteAllText(Path.Combine(native, "glfw3.dll"), "glfw");
        var request = Request("native/$(Configuration)/Bifrost.dll", configuration);

        ForgeRuntimeDeployment.Copy(request);
        File.WriteAllText(Path.Combine(request.DistributionDirectory, "Bifrost.dll"), "stale");
        var files = ForgeRuntimeDeployment.Copy(request);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(files, Has.Count.EqualTo(2));
            Assert.That(File.ReadAllText(Path.Combine(request.DistributionDirectory, "Bifrost.dll")), Is.EqualTo(configuration));
            Assert.That(File.ReadAllText(Path.Combine(request.DistributionDirectory, "glfw3.dll")), Is.EqualTo("glfw"));
        }
    }

    [TestCase("Debug")]
    [TestCase("Release")]
    public async Task AsyncPreparationUsesExistingLibrariesWithoutNativeBuild(string configuration)
    {
        var native = Path.Combine(_root, "native", configuration);
        Directory.CreateDirectory(native);
        File.WriteAllText(Path.Combine(native, "Bifrost.dll"), configuration);
        File.WriteAllText(Path.Combine(native, "glfw3.dll"), "glfw");
        var request = Request("native/$(Configuration)/Bifrost.dll", configuration);
        var files = await ForgeRuntimeDeployment.CopyAsync(request);
        Assert.That(files, Has.Count.EqualTo(2));
        Assert.That(File.ReadAllText(Path.Combine(request.DistributionDirectory, "Bifrost.dll")), Is.EqualTo(configuration));
    }

    [Test]
    public async Task AsyncLegacyPreparationDoesNotCreateDirectoriesOrRequireToolchain()
    {
        var files = await ForgeRuntimeDeployment.CopyAsync(new ProjectBuildRequest
        {
            TargetProjectPath = Path.Combine(_root, "Game.csproj"), ProjectRoot = _root,
            StagingDirectory = Path.Combine(_root, "staging"), DistributionDirectory = Path.Combine(_root, "output"),
            UseForgeRuntime = false
        });
        Assert.That(files, Is.Empty);
        Assert.That(Directory.Exists(_root), Is.False);
    }

    [Test]
    public void UsesMatchingEngineBuildOutputByDefault()
    {
        var native = Path.Combine(_root, "Bifrost", "bin", "x64", "Debug");
        Directory.CreateDirectory(native);
        File.WriteAllText(Path.Combine(native, "Bifrost.dll"), "bifrost");
        File.WriteAllText(Path.Combine(native, "glfw3.dll"), "glfw");

        Assert.That(ForgeRuntimeDeployment.Copy(Request(null)), Has.Count.EqualTo(2));
    }

    [TestCase("Bifrost.dll")]
    [TestCase("glfw3.dll")]
    public void RejectsMissingDependencyBeforeCopyingAnyFiles(string missing)
    {
        var native = Path.Combine(_root, "native");
        Directory.CreateDirectory(native);
        foreach (var name in new[] { "Bifrost.dll", "glfw3.dll" })
            if (name != missing) File.WriteAllText(Path.Combine(native, name), name);
        var request = Request("native/Bifrost.dll");

        var error = Assert.Throws<FileNotFoundException>(new TestDelegate(() => ForgeRuntimeDeployment.Copy(request)));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(error!.FileName, Is.EqualTo(Path.Combine(native, missing)));
            Assert.That(Directory.Exists(request.DistributionDirectory), Is.False);
        }
    }

    [Test]
    public void AllowsNativeSourceAlreadyInOutputDirectory()
    {
        var output = Path.Combine(_root, "output");
        Directory.CreateDirectory(output);
        File.WriteAllText(Path.Combine(output, "Bifrost.dll"), "bifrost");
        File.WriteAllText(Path.Combine(output, "glfw3.dll"), "glfw");

        Assert.That(ForgeRuntimeDeployment.Copy(Request("output/Bifrost.dll")), Has.Count.EqualTo(2));
    }

    [Test]
    public void LegacyLaunchDoesNotRequireForgeLibraries()
    {
        var request = new ProjectBuildRequest
        {
            TargetProjectPath = Path.Combine(_root, "Game.csproj"),
            ProjectRoot = _root,
            StagingDirectory = Path.Combine(_root, "output"),
            DistributionDirectory = Path.Combine(_root, "output"),
            UseForgeRuntime = false
        };

        Assert.That(ForgeRuntimeDeployment.Copy(request), Is.Empty);
        Assert.That(Directory.Exists(_root), Is.False);
    }

    [Test]
    public async Task DistributionUsesConfiguredRuntimeInsteadOfStaleStagingLibraries()
    {
        var native = Path.Combine(_root, "native");
        var staging = Path.Combine(_root, "staging");
        Directory.CreateDirectory(native);
        Directory.CreateDirectory(staging);
        foreach (var name in new[] { "Bifrost.dll", "glfw3.dll" })
        {
            File.WriteAllText(Path.Combine(native, name), "current-" + name);
            File.WriteAllText(Path.Combine(staging, name), "stale");
        }
        var request = new ProjectBuildRequest
        {
            TargetProjectPath = Path.Combine(_root, "Game.csproj"),
            ProjectRoot = _root,
            StagingDirectory = staging,
            DistributionDirectory = Path.Combine(_root, "dist"),
            BifrostNativeLibraryPath = "native/Bifrost.dll",
            BuildBootloader = false,
            BundleSlangCompiler = false
        };
        var context = new BuildContext(request);
        context.SetArtifact("entry-assembly-name", "Game");
        context.SetArtifact("bootstrap-assembly-name", "Game.Bootstrap");
        context.SetArtifact("bundled-assemblies", Array.Empty<string>());

        await new CopyDistributionNode().ExecuteAsync(context);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(File.ReadAllText(Path.Combine(request.DistributionDirectory, "Bifrost.dll")), Is.EqualTo("current-Bifrost.dll"));
            Assert.That(File.ReadAllText(Path.Combine(request.DistributionDirectory, "glfw3.dll")), Is.EqualTo("current-glfw3.dll"));
        }
    }

    private ProjectBuildRequest Request(string? source, string configuration = "Debug") => new()
    {
        TargetProjectPath = Path.Combine(_root, "Game.csproj"),
        ProjectRoot = _root,
        StagingDirectory = Path.Combine(_root, "output"),
        DistributionDirectory = Path.Combine(_root, "output"),
        Configuration = configuration,
        BifrostNativeLibraryPath = source
    };
}
