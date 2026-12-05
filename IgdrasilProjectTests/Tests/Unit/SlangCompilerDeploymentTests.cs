using System.IO.Compression;
using IgdrasilEngine.Editor.Build;

namespace IgdrasilProjectTests.Tests.Unit;

[TestFixture]
public class SlangCompilerDeploymentTests
{
    private string _root = null!;

    [SetUp]
    public void SetUp()
    {
        _root = Path.Combine(Path.GetTempPath(), "slang-deployment-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_root);
    }

    [TearDown]
    public void TearDown()
    {
        if (Directory.Exists(_root)) Directory.Delete(_root, recursive: true);
    }

    [TestCase(false)]
    [TestCase(true)]
    public async Task CopiesCompleteLocalDistributionWhenExplicitlyEnabled(bool precompile)
    {
        foreach (var name in new[] { "bin/slangc.exe", "bin/slang-compiler.dll", "lib/slang-standard-module-test/std.slang-module", "LICENSE" })
        {
            var path = Path.Combine(_root, "source", "win-x64", name);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, name);
        }
        var files = await SlangCompilerDeployment.CopyAsync(Request("source/$(RuntimeIdentifier)", precompile: precompile));
        Assert.That(files, Has.Count.EqualTo(4));
        Assert.That(File.ReadAllText(Path.Combine(_root, "dist", "tools", "slang", "lib", "slang-standard-module-test", "std.slang-module")),
            Is.EqualTo("lib/slang-standard-module-test/std.slang-module"));
    }

    [Test]
    public async Task ForgeIncludesRuntimeCompilerByDefaultEvenWithPrecompiledAssets()
    {
        var compiler=Path.Combine(_root,"source","bin","slangc.exe");
        Directory.CreateDirectory(Path.GetDirectoryName(compiler)!);
        File.WriteAllText(compiler,"compiler fixture");
        var request=new ProjectBuildRequest { ProjectRoot=_root, TargetProjectPath=Path.Combine(_root,"Game.csproj"), StagingDirectory=Path.Combine(_root,"staging"), DistributionDirectory=Path.Combine(_root,"dist"), RuntimeIdentifier="win-x64", SlangDistributionDirectory="source", PrecompileShaders=true, UseForgeRuntime=true };
        var files=await SlangCompilerDeployment.CopyAsync(request);
        Assert.That(files,Has.Count.EqualTo(1));
        Assert.That(File.Exists(Path.Combine(_root,"dist","tools","slang","bin","slangc.exe")),Is.True);
    }
    [Test]
    public async Task DisabledCompilerDoesNotDownloadOrCreateDirectories()
    {
        var files = await SlangCompilerDeployment.CopyAsync(Request("missing", enabled: false));
        Assert.That(files, Is.Empty);
        Assert.That(Directory.Exists(Path.Combine(_root, "dist")), Is.False);
    }

    [Test]
    public void MaterializesLinuxSharedLibraryAliases()
    {
        var archive = Path.Combine(_root, "release.zip");
        using (var zip = ZipFile.Open(archive, ZipArchiveMode.Create))
        {
            Write(zip, "lib/libslang.so", "libslang-compiler.so", link: true);
            Write(zip, "lib/libslang-compiler.so", "libslang-compiler.so.1", link: true);
            Write(zip, "lib/libslang-compiler.so.1", "ELF-fixture");
        }
        var output = Path.Combine(_root, "cache");
        SlangPackageCache.ExtractZip(archive, output);
        Assert.That(File.ReadAllText(Path.Combine(output, "lib", "libslang.so")), Is.EqualTo("ELF-fixture"));
        Assert.That(File.ReadAllText(Path.Combine(output, "lib", "libslang-compiler.so")), Is.EqualTo("ELF-fixture"));
    }

    [TestCase("../outside")]
    [TestCase("lib/../../../outside")]
    public void RejectsArchivePathsOutsideTheCache(string entry)
    {
        var archive = Path.Combine(_root, "release.zip");
        using (var zip = ZipFile.Open(archive, ZipArchiveMode.Create)) Write(zip, entry, "bad");
        Assert.Throws<InvalidDataException>(new Action(() => SlangPackageCache.ExtractZip(archive, Path.Combine(_root, "cache"))));
        Assert.That(File.Exists(Path.Combine(_root, "outside")), Is.False);
    }

    [Test]
    public void RejectsEscapingLibraryLinks()
    {
        var archive = Path.Combine(_root, "release.zip");
        using (var zip = ZipFile.Open(archive, ZipArchiveMode.Create)) Write(zip, "lib/libslang.so", "../../outside", link: true);
        Assert.Throws<InvalidDataException>(new Action(() => SlangPackageCache.ExtractZip(archive, Path.Combine(_root, "cache"))));
    }

    [Test]
    public async Task WindowsIcuRemainsExternalToEmbeddedBootstrapBytes()
    {
        var dll = Path.Combine(_root, "Bootstrap.dll");
        var deps = Path.Combine(_root, "Bootstrap.deps.json");
        var config = Path.Combine(_root, "Bootstrap.runtimeconfig.json");
        var icu = Path.Combine(_root, "icuuc72.1.0.3.dll");
        File.WriteAllBytes(dll, [1, 2, 3]);
        File.WriteAllText(deps, "{}");
        File.WriteAllText(config, "{}");
        File.WriteAllBytes(icu, [0xAA, 0xBB, 0xCC, 0xDD]);
        var header = await ProjectLauncherBuilder.BuildEmbeddedPayloadHeaderAsync(new LauncherBuildRequest
        {
            ProjectDirectory = _root, ProjectFilePath = "unused", OutputDirectory = _root,
            BootloaderName = "Game", EntryAssemblyName = "Bootstrap", BundleFileName = "assemblies.pack",
            BootstrapDllPath = dll, BootstrapDepsJsonPath = deps, BootstrapRuntimeConfigPath = config,
            BootstrapSupportFilePaths = [icu]
        }, default);
        Assert.That(header, Does.Contain("kExternalSupportFileNames[] = { L\"icuuc72.1.0.3.dll\" }"));
        Assert.That(header, Does.Not.Contain("0xAA, 0xBB, 0xCC, 0xDD"));
    }

    private ProjectBuildRequest Request(string source, bool enabled = true, bool precompile = false) => new()
    {
        ProjectRoot = _root, TargetProjectPath = Path.Combine(_root, "Game.csproj"),
        StagingDirectory = Path.Combine(_root, "staging"), DistributionDirectory = Path.Combine(_root, "dist"),
        RuntimeIdentifier = "win-x64", BundleSlangCompiler = enabled, SlangDistributionDirectory = source,
        PrecompileShaders = precompile
    };

    private static void Write(ZipArchive archive, string path, string content, bool link = false)
    {
        var entry = archive.CreateEntry(path);
        if (link) entry.ExternalAttributes = unchecked((int)0xA1FF0000);
        using var writer = new StreamWriter(entry.Open());
        writer.Write(content);
    }
}
