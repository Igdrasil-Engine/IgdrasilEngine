using NUnit.Framework;

namespace IgdrasilEngine.Testing.Visual.Mocks;

public static class MockRenderAssert
{
    public static void ContextCalled(MockRenderContext context, string methodName, int minimumCount = 1, DateTime? before = null, DateTime? after = null)
    {
        var count = context.CountCalls(methodName, before, after);
        Assert.That(
            count,
            Is.GreaterThanOrEqualTo(minimumCount),
            $"Expected render context method '{methodName}' to be called at least {minimumCount} times, but found {count}.");
    }

    public static void PipelineWasLoaded(MockGraphicsPipeline pipeline)
    {
        Assert.That(pipeline.LoadCount, Is.GreaterThan(0), "Expected mock graphics pipeline to be loaded.");
    }
}
