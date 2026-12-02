using IgdrasilEngine.Editor.Build;

namespace IgdrasilProjectTests.Tests.Unit;

[TestFixture]
public class BifrostBuildStampTests
{
    private string _root=null!,_project=null!,_header=null!,_library=null!;
    [SetUp]
    public void SetUp()
    {
        _root=Path.Combine(Path.GetTempPath(),"bifrost-build-stamp-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Path.Combine(_root,"Bifrost"));
        Directory.CreateDirectory(Path.Combine(_root,"sdk","Include","vulkan"));
        _project=Path.Combine(_root,"Bifrost.vcxproj");
        File.WriteAllText(_project,"<Project><PropertyGroup><VulkanSdkDir>sdk</VulkanSdkDir></PropertyGroup></Project>");
        _header=Path.Combine(_root,"Bifrost","CommandBuffer.h");File.WriteAllText(_header,"layout-A");
        _library=Path.Combine(_root,"Bifrost.dll");File.WriteAllText(_library,"binary-A");
        File.WriteAllText(Path.Combine(_root,"sdk","Include","vulkan","vulkan_raii.hpp"),"SDK-A");
    }
    [TearDown]
    public void TearDown(){if(Directory.Exists(_root))Directory.Delete(_root,true);}
    [Test]
    public void ExistingLibraryWithoutVerifiedBuildStampMustNotBeTrusted()
    {
        var fingerprint=BifrostBuildStamp.Compute(_project,"Debug");
        Assert.That(BifrostBuildStamp.IsCurrent(_library,fingerprint),Is.False);
        BifrostBuildStamp.Record(_library,fingerprint);
        Assert.That(BifrostBuildStamp.IsCurrent(_library,fingerprint),Is.True);
    }
    [Test]
    public void HeaderReplacementWithPreservedTimestampAndLengthInvalidatesNativeBuild()
    {
        var fingerprint=BifrostBuildStamp.Compute(_project,"Debug");BifrostBuildStamp.Record(_library,fingerprint);
        var time=File.GetLastWriteTimeUtc(_header);File.WriteAllText(_header,"layout-B");File.SetLastWriteTimeUtc(_header,time);
        var changed=BifrostBuildStamp.Compute(_project,"Debug");
        Assert.That(changed,Is.Not.EqualTo(fingerprint));
        Assert.That(BifrostBuildStamp.IsCurrent(_library,changed),Is.False);
    }
    [Test]
    public void ReplacingOnlyTheDllInvalidatesItsVerifiedStamp()
    {
        var fingerprint=BifrostBuildStamp.Compute(_project,"Debug");BifrostBuildStamp.Record(_library,fingerprint);
        var time=File.GetLastWriteTimeUtc(_library);File.WriteAllText(_library,"binary-B");File.SetLastWriteTimeUtc(_library,time);
        Assert.That(BifrostBuildStamp.IsCurrent(_library,fingerprint),Is.False);
    }
    [Test]
    public void SdkHeadersAndConfigurationParticipateInNativeBuildIdentity()
    {
        var fingerprint=BifrostBuildStamp.Compute(_project,"Debug");
        Assert.That(BifrostBuildStamp.Compute(_project,"Release"),Is.Not.EqualTo(fingerprint));
        var header=Path.Combine(_root,"sdk","Include","vulkan","vulkan_raii.hpp");
        var time=File.GetLastWriteTimeUtc(header);File.WriteAllText(header,"SDK-B");File.SetLastWriteTimeUtc(header,time);
        Assert.That(BifrostBuildStamp.Compute(_project,"Debug"),Is.Not.EqualTo(fingerprint));
    }
}