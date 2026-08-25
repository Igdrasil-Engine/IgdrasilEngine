#include "ImageUsageConverter.h"

ImageUsageFlags vulkan::converters::ImageUsageConverter::Convert(const vk::ImageUsageFlagBits& from)
{
    switch (from)
    {
    case vk::ImageUsageFlagBits::eTransferSrc:
        return ImageUsageFlags::TransferSrc;
    case vk::ImageUsageFlagBits::eTransferDst:
        return ImageUsageFlags::TransferDst;
    case vk::ImageUsageFlagBits::eSampled:
        return ImageUsageFlags::Sampled;
    case vk::ImageUsageFlagBits::eStorage:
        return ImageUsageFlags::Storage;
    case vk::ImageUsageFlagBits::eColorAttachment:
        return ImageUsageFlags::ColorAttachment;
    case vk::ImageUsageFlagBits::eDepthStencilAttachment:
        return ImageUsageFlags::DepthStencilAttachment;
    case vk::ImageUsageFlagBits::eTransientAttachment:
        return ImageUsageFlags::TransientAttachment;
    case vk::ImageUsageFlagBits::eInputAttachment:
        return ImageUsageFlags::InputAttachment;
    case vk::ImageUsageFlagBits::eHostTransfer:
        return ImageUsageFlags::HostTransfer;
        // case vk::ImageUsageFlagBits::eHostTransferEXT:
        //      return ImageUsageFlags::HostTransferEXT;
    case vk::ImageUsageFlagBits::eVideoDecodeDstKHR:
        return ImageUsageFlags::VideoDecodeDstKHR;
    case vk::ImageUsageFlagBits::eVideoDecodeSrcKHR:
        return ImageUsageFlags::VideoDecodeSrcKHR;
    case vk::ImageUsageFlagBits::eVideoDecodeDpbKHR:
        return ImageUsageFlags::VideoDecodeDpbKHR;
    case vk::ImageUsageFlagBits::eFragmentDensityMapEXT:
        return ImageUsageFlags::FragmentDensityMapEXT;
    case vk::ImageUsageFlagBits::eFragmentShadingRateAttachmentKHR:
        return ImageUsageFlags::FragmentShadingRateAttachmentKHR;
        // case vk::ImageUsageFlagBits::eShadingRateImageNV:
        //      return ImageUsageFlags::ShadingRateImageNV;
    case vk::ImageUsageFlagBits::eVideoEncodeDstKHR:
        return ImageUsageFlags::VideoEncodeDstKHR;
    case vk::ImageUsageFlagBits::eVideoEncodeSrcKHR:
        return ImageUsageFlags::VideoEncodeSrcKHR;
    case vk::ImageUsageFlagBits::eVideoEncodeDpbKHR:
        return ImageUsageFlags::VideoEncodeDpbKHR;
    case vk::ImageUsageFlagBits::eAttachmentFeedbackLoopEXT:
        return ImageUsageFlags::AttachmentFeedbackLoopEXT;
    case vk::ImageUsageFlagBits::eInvocationMaskHUAWEI:
        return ImageUsageFlags::InvocationMaskHUAWEI;
    case vk::ImageUsageFlagBits::eSampleWeightQCOM:
        return ImageUsageFlags::SampleWeightQCOM;
    case vk::ImageUsageFlagBits::eSampleBlockMatchQCOM:
        return ImageUsageFlags::SampleBlockMatchQCOM;
    case vk::ImageUsageFlagBits::eTensorAliasingARM:
        return ImageUsageFlags::TensorAliasingARM;
    case vk::ImageUsageFlagBits::eTileMemoryQCOM:
        return ImageUsageFlags::TileMemoryQCOM;
    case vk::ImageUsageFlagBits::eVideoEncodeQuantizationDeltaMapKHR:
        return ImageUsageFlags::VideoEncodeQuantizationDeltaMapKHR;
    case vk::ImageUsageFlagBits::eVideoEncodeEmphasisMapKHR:
        return ImageUsageFlags::VideoEncodeEmphasisMapKHR;
    }
    return ImageUsageFlags::ColorAttachment;
}

