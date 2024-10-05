using IgdrasilEngine.Engine.IO;
using OmnioFramework;

namespace GameTests;

[TestFixture]
public class TestPackage
{

    [Test]
    public void TestPackageInfo()
    {
        var packageInfo = new PackageInfo("TestPackage", "", "1.0.0", "", "1.0.0");
        var json = JsonUtils.Serialize(packageInfo);
        Console.WriteLine(json);
    }
    
}