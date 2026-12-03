namespace IgdrasilProjectTests.Tests.Integration;

[TestFixture]
[NonParallelizable]
public class ForgePropertiesIntegrationTests
{
    [Test]
    public void NamedPropertiesTexturesMatricesAndSnapshotsReachGraphicsAndCompute()
    {
        var compiler = Environment.GetEnvironmentVariable("IGDRASIL_TEST_SLANGC");
        if (string.IsNullOrWhiteSpace(compiler) || !File.Exists(compiler)) Assert.Ignore("Requires IGDRASIL_TEST_SLANGC and Vulkan validation layers.");
        ForgePropertiesScenario.Run(compiler!);
    }
}