vk::ImageUsageFlagBits vulkan::converters::ImageUsageConverter::Convert(const ImageUsageFlags& to)
{
    switch (to)
    {
    case ImageUsageFlags::TransferSrc:
        return vk::ImageUsageFlagBits::eTransferSrc;
    case ImageUsageFlags::TransferDst:
        return vk::ImageUsageFlagBits::eTransferDst;
    case ImageUsageFlags::Sampled:
        return vk::ImageUsageFlagBits::eSampled;
    case ImageUsageFlags::Storage:
        return vk::ImageUsageFlagBits::eStorage;
    case ImageUsageFlags::ColorAttachment:
        return vk::ImageUsageFlagBits::eColorAttachment;
    case ImageUsageFlags::DepthStencilAttachment:
        return vk::ImageUsageFlagBits::eDepthStencilAttachment;
    case ImageUsageFlags::TransientAttachment:
        return vk::ImageUsageFlagBits::eTransientAttachment;
    case ImageUsageFlags::InputAttachment:
        return vk::ImageUsageFlagBits::eInputAttachment;
    case ImageUsageFlags::HostTransfer:
        return vk::ImageUsageFlagBits::eHostTransfer;
        // case ImageUsageFlags::HostTransferEXT:
        //      return vk::ImageUsageFlagBits::eHostTransferEXT;
    case ImageUsageFlags::VideoDecodeDstKHR:
        return vk::ImageUsageFlagBits::eVideoDecodeDstKHR;
    case ImageUsageFlags::VideoDecodeSrcKHR:
        return vk::ImageUsageFlagBits::eVideoDecodeSrcKHR;
    case ImageUsageFlags::VideoDecodeDpbKHR:
        return vk::ImageUsageFlagBits::eVideoDecodeDpbKHR;
    case ImageUsageFlags::FragmentDensityMapEXT:
        return vk::ImageUsageFlagBits::eFragmentDensityMapEXT;
    case ImageUsageFlags::FragmentShadingRateAttachmentKHR:
        return vk::ImageUsageFlagBits::eFragmentShadingRateAttachmentKHR;
        // case ImageUsageFlags::ShadingRateImageNV:
        //      return vk::ImageUsageFlagBits::eShadingRateImageNV;
    case ImageUsageFlags::VideoEncodeDstKHR:
        return vk::ImageUsageFlagBits::eVideoEncodeDstKHR;
    case ImageUsageFlags::VideoEncodeSrcKHR:
        return vk::ImageUsageFlagBits::eVideoEncodeSrcKHR;
    case ImageUsageFlags::VideoEncodeDpbKHR:
        return vk::ImageUsageFlagBits::eVideoEncodeDpbKHR;
    case ImageUsageFlags::AttachmentFeedbackLoopEXT:
        return vk::ImageUsageFlagBits::eAttachmentFeedbackLoopEXT;
    case ImageUsageFlags::InvocationMaskHUAWEI:
        return vk::ImageUsageFlagBits::eInvocationMaskHUAWEI;
    case ImageUsageFlags::SampleWeightQCOM:
        return vk::ImageUsageFlagBits::eSampleWeightQCOM;
    case ImageUsageFlags::SampleBlockMatchQCOM:
        return vk::ImageUsageFlagBits::eSampleBlockMatchQCOM;
    case ImageUsageFlags::TensorAliasingARM:
        return vk::ImageUsageFlagBits::eTensorAliasingARM;
    case ImageUsageFlags::TileMemoryQCOM:
        return vk::ImageUsageFlagBits::eTileMemoryQCOM;
    case ImageUsageFlags::VideoEncodeQuantizationDeltaMapKHR:
        return vk::ImageUsageFlagBits::eVideoEncodeQuantizationDeltaMapKHR;
    case ImageUsageFlags::VideoEncodeEmphasisMapKHR:
        return vk::ImageUsageFlagBits::eVideoEncodeEmphasisMapKHR;
    }
    return vk::ImageUsageFlagBits::eColorAttachment;
}

