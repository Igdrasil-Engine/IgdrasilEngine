namespace IgdrasilProjectTests.Tests.Integration;

[TestFixture]
[NonParallelizable]
public class ForgeIdentityIntegrationTests
{
    [TestCase(1u)]
    [TestCase(4u)]
    public void ObjectMaterialIdsAndIntegerAttachmentsSurviveRasterComputeAndMsaa(uint samples)
    {
        var compiler = Environment.GetEnvironmentVariable("IGDRASIL_TEST_SLANGC");
        if (string.IsNullOrWhiteSpace(compiler) || !File.Exists(compiler)) Assert.Ignore("Requires IGDRASIL_TEST_SLANGC and Vulkan validation layers.");
        ForgeIdentityScenario.Run(compiler!,samples);
    }
}
