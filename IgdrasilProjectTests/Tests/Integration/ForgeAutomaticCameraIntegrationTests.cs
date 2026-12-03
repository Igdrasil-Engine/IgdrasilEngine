namespace IgdrasilProjectTests.Tests.Integration;

[TestFixture]
[NonParallelizable]
public class ForgeAutomaticCameraIntegrationTests
{
    [Test]
    public void AutomaticMatricesFollowEachPassCameraAndActualTargetWithoutSetMatrix()
    {
        var compiler = Environment.GetEnvironmentVariable("IGDRASIL_TEST_SLANGC");
        if (string.IsNullOrWhiteSpace(compiler) || !File.Exists(compiler)) Assert.Ignore("Requires IGDRASIL_TEST_SLANGC and Vulkan validation layers.");
        ForgeAutomaticCameraScenario.Run(compiler!);
    }
}
