namespace IgdrasilEngine.Engine.Bifrost.Core.PhysicalDevice;

public sealed class QueueFamilyDescription
{
    public QueueFamilyDescription(
        uint index,
        uint queueCount,
        uint timestampValidBits,
        uint flags,
        bool supportsGraphics,
        bool supportsCompute,
        bool supportsTransfer,
        bool supportsSparseBinding,
        bool supportsPresentation)
    {
        Index = index;
        QueueCount = queueCount;
        TimestampValidBits = timestampValidBits;
        Flags = flags;
        SupportsGraphics = supportsGraphics;
        SupportsCompute = supportsCompute;
        SupportsTransfer = supportsTransfer;
        SupportsSparseBinding = supportsSparseBinding;
        SupportsPresentation = supportsPresentation;
    }

    public uint Index { get; }

    public uint QueueCount { get; }

    public uint TimestampValidBits { get; }

    public uint Flags { get; }

    public bool SupportsGraphics { get; }

    public bool SupportsCompute { get; }

    public bool SupportsTransfer { get; }

    public bool SupportsSparseBinding { get; }

    public bool SupportsPresentation { get; }
}
