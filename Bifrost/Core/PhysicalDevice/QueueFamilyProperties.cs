namespace IgdrasilEngine.Engine.Bifrost.Core.PhysicalDevice;

public sealed class QueueFamilyProperties
{
    public QueueFamilyProperties(IReadOnlyList<QueueFamilyDescription> families)
    {
        Families = families;
    }

    public IReadOnlyList<QueueFamilyDescription> Families { get; }

    public bool HasGraphicsQueue => Families.Any(static family => family.SupportsGraphics && family.QueueCount > 0);

    public bool HasComputeQueue => Families.Any(static family => family.SupportsCompute && family.QueueCount > 0);

    public bool HasTransferQueue => Families.Any(static family => family.SupportsTransfer && family.QueueCount > 0);

    public bool HasPresentQueue => Families.Any(static family => family.SupportsPresentation && family.QueueCount > 0);

    public QueueFamilyDescription? FirstGraphicsFamily =>
        Families.FirstOrDefault(static family => family.SupportsGraphics && family.QueueCount > 0);

    public QueueFamilyDescription? FirstComputeFamily =>
        Families.FirstOrDefault(static family => family.SupportsCompute && family.QueueCount > 0);

    public QueueFamilyDescription? FirstTransferFamily =>
        Families.FirstOrDefault(static family => family.SupportsTransfer && family.QueueCount > 0);

    public QueueFamilyDescription? FirstPresentFamily =>
        Families.FirstOrDefault(static family => family.SupportsPresentation && family.QueueCount > 0);
}
