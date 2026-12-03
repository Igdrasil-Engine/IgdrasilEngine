using IgdrasilEngine.Engine.Bifrost.Forge;

namespace IgdrasilProjectTests.Tests.Integration;

[TestFixture]
[NonParallelizable]
public class ForgeComputePassIntegrationTests
{
    [TestCase(ForgeRenderTargetColorFormat.Rgba8)]
    [TestCase(ForgeRenderTargetColorFormat.Rgba16Float)]
    [TestCase(ForgeRenderTargetColorFormat.Rgba32Float)]
    public void ComputeResultsFlowThroughGraphicsAndComputePasses(ForgeRenderTargetColorFormat format)
    {
        var compiler = Environment.GetEnvironmentVariable("IGDRASIL_TEST_SLANGC");
        if (string.IsNullOrWhiteSpace(compiler) || !File.Exists(compiler)) Assert.Ignore("Requires IGDRASIL_TEST_SLANGC and a Vulkan display with validation layers.");
        ForgeComputePassScenario.Run(compiler!,format);
    }
}
