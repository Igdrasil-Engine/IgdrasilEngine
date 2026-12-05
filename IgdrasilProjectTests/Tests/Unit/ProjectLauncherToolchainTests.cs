using System.Reflection;
using IgdrasilEngine.Editor.Build;

namespace IgdrasilProjectTests.Tests.Unit;

[TestFixture]
public class ProjectLauncherToolchainTests
{
    private string _root = null!;

    [SetUp]
    public void CreateInstallation() => _root = Path.Combine(Path.GetTempPath(), "igdrasil-toolchain-" + Guid.NewGuid().ToString("N"));

    [TearDown]
    public void RemoveInstallation()
    {
        var path = Path.GetFullPath(_root);
        var temp = Path.GetFullPath(Path.GetTempPath());
        if (!path.StartsWith(temp, StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("Test directory escaped TEMP.");
        if (Directory.Exists(path)) Directory.Delete(path, recursive: true);
    }

    [TestCase(false)]
    [TestCase(true)]
    public void FindsVcVarsFromBothMsBuildLayoutsInCustomInstallation(bool amd64)
    {
        var bin = Path.Combine(_root, "MSBuild", "Current", "Bin");
        if (amd64) bin = Path.Combine(bin, "amd64");
        var script = WriteScript("VC", "Auxiliary", "Build", "vcvars64.bat");
        Assert.That(FindEnvironment(Path.Combine(bin, "MSBuild.exe")), Is.EqualTo(script));
    }

    [Test]
    public void FindsDeveloperCommandScriptWhenVcVarsIsAbsent()
    {
        var script = WriteScript("Common7", "Tools", "VsDevCmd.bat");
        var msbuild = Path.Combine(_root, "MSBuild", "Current", "Bin", "MSBuild.exe");
        Assert.That(FindEnvironment(msbuild), Is.EqualTo(script));
    }

    private string WriteScript(params string[] parts)
    {
        var path = Path.Combine(new[] { _root }.Concat(parts).ToArray());
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, "@echo off");
        return path;
    }

    private static string? FindEnvironment(string msbuild) => (string?)typeof(ProjectLauncherBuilder)
        .GetMethod("FindVcEnvironmentScriptPath", BindingFlags.NonPublic | BindingFlags.Static)!
        .Invoke(null, new object[] { msbuild });
}