ImageUsageFlags vulkan::converters::ImageUsageConverter::ConvertMultiple(const vk::Flags<vk::ImageUsageFlagBits>& supportedUsageFlags)
{
    auto imageUsageFlags = static_cast<ImageUsageFlags>(0);
    if ((supportedUsageFlags & vk::ImageUsageFlagBits::eTransferSrc) == vk::ImageUsageFlagBits::eTransferSrc)
        imageUsageFlags |= ImageUsageFlags::TransferSrc;
    if ((supportedUsageFlags & vk::ImageUsageFlagBits::eTransferDst) == vk::ImageUsageFlagBits::eTransferDst)
        imageUsageFlags |= ImageUsageFlags::TransferDst;
    if ((supportedUsageFlags & vk::ImageUsageFlagBits::eSampled) == vk::ImageUsageFlagBits::eSampled)
        imageUsageFlags |= ImageUsageFlags::Sampled;
    if ((supportedUsageFlags & vk::ImageUsageFlagBits::eStorage) == vk::ImageUsageFlagBits::eStorage)
        imageUsageFlags |= ImageUsageFlags::Storage;
    if ((supportedUsageFlags & vk::ImageUsageFlagBits::eColorAttachment) == vk::ImageUsageFlagBits::eColorAttachment)
        imageUsageFlags |= ImageUsageFlags::ColorAttachment;
    if ((supportedUsageFlags & vk::ImageUsageFlagBits::eDepthStencilAttachment) == vk::ImageUsageFlagBits::eDepthStencilAttachment)
        imageUsageFlags |= ImageUsageFlags::DepthStencilAttachment;
    if ((supportedUsageFlags & vk::ImageUsageFlagBits::eTransientAttachment) == vk::ImageUsageFlagBits::eTransientAttachment)
        imageUsageFlags |= ImageUsageFlags::TransientAttachment;
    if ((supportedUsageFlags & vk::ImageUsageFlagBits::eInputAttachment) == vk::ImageUsageFlagBits::eInputAttachment)
        imageUsageFlags |= ImageUsageFlags::InputAttachment;
    if ((supportedUsageFlags & vk::ImageUsageFlagBits::eHostTransfer) == vk::ImageUsageFlagBits::eHostTransfer)
        imageUsageFlags |= ImageUsageFlags::HostTransfer;
    // if ((supportedUsageFlags & vk::ImageUsageFlagBits::eHostTransferEXT) == vk::ImageUsageFlagBits::eHostTransferEXT)
    //     imageUsageFlags |= ImageUsageFlags::HostTransferEXT;
    if ((supportedUsageFlags & vk::ImageUsageFlagBits::eVideoDecodeDstKHR) == vk::ImageUsageFlagBits::eVideoDecodeDstKHR)
        imageUsageFlags |= ImageUsageFlags::VideoDecodeDstKHR;
    if ((supportedUsageFlags & vk::ImageUsageFlagBits::eVideoDecodeSrcKHR) == vk::ImageUsageFlagBits::eVideoDecodeSrcKHR)
        imageUsageFlags |= ImageUsageFlags::VideoDecodeSrcKHR;
    if ((supportedUsageFlags & vk::ImageUsageFlagBits::eVideoDecodeDpbKHR) == vk::ImageUsageFlagBits::eVideoDecodeDpbKHR)
        imageUsageFlags |= ImageUsageFlags::VideoDecodeDpbKHR;
    if ((supportedUsageFlags & vk::ImageUsageFlagBits::eFragmentDensityMapEXT) == vk::ImageUsageFlagBits::eFragmentDensityMapEXT)
        imageUsageFlags |= ImageUsageFlags::FragmentDensityMapEXT;
    if ((supportedUsageFlags & vk::ImageUsageFlagBits::eFragmentShadingRateAttachmentKHR) == vk::ImageUsageFlagBits::eFragmentShadingRateAttachmentKHR)
        imageUsageFlags |= ImageUsageFlags::FragmentShadingRateAttachmentKHR;
    // if ((supportedUsageFlags & vk::ImageUsageFlagBits::eShadingRateImageNV) == vk::ImageUsageFlagBits::eShadingRateImageNV)
    //     imageUsageFlags |= ImageUsageFlags::ShadingRateImageNV;
    if ((supportedUsageFlags & vk::ImageUsageFlagBits::eVideoEncodeDstKHR) == vk::ImageUsageFlagBits::eVideoEncodeDstKHR)
        imageUsageFlags |= ImageUsageFlags::VideoEncodeDstKHR;
    if ((supportedUsageFlags & vk::ImageUsageFlagBits::eVideoEncodeSrcKHR) == vk::ImageUsageFlagBits::eVideoEncodeSrcKHR)
        imageUsageFlags |= ImageUsageFlags::VideoEncodeSrcKHR;
    if ((supportedUsageFlags & vk::ImageUsageFlagBits::eVideoEncodeDpbKHR) == vk::ImageUsageFlagBits::eVideoEncodeDpbKHR)
        imageUsageFlags |= ImageUsageFlags::VideoEncodeDpbKHR;
    if ((supportedUsageFlags & vk::ImageUsageFlagBits::eAttachmentFeedbackLoopEXT) == vk::ImageUsageFlagBits::eAttachmentFeedbackLoopEXT)
        imageUsageFlags |= ImageUsageFlags::AttachmentFeedbackLoopEXT;
    if ((supportedUsageFlags & vk::ImageUsageFlagBits::eInvocationMaskHUAWEI) == vk::ImageUsageFlagBits::eInvocationMaskHUAWEI)
        imageUsageFlags |= ImageUsageFlags::InvocationMaskHUAWEI;
    if ((supportedUsageFlags & vk::ImageUsageFlagBits::eSampleWeightQCOM) == vk::ImageUsageFlagBits::eSampleWeightQCOM)
        imageUsageFlags |= ImageUsageFlags::SampleWeightQCOM;
    if ((supportedUsageFlags & vk::ImageUsageFlagBits::eSampleBlockMatchQCOM) == vk::ImageUsageFlagBits::eSampleBlockMatchQCOM)
        imageUsageFlags |= ImageUsageFlags::SampleBlockMatchQCOM;
    if ((supportedUsageFlags & vk::ImageUsageFlagBits::eTensorAliasingARM) == vk::ImageUsageFlagBits::eTensorAliasingARM)
        imageUsageFlags |= ImageUsageFlags::TensorAliasingARM;
    if ((supportedUsageFlags & vk::ImageUsageFlagBits::eTileMemoryQCOM) == vk::ImageUsageFlagBits::eTileMemoryQCOM)
        imageUsageFlags |= ImageUsageFlags::TileMemoryQCOM;
    if ((supportedUsageFlags & vk::ImageUsageFlagBits::eVideoEncodeQuantizationDeltaMapKHR) == vk::ImageUsageFlagBits::eVideoEncodeQuantizationDeltaMapKHR)
        imageUsageFlags |= ImageUsageFlags::VideoEncodeQuantizationDeltaMapKHR;
    if ((supportedUsageFlags & vk::ImageUsageFlagBits::eVideoEncodeEmphasisMapKHR) == vk::ImageUsageFlagBits::eVideoEncodeEmphasisMapKHR)
        imageUsageFlags |= ImageUsageFlags::VideoEncodeEmphasisMapKHR;
    return imageUsageFlags;
}

