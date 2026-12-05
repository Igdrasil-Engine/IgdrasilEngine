using IgdrasilEngine.Engine.Bifrost.Core.LogicalDevice;
using IgdrasilEngine.Engine.Bifrost.Core.RenderPaths;
using IgdrasilEngine.Engine.Bifrost.Vulkan.RenderPaths;

namespace IgdrasilProjectTests.Tests.Unit;

[TestFixture]
public class RenderPathSelectorTests
{
    [Test]
    public void RenderPathSelector_PrefersHighestPriorityCompatiblePath()
    {
        var renderPaths = new[]
        {
            new RenderPathDescriptor(
                "Legacy",
                "Legacy",
                RenderPathKind.LegacyRenderPass,
                priority: 100,
                supportedModes: [RenderPathExecutionMode.Presentation]),
            new RenderPathDescriptor(
                "Dynamic",
                "Dynamic",
                RenderPathKind.DynamicRendering,
                priority: 300,
                supportedModes: [RenderPathExecutionMode.Presentation])
        };

        var selected = RenderPathSelector.SelectBest(
            renderPaths,
            new RenderPathSelectionRequest(RenderPathExecutionMode.Presentation));

        Assert.That(selected.Id, Is.EqualTo("Dynamic"));
    }

    [Test]
    public void RenderPathSelector_RespectsExecutionMode()
    {
        var renderPaths = new[]
        {
            new RenderPathDescriptor(
                "PresentationOnly",
                "PresentationOnly",
                RenderPathKind.DynamicRendering,
                priority: 300,
                supportedModes: [RenderPathExecutionMode.Presentation]),
            new RenderPathDescriptor(
                "Headless",
                "Headless",
                RenderPathKind.TransferOnly,
                priority: 100,
                supportedModes: [RenderPathExecutionMode.Headless])
        };

        var selected = RenderPathSelector.SelectBest(
            renderPaths,
            new RenderPathSelectionRequest(RenderPathExecutionMode.Headless));

        Assert.That(selected.Id, Is.EqualTo("Headless"));
    }

    [Test]
    public void RenderPathSelector_RespectsPreferredKindsBeforePriority()
    {
        var renderPaths = new[]
        {
            new RenderPathDescriptor(
                "Dynamic",
                "Dynamic",
                RenderPathKind.DynamicRendering,
                priority: 300,
                supportedModes: [RenderPathExecutionMode.Presentation]),
            new RenderPathDescriptor(
                "Legacy",
                "Legacy",
                RenderPathKind.LegacyRenderPass,
                priority: 100,
                supportedModes: [RenderPathExecutionMode.Presentation])
        };

        var selected = RenderPathSelector.SelectBest(
            renderPaths,
            new RenderPathSelectionRequest(
                RenderPathExecutionMode.Presentation,
                preferredKinds: [RenderPathKind.LegacyRenderPass]));

        Assert.That(selected.Id, Is.EqualTo("Legacy"));
    }

    [Test]
    public void VulkanRenderPathCatalog_EnablesDynamicPathOnlyWhenFeatureIsRequested()
    {
        var withoutDynamic = VulkanRenderPathCatalog.Build(new LogicalDeviceFeatureRequirements());
        var withDynamic = VulkanRenderPathCatalog.Build(new LogicalDeviceFeatureRequirements
        {
            DynamicRendering = true
        });

        using (Assert.EnterMultipleScope())
        {
            Assert.That(
                withoutDynamic.Any(path => path.Id == "Vulkan.DynamicRendering" && path.IsAvailable),
                Is.False);
            Assert.That(
                withDynamic.Any(path => path.Id == "Vulkan.DynamicRendering" && path.IsAvailable),
                Is.True);
        }
    }
}
