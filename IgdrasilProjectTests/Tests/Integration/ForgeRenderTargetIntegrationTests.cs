namespace IgdrasilProjectTests.Tests.Integration;

[TestFixture]
[NonParallelizable]
public class ForgeRenderTargetIntegrationTests
{
    [Test]
    public void VulkanPassesPreserveStencilAndSampleStoredDepth()
    {
        var compiler = Environment.GetEnvironmentVariable("IGDRASIL_TEST_SLANGC");
        if (string.IsNullOrWhiteSpace(compiler) || !File.Exists(compiler))
            Assert.Ignore("This GPU integration test requires IGDRASIL_TEST_SLANGC pointing to the host Slang compiler and an available Vulkan display.");
        ForgeRenderTargetScenario.Run(compiler!, validation: true);
    }
}