vk::Flags<vk::ImageUsageFlagBits> vulkan::converters::ImageUsageConverter::ConvertMultiple(const ImageUsageFlags& imageUsageFlags)
{
    auto supportedUsageFlags = vk::Flags<vk::ImageUsageFlagBits>(0);
    if ((imageUsageFlags & ImageUsageFlags::TransferSrc) == ImageUsageFlags::TransferSrc)
        supportedUsageFlags |= vk::ImageUsageFlagBits::eTransferSrc;
    if ((imageUsageFlags & ImageUsageFlags::TransferDst) == ImageUsageFlags::TransferDst)
        supportedUsageFlags |= vk::ImageUsageFlagBits::eTransferDst;
    if ((imageUsageFlags & ImageUsageFlags::Sampled) == ImageUsageFlags::Sampled)
        supportedUsageFlags |= vk::ImageUsageFlagBits::eSampled;
    if ((imageUsageFlags & ImageUsageFlags::Storage) == ImageUsageFlags::Storage)
        supportedUsageFlags |= vk::ImageUsageFlagBits::eStorage;
    if ((imageUsageFlags & ImageUsageFlags::ColorAttachment) == ImageUsageFlags::ColorAttachment)
        supportedUsageFlags |= vk::ImageUsageFlagBits::eColorAttachment;
    if ((imageUsageFlags & ImageUsageFlags::DepthStencilAttachment) == ImageUsageFlags::DepthStencilAttachment)
        supportedUsageFlags |= vk::ImageUsageFlagBits::eDepthStencilAttachment;
    if ((imageUsageFlags & ImageUsageFlags::TransientAttachment) == ImageUsageFlags::TransientAttachment)
        supportedUsageFlags |= vk::ImageUsageFlagBits::eTransientAttachment;
    if ((imageUsageFlags & ImageUsageFlags::InputAttachment) == ImageUsageFlags::InputAttachment)
        supportedUsageFlags |= vk::ImageUsageFlagBits::eInputAttachment;
    if ((imageUsageFlags & ImageUsageFlags::HostTransfer) == ImageUsageFlags::HostTransfer)
        supportedUsageFlags |= vk::ImageUsageFlagBits::eHostTransfer;
    // if ((imageUsageFlags & ImageUsageFlags::HostTransferEXT) == ImageUsageFlags::HostTransferEXT)
    //     supportedUsageFlags |= vk::ImageUsageFlagBits::eHostTransferEXT;
    if ((imageUsageFlags & ImageUsageFlags::VideoDecodeDstKHR) == ImageUsageFlags::VideoDecodeDstKHR)
        supportedUsageFlags |= vk::ImageUsageFlagBits::eVideoDecodeDstKHR;
    if ((imageUsageFlags & ImageUsageFlags::VideoDecodeSrcKHR) == ImageUsageFlags::VideoDecodeSrcKHR)
        supportedUsageFlags |= vk::ImageUsageFlagBits::eVideoDecodeSrcKHR;
    if ((imageUsageFlags & ImageUsageFlags::VideoDecodeDpbKHR) == ImageUsageFlags::VideoDecodeDpbKHR)
        supportedUsageFlags |= vk::ImageUsageFlagBits::eVideoDecodeDpbKHR;
    if ((imageUsageFlags & ImageUsageFlags::FragmentDensityMapEXT) == ImageUsageFlags::FragmentDensityMapEXT)
        supportedUsageFlags |= vk::ImageUsageFlagBits::eFragmentDensityMapEXT;
    if ((imageUsageFlags & ImageUsageFlags::FragmentShadingRateAttachmentKHR) == ImageUsageFlags::FragmentShadingRateAttachmentKHR)
        supportedUsageFlags |= vk::ImageUsageFlagBits::eFragmentShadingRateAttachmentKHR;
    // if ((imageUsageFlags & ImageUsageFlags::ShadingRateImageNV) == ImageUsageFlags::ShadingRateImageNV)
    //     supportedUsageFlags |= vk::ImageUsageFlagBits::eShadingRateImageNV;
    if ((imageUsageFlags & ImageUsageFlags::VideoEncodeDstKHR) == ImageUsageFlags::VideoEncodeDstKHR)
        supportedUsageFlags |= vk::ImageUsageFlagBits::eVideoEncodeDstKHR;
    if ((imageUsageFlags & ImageUsageFlags::VideoEncodeSrcKHR) == ImageUsageFlags::VideoEncodeSrcKHR)
        supportedUsageFlags |= vk::ImageUsageFlagBits::eVideoEncodeSrcKHR;
    if ((imageUsageFlags & ImageUsageFlags::VideoEncodeDpbKHR) == ImageUsageFlags::VideoEncodeDpbKHR)
        supportedUsageFlags |= vk::ImageUsageFlagBits::eVideoEncodeDpbKHR;
    if ((imageUsageFlags & ImageUsageFlags::AttachmentFeedbackLoopEXT) == ImageUsageFlags::AttachmentFeedbackLoopEXT)
        supportedUsageFlags |= vk::ImageUsageFlagBits::eAttachmentFeedbackLoopEXT;
    if ((imageUsageFlags & ImageUsageFlags::InvocationMaskHUAWEI) == ImageUsageFlags::InvocationMaskHUAWEI)
        supportedUsageFlags |= vk::ImageUsageFlagBits::eInvocationMaskHUAWEI;
    if ((imageUsageFlags & ImageUsageFlags::SampleWeightQCOM) == ImageUsageFlags::SampleWeightQCOM)
        supportedUsageFlags |= vk::ImageUsageFlagBits::eSampleWeightQCOM;
    if ((imageUsageFlags & ImageUsageFlags::SampleBlockMatchQCOM) == ImageUsageFlags::SampleBlockMatchQCOM)
        supportedUsageFlags |= vk::ImageUsageFlagBits::eSampleBlockMatchQCOM;
    if ((imageUsageFlags & ImageUsageFlags::TensorAliasingARM) == ImageUsageFlags::TensorAliasingARM)
        supportedUsageFlags |= vk::ImageUsageFlagBits::eTensorAliasingARM;
    if ((imageUsageFlags & ImageUsageFlags::TileMemoryQCOM) == ImageUsageFlags::TileMemoryQCOM)
        supportedUsageFlags |= vk::ImageUsageFlagBits::eTileMemoryQCOM;
    if ((imageUsageFlags & ImageUsageFlags::VideoEncodeQuantizationDeltaMapKHR) == ImageUsageFlags::VideoEncodeQuantizationDeltaMapKHR)
        supportedUsageFlags |= vk::ImageUsageFlagBits::eVideoEncodeQuantizationDeltaMapKHR;
    if ((imageUsageFlags & ImageUsageFlags::VideoEncodeEmphasisMapKHR) == ImageUsageFlags::VideoEncodeEmphasisMapKHR)
        supportedUsageFlags |= vk::ImageUsageFlagBits::eVideoEncodeEmphasisMapKHR;
    return supportedUsageFlags;
}
