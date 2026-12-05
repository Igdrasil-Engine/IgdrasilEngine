namespace IgdrasilProjectTests.Tests.Integration;

[TestFixture]
[NonParallelizable]
public class ForgeGameApplicationIntegrationTests
{
    [Test]
    public void RealWindowInputDetachesAcrossConsecutiveApplicationRuns()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("IGDRASIL_TEST_SLANGC")))
            Assert.Ignore("Requires the configured Vulkan integration-test environment and validation layers.");
        ForgeGameApplicationScenario.Run();
    }
}
