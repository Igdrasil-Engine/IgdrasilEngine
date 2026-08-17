namespace IgdrasilEngine.Engine.Bifrost.Core.PhysicalDevice;

public sealed class QueueFamilyProperties
{
    public QueueFamilyProperties(IReadOnlyList<QueueFamilyDescription> families)
    {
        Families = families;
    }

    public IReadOnlyList<QueueFamilyDescription> Families { get; }
    
    public bool HasGraphicsQueue => Families.Any(static family => family is { SupportsGraphics: true, QueueCount: > 0 });

    public bool HasComputeQueue => Families.Any(static family => family is { SupportsCompute: true, QueueCount: > 0 });

    public bool HasTransferQueue => Families.Any(static family => family is { SupportsTransfer: true, QueueCount: > 0 });

    public bool HasPresentQueue => Families.Any(static family => family is { SupportsPresentation: true, QueueCount: > 0 });

    public QueueFamilyDescription? FirstGraphicsFamily =>
        Families.FirstOrDefault(static family => family is { SupportsGraphics: true, QueueCount: > 0 });

    public QueueFamilyDescription? FirstGraphicsPresentFamily =>
        Families.FirstOrDefault(static family => family is { SupportsGraphics: true, SupportsPresentation: true, QueueCount: > 0 });

    public QueueFamilyDescription? FirstComputeFamily =>
        Families.FirstOrDefault(static family => family is { SupportsCompute: true, QueueCount: > 0 });

    public QueueFamilyDescription? FirstTransferFamily =>
        Families.FirstOrDefault(static family => family is { SupportsTransfer: true, QueueCount: > 0 });

    public QueueFamilyDescription? FirstPresentFamily =>
        Families.FirstOrDefault(static family => family is { SupportsPresentation: true, QueueCount: > 0 });
}
