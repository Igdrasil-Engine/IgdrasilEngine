namespace IgdrasilProjectTests.Tests.Integration;

[TestFixture]
[NonParallelizable]
public class ForgeAutomaticPassIntegrationTests
{
    [Test]
    public void RunePipelineSchedulesTargetsAndRunsPrecompiledPasses()
    {
        var compiler = Environment.GetEnvironmentVariable("IGDRASIL_TEST_SLANGC");
        if (string.IsNullOrWhiteSpace(compiler) || !File.Exists(compiler)) Assert.Ignore("Requires IGDRASIL_TEST_SLANGC, a Vulkan display and validation layers.");
        ForgeAutomaticPassScenario.Run(compiler!);
    }
}
