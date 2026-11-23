#pragma once
#include <cstdint>
namespace bifrost
{
    enum class ImageUsageFlags : uint32_t
    {
        None = 0,
        TransferSrc = 1u << 0,
        TransferDst = 1u << 1,
        Sampled = 1u << 2,
        Storage = 1u << 3,
        ColorAttachment = 1u << 4,
        DepthStencilAttachment = 1u << 5,
        TransientAttachment = 1u << 6,
        InputAttachment = 1u << 7,
        HostTransfer = 1u << 8,
        VideoDecodeDstKHR = 1u << 9,
        VideoDecodeSrcKHR = 1u << 10,
        VideoDecodeDpbKHR = 1u << 11,
        FragmentDensityMapEXT = 1u << 12,
        FragmentShadingRateAttachmentKHR = 1u << 13,
        VideoEncodeDstKHR = 1u << 14,
        VideoEncodeSrcKHR = 1u << 15,
        VideoEncodeDpbKHR = 1u << 16,
        AttachmentFeedbackLoopEXT = 1u << 17,
        InvocationMaskHUAWEI = 1u << 18,
        SampleWeightQCOM = 1u << 19,
        SampleBlockMatchQCOM = 1u << 20,
        TensorAliasingARM = 1u << 21,
        TileMemoryQCOM = 1u << 22,
        VideoEncodeQuantizationDeltaMapKHR = 1u << 23,
        VideoEncodeEmphasisMapKHR = 1u << 24,
    };
    constexpr ImageUsageFlags operator|(ImageUsageFlags a, ImageUsageFlags b)
    { return static_cast<ImageUsageFlags>(static_cast<uint32_t>(a) | static_cast<uint32_t>(b)); }
    constexpr ImageUsageFlags operator&(ImageUsageFlags a, ImageUsageFlags b)
    { return static_cast<ImageUsageFlags>(static_cast<uint32_t>(a) & static_cast<uint32_t>(b)); }
    inline ImageUsageFlags& operator|=(ImageUsageFlags& a, ImageUsageFlags b) { return a = a | b; }
    constexpr ImageUsageFlags operator^(ImageUsageFlags a, ImageUsageFlags b)
    { return static_cast<ImageUsageFlags>(static_cast<uint32_t>(a) ^ static_cast<uint32_t>(b)); }
    constexpr ImageUsageFlags operator~(ImageUsageFlags a)
    { return static_cast<ImageUsageFlags>(~static_cast<uint32_t>(a)); }
    inline ImageUsageFlags& operator&=(ImageUsageFlags& a, ImageUsageFlags b) { return a = a & b; }
    inline ImageUsageFlags& operator^=(ImageUsageFlags& a, ImageUsageFlags b) { return a = a ^ b; }
}
