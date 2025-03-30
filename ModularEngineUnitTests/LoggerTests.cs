
using IgdrasilEngine.Engine;
using IgdrasilEngine.Engine.Graphics;

namespace ModularEngineUnitTests;

public class Tests
{
    [SetUp]
    public void Setup()
    {
        
    }

    [Test]
    public void TestLogger()
    {
        Igdrasil.InitializeWindow(WindowOptions.Default, 8);
        Igdrasil.Start();
    }
}