#include "VulkanPhysicalDevice.h"

#include <algorithm>
#include <cstring>

#include "../LogicalDevices/VulkanLogicalDevice.h"
#include "../Window/VulkanWindowData.h"


namespace bifrost::vulkan
{
    namespace
    {
        bool HasFeatureSet(const std::set<const char*>& featureSets, const char* featureSetName)
        {
            for (const auto* currentFeatureSetName : featureSets)
            {
                if (strcmp(currentFeatureSetName, featureSetName) == 0)
                    return true;
            }

            return false;
        }

        bool MatchesRequestedFeatureName(const std::set<const char*>& requestedFeatureNames, const char* featureName)
        {
            if (requestedFeatureNames.empty())
                return true;

            for (const auto* requestedFeatureName : requestedFeatureNames)
            {
                if (strcmp(requestedFeatureName, featureName) == 0)
                    return true;
            }

            return false;
        }

        void TryAddFeature(
            std::set<const char*>& features,
            const PhysicalDeviceFeatureQuery& query,
            const bool isSupported,
            const char* featureName)
        {
            if (isSupported && MatchesRequestedFeatureName(query.requestedFeatureNames, featureName))
                features.insert(featureName);
        }
        
        ImageUsageFlags ExtractSupportedUsageFlags(const vk::ImageUsageFlags& supportedUsageFlags)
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
            if ((supportedUsageFlags & vk::ImageUsageFlagBits::eHostTransferEXT) == vk::ImageUsageFlagBits::eHostTransferEXT)
                imageUsageFlags |= ImageUsageFlags::HostTransferEXT;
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
            if ((supportedUsageFlags & vk::ImageUsageFlagBits::eShadingRateImageNV) == vk::ImageUsageFlagBits::eShadingRateImageNV)
                imageUsageFlags |= ImageUsageFlags::ShadingRateImageNV;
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

        SurfaceTransformFlag ExtractSurfaceTransforms(const vk::SurfaceTransformFlagsKHR& supportedTransforms)
        {
            auto surfaceTransformFlag = static_cast<SurfaceTransformFlag>(0);
            if ((supportedTransforms & vk::SurfaceTransformFlagBitsKHR::eIdentity) == vk::SurfaceTransformFlagBitsKHR::eIdentity)
                surfaceTransformFlag |= SurfaceTransformFlag::Identity;
            if ((supportedTransforms & vk::SurfaceTransformFlagBitsKHR::eRotate90) == vk::SurfaceTransformFlagBitsKHR::eRotate90)
                surfaceTransformFlag |= SurfaceTransformFlag::Rotate90;
            if ((supportedTransforms & vk::SurfaceTransformFlagBitsKHR::eRotate180) == vk::SurfaceTransformFlagBitsKHR::eRotate180)
                surfaceTransformFlag |= SurfaceTransformFlag::Rotate180;
            if ((supportedTransforms & vk::SurfaceTransformFlagBitsKHR::eRotate270) == vk::SurfaceTransformFlagBitsKHR::eRotate270)
                surfaceTransformFlag |= SurfaceTransformFlag::Rotate270;
            if ((supportedTransforms & vk::SurfaceTransformFlagBitsKHR::eHorizontalMirror) == vk::SurfaceTransformFlagBitsKHR::eHorizontalMirror)
                surfaceTransformFlag |= SurfaceTransformFlag::HorizontalMirror;
            if ((supportedTransforms & vk::SurfaceTransformFlagBitsKHR::eHorizontalMirrorRotate90) == vk::SurfaceTransformFlagBitsKHR::eHorizontalMirrorRotate90)
                surfaceTransformFlag |= SurfaceTransformFlag::HorizontalMirrorRotate90;
            if ((supportedTransforms & vk::SurfaceTransformFlagBitsKHR::eHorizontalMirrorRotate180) == vk::SurfaceTransformFlagBitsKHR::eHorizontalMirrorRotate180)
                surfaceTransformFlag |= SurfaceTransformFlag::HorizontalMirrorRotate180;
            if ((supportedTransforms & vk::SurfaceTransformFlagBitsKHR::eHorizontalMirrorRotate270) == vk::SurfaceTransformFlagBitsKHR::eHorizontalMirrorRotate270)
                surfaceTransformFlag |= SurfaceTransformFlag::HorizontalMirrorRotate270;
            if ((supportedTransforms & vk::SurfaceTransformFlagBitsKHR::eInherit) == vk::SurfaceTransformFlagBitsKHR::eInherit)
                surfaceTransformFlag |= SurfaceTransformFlag::Inherit;
            return surfaceTransformFlag;
        }

        CompositeAlphaFlag ExtractCompositeAlpha(const vk::CompositeAlphaFlagsKHR& supportedCompositeAlpha)
        {
            auto compositeAlphaFlags = static_cast<CompositeAlphaFlag>(0);
            if ((supportedCompositeAlpha & vk::CompositeAlphaFlagBitsKHR::eOpaque) == vk::CompositeAlphaFlagBitsKHR::eOpaque)
                compositeAlphaFlags |= CompositeAlphaFlag::Opaque;
            if ((supportedCompositeAlpha & vk::CompositeAlphaFlagBitsKHR::eInherit) == vk::CompositeAlphaFlagBitsKHR::eInherit)
                compositeAlphaFlags |= CompositeAlphaFlag::Inherit;
            if ((supportedCompositeAlpha & vk::CompositeAlphaFlagBitsKHR::ePostMultiplied) == vk::CompositeAlphaFlagBitsKHR::ePostMultiplied)
                compositeAlphaFlags |= CompositeAlphaFlag::PostMultiplied;
            if ((supportedCompositeAlpha & vk::CompositeAlphaFlagBitsKHR::ePreMultiplied) == vk::CompositeAlphaFlagBitsKHR::ePreMultiplied)
                compositeAlphaFlags |= CompositeAlphaFlag::PreMultiplied;
            return compositeAlphaFlags;
        }

        SurfaceTransformFlag ConvertCurrentTransform(const vk::SurfaceTransformFlagBitsKHR& currentTransform)
        {
            switch (currentTransform)
            {
            case vk::SurfaceTransformFlagBitsKHR::eIdentity:
                return SurfaceTransformFlag::Identity;
            case vk::SurfaceTransformFlagBitsKHR::eRotate90:
                return SurfaceTransformFlag::Rotate90;
            case vk::SurfaceTransformFlagBitsKHR::eRotate180:
                return SurfaceTransformFlag::Rotate180;
            case vk::SurfaceTransformFlagBitsKHR::eRotate270:
                return SurfaceTransformFlag::Rotate270;
            case vk::SurfaceTransformFlagBitsKHR::eHorizontalMirror:
                return SurfaceTransformFlag::HorizontalMirror;
            case vk::SurfaceTransformFlagBitsKHR::eHorizontalMirrorRotate90:
                return SurfaceTransformFlag::HorizontalMirrorRotate90;
            case vk::SurfaceTransformFlagBitsKHR::eHorizontalMirrorRotate180:
                return SurfaceTransformFlag::HorizontalMirrorRotate180;
            case vk::SurfaceTransformFlagBitsKHR::eHorizontalMirrorRotate270:
                return SurfaceTransformFlag::HorizontalMirrorRotate270;
            case vk::SurfaceTransformFlagBitsKHR::eInherit:
                return SurfaceTransformFlag::Inherit;
            }
            return static_cast<SurfaceTransformFlag>(0);
        }

        ColorSpace ExtractColorSpace(vk::ColorSpaceKHR colorSpace)
        {
            switch (colorSpace)
            {
            case vk::ColorSpaceKHR::eSrgbNonlinear:
                return ColorSpace::SrgbNonlinear;
            case vk::ColorSpaceKHR::eDisplayP3NonlinearEXT:
                return ColorSpace::DisplayP3NonlinearEXT;
            case vk::ColorSpaceKHR::eExtendedSrgbLinearEXT:
                return ColorSpace::ExtendedSrgbLinearEXT;
            // case vk::ColorSpaceKHR::eDisplayP3LinearEXT:
            //     return ColorSpace::DisplayP3LinearEXT;
            case vk::ColorSpaceKHR::eDciP3LinearEXT:
                return ColorSpace::DciP3LinearEXT;
            case vk::ColorSpaceKHR::eDciP3NonlinearEXT:
                return ColorSpace::DciP3NonlinearEXT;
            case vk::ColorSpaceKHR::eBt709LinearEXT:
                return ColorSpace::Bt709LinearEXT;
            case vk::ColorSpaceKHR::eBt709NonlinearEXT:
                return ColorSpace::Bt709NonlinearEXT;
            case vk::ColorSpaceKHR::eBt2020LinearEXT:
                return ColorSpace::Bt2020LinearEXT;
            case vk::ColorSpaceKHR::eHdr10St2084EXT:
                return ColorSpace::Hdr10St2084EXT;
            case vk::ColorSpaceKHR::eHdr10HlgEXT:
                return ColorSpace::Hdr10HlgEXT;
            case vk::ColorSpaceKHR::eAdobergbLinearEXT:
                return ColorSpace::AdobergbLinearEXT;
            case vk::ColorSpaceKHR::eAdobergbNonlinearEXT:
                return ColorSpace::AdobergbNonlinearEXT;
            case vk::ColorSpaceKHR::ePassThroughEXT:
                return ColorSpace::PassThroughEXT;
            case vk::ColorSpaceKHR::eExtendedSrgbNonlinearEXT:
                return ColorSpace::ExtendedSrgbNonlinearEXT;
            case vk::ColorSpaceKHR::eDisplayNativeAMD:
                return ColorSpace::DisplayNativeAMD;
            // case vk::ColorSpaceKHR::eDolbyvisionEXT:
            //     return ColorSpace::DolbyvisionEXT;
            }
            return ColorSpace::Unknown;
        }

        Format ExtractFormat(vk::Format format)
        {
            switch (format)
            {
            case vk::Format::eUndefined:
                return Format::Undefined;
            case vk::Format::eR4G4UnormPack8:
                return Format::R4G4UnormPack8;
            case vk::Format::eR4G4B4A4UnormPack16:
                return Format::R4G4B4A4UnormPack16;
            case vk::Format::eB4G4R4A4UnormPack16:
                return Format::B4G4R4A4UnormPack16;
            case vk::Format::eR5G6B5UnormPack16:
                return Format::R5G6B5UnormPack16;
            case vk::Format::eB5G6R5UnormPack16:
                return Format::B5G6R5UnormPack16;
            case vk::Format::eR5G5B5A1UnormPack16:
                return Format::R5G5B5A1UnormPack16;
            case vk::Format::eB5G5R5A1UnormPack16:
                return Format::B5G5R5A1UnormPack16;
            case vk::Format::eA1R5G5B5UnormPack16:
                return Format::A1R5G5B5UnormPack16;
            case vk::Format::eR8Unorm:
                return Format::R8Unorm;
            case vk::Format::eR8Snorm:
                return Format::R8Snorm;
            case vk::Format::eR8Uscaled:
                return Format::R8Uscaled;
            case vk::Format::eR8Sscaled:
                return Format::R8Sscaled;
            case vk::Format::eR8Uint:
                return Format::R8Uint;
            case vk::Format::eR8Sint:
                return Format::R8Sint;
            case vk::Format::eR8Srgb:
                return Format::R8Srgb;
            case vk::Format::eR8G8Unorm:
                return Format::R8G8Unorm;
            case vk::Format::eR8G8Snorm:
                return Format::R8G8Snorm;
            case vk::Format::eR8G8Uscaled:
                return Format::R8G8Uscaled;
            case vk::Format::eR8G8Sscaled:
                return Format::R8G8Sscaled;
            case vk::Format::eR8G8Uint:
                return Format::R8G8Uint;
            case vk::Format::eR8G8Sint:
                return Format::R8G8Sint;
            case vk::Format::eR8G8Srgb:
                return Format::R8G8Srgb;
            case vk::Format::eR8G8B8Unorm:
                return Format::R8G8B8Unorm;
            case vk::Format::eR8G8B8Snorm:
                return Format::R8G8B8Snorm;
            case vk::Format::eR8G8B8Uscaled:
                return Format::R8G8B8Uscaled;
            case vk::Format::eR8G8B8Sscaled:
                return Format::R8G8B8Sscaled;
            case vk::Format::eR8G8B8Uint:
                return Format::R8G8B8Uint;
            case vk::Format::eR8G8B8Sint:
                return Format::R8G8B8Sint;
            case vk::Format::eR8G8B8Srgb:
                return Format::R8G8B8Srgb;
            case vk::Format::eB8G8R8Unorm:
                return Format::B8G8R8Unorm;
            case vk::Format::eB8G8R8Snorm:
                return Format::B8G8R8Snorm;
            case vk::Format::eB8G8R8Uscaled:
                return Format::B8G8R8Uscaled;
            case vk::Format::eB8G8R8Sscaled:
                return Format::B8G8R8Sscaled;
            case vk::Format::eB8G8R8Uint:
                return Format::B8G8R8Uint;
            case vk::Format::eB8G8R8Sint:
                return Format::B8G8R8Sint;
            case vk::Format::eB8G8R8Srgb:
                return Format::B8G8R8Srgb;
            case vk::Format::eR8G8B8A8Unorm:
                return Format::R8G8B8A8Unorm;
            case vk::Format::eR8G8B8A8Snorm:
                return Format::R8G8B8A8Snorm;
            case vk::Format::eR8G8B8A8Uscaled:
                return Format::R8G8B8A8Uscaled;
            case vk::Format::eR8G8B8A8Sscaled:
                return Format::R8G8B8A8Sscaled;
            case vk::Format::eR8G8B8A8Uint:
                return Format::R8G8B8A8Uint;
            case vk::Format::eR8G8B8A8Sint:
                return Format::R8G8B8A8Sint;
            case vk::Format::eR8G8B8A8Srgb:
                return Format::R8G8B8A8Srgb;
            case vk::Format::eB8G8R8A8Unorm:
                return Format::B8G8R8A8Unorm;
            case vk::Format::eB8G8R8A8Snorm:
                return Format::B8G8R8A8Snorm;
            case vk::Format::eB8G8R8A8Uscaled:
                return Format::B8G8R8A8Uscaled;
            case vk::Format::eB8G8R8A8Sscaled:
                return Format::B8G8R8A8Sscaled;
            case vk::Format::eB8G8R8A8Uint:
                return Format::B8G8R8A8Uint;
            case vk::Format::eB8G8R8A8Sint:
                return Format::B8G8R8A8Sint;
            case vk::Format::eB8G8R8A8Srgb:
                return Format::B8G8R8A8Srgb;
            case vk::Format::eA8B8G8R8UnormPack32:
                return Format::A8B8G8R8UnormPack32;
            case vk::Format::eA8B8G8R8SnormPack32:
                return Format::A8B8G8R8SnormPack32;
            case vk::Format::eA8B8G8R8UscaledPack32:
                return Format::A8B8G8R8UscaledPack32;
            case vk::Format::eA8B8G8R8SscaledPack32:
                return Format::A8B8G8R8SscaledPack32;
            case vk::Format::eA8B8G8R8UintPack32:
                return Format::A8B8G8R8UintPack32;
            case vk::Format::eA8B8G8R8SintPack32:
                return Format::A8B8G8R8SintPack32;
            case vk::Format::eA8B8G8R8SrgbPack32:
                return Format::A8B8G8R8SrgbPack32;
            case vk::Format::eA2R10G10B10UnormPack32:
                return Format::A2R10G10B10UnormPack32;
            case vk::Format::eA2R10G10B10SnormPack32:
                return Format::A2R10G10B10SnormPack32;
            case vk::Format::eA2R10G10B10UscaledPack32:
                return Format::A2R10G10B10UscaledPack32;
            case vk::Format::eA2R10G10B10SscaledPack32:
                return Format::A2R10G10B10SscaledPack32;
            case vk::Format::eA2R10G10B10UintPack32:
                return Format::A2R10G10B10UintPack32;
            case vk::Format::eA2R10G10B10SintPack32:
                return Format::A2R10G10B10SintPack32;
            case vk::Format::eA2B10G10R10UnormPack32:
                return Format::A2B10G10R10UnormPack32;
            case vk::Format::eA2B10G10R10SnormPack32:
                return Format::A2B10G10R10SnormPack32;
            case vk::Format::eA2B10G10R10UscaledPack32:
                return Format::A2B10G10R10UscaledPack32;
            case vk::Format::eA2B10G10R10SscaledPack32:
                return Format::A2B10G10R10SscaledPack32;
            case vk::Format::eA2B10G10R10UintPack32:
                return Format::A2B10G10R10UintPack32;
            case vk::Format::eA2B10G10R10SintPack32:
                return Format::A2B10G10R10SintPack32;
            case vk::Format::eR16Unorm:
                return Format::R16Unorm;
            case vk::Format::eR16Snorm:
                return Format::R16Snorm;
            case vk::Format::eR16Uscaled:
                return Format::R16Uscaled;
            case vk::Format::eR16Sscaled:
                return Format::R16Sscaled;
            case vk::Format::eR16Uint:
                return Format::R16Uint;
            case vk::Format::eR16Sint:
                return Format::R16Sint;
            case vk::Format::eR16Sfloat:
                return Format::R16Sfloat;
            case vk::Format::eR16G16Unorm:
                return Format::R16G16Unorm;
            case vk::Format::eR16G16Snorm:
                return Format::R16G16Snorm;
            case vk::Format::eR16G16Uscaled:
                return Format::R16G16Uscaled;
            case vk::Format::eR16G16Sscaled:
                return Format::R16G16Sscaled;
            case vk::Format::eR16G16Uint:
                return Format::R16G16Uint;
            case vk::Format::eR16G16Sint:
                return Format::R16G16Sint;
            case vk::Format::eR16G16Sfloat:
                return Format::R16G16Sfloat;
            case vk::Format::eR16G16B16Unorm:
                return Format::R16G16B16Unorm;
            case vk::Format::eR16G16B16Snorm:
                return Format::R16G16B16Snorm;
            case vk::Format::eR16G16B16Uscaled:
                return Format::R16G16B16Uscaled;
            case vk::Format::eR16G16B16Sscaled:
                return Format::R16G16B16Sscaled;
            case vk::Format::eR16G16B16Uint:
                return Format::R16G16B16Uint;
            case vk::Format::eR16G16B16Sint:
                return Format::R16G16B16Sint;
            case vk::Format::eR16G16B16Sfloat:
                return Format::R16G16B16Sfloat;
            case vk::Format::eR16G16B16A16Unorm:
                return Format::R16G16B16A16Unorm;
            case vk::Format::eR16G16B16A16Snorm:
                return Format::R16G16B16A16Snorm;
            case vk::Format::eR16G16B16A16Uscaled:
                return Format::R16G16B16A16Uscaled;
            case vk::Format::eR16G16B16A16Sscaled:
                return Format::R16G16B16A16Sscaled;
            case vk::Format::eR16G16B16A16Uint:
                return Format::R16G16B16A16Uint;
            case vk::Format::eR16G16B16A16Sint:
                return Format::R16G16B16A16Sint;
            case vk::Format::eR16G16B16A16Sfloat:
                return Format::R16G16B16A16Sfloat;
            case vk::Format::eR32Uint:
                return Format::R32Uint;
            case vk::Format::eR32Sint:
                return Format::R32Sint;
            case vk::Format::eR32Sfloat:
                return Format::R32Sfloat;
            case vk::Format::eR32G32Uint:
                return Format::R32G32Uint;
            case vk::Format::eR32G32Sint:
                return Format::R32G32Sint;
            case vk::Format::eR32G32Sfloat:
                return Format::R32G32Sfloat;
            case vk::Format::eR32G32B32Uint:
                return Format::R32G32B32Uint;
            case vk::Format::eR32G32B32Sint:
                return Format::R32G32B32Sint;
            case vk::Format::eR32G32B32Sfloat:
                return Format::R32G32B32Sfloat;
            case vk::Format::eR32G32B32A32Uint:
                return Format::R32G32B32A32Uint;
            case vk::Format::eR32G32B32A32Sint:
                return Format::R32G32B32A32Sint;
            case vk::Format::eR32G32B32A32Sfloat:
                return Format::R32G32B32A32Sfloat;
            case vk::Format::eR64Uint:
                return Format::R64Uint;
            case vk::Format::eR64Sint:
                return Format::R64Sint;
            case vk::Format::eR64Sfloat:
                return Format::R64Sfloat;
            case vk::Format::eR64G64Uint:
                return Format::R64G64Uint;
            case vk::Format::eR64G64Sint:
                return Format::R64G64Sint;
            case vk::Format::eR64G64Sfloat:
                return Format::R64G64Sfloat;
            case vk::Format::eR64G64B64Uint:
                return Format::R64G64B64Uint;
            case vk::Format::eR64G64B64Sint:
                return Format::R64G64B64Sint;
            case vk::Format::eR64G64B64Sfloat:
                return Format::R64G64B64Sfloat;
            case vk::Format::eR64G64B64A64Uint:
                return Format::R64G64B64A64Uint;
            case vk::Format::eR64G64B64A64Sint:
                return Format::R64G64B64A64Sint;
            case vk::Format::eR64G64B64A64Sfloat:
                return Format::R64G64B64A64Sfloat;
            case vk::Format::eB10G11R11UfloatPack32:
                return Format::B10G11R11UfloatPack32;
            case vk::Format::eE5B9G9R9UfloatPack32:
                return Format::E5B9G9R9UfloatPack32;
            case vk::Format::eD16Unorm:
                return Format::D16Unorm;
            case vk::Format::eX8D24UnormPack32:
                return Format::X8D24UnormPack32;
            case vk::Format::eD32Sfloat:
                return Format::D32Sfloat;
            case vk::Format::eS8Uint:
                return Format::S8Uint;
            case vk::Format::eD16UnormS8Uint:
                return Format::D16UnormS8Uint;
            case vk::Format::eD24UnormS8Uint:
                return Format::D24UnormS8Uint;
            case vk::Format::eD32SfloatS8Uint:
                return Format::D32SfloatS8Uint;
            case vk::Format::eBc1RgbUnormBlock:
                return Format::Bc1RgbUnormBlock;
            case vk::Format::eBc1RgbSrgbBlock:
                return Format::Bc1RgbSrgbBlock;
            case vk::Format::eBc1RgbaUnormBlock:
                return Format::Bc1RgbaUnormBlock;
            case vk::Format::eBc1RgbaSrgbBlock:
                return Format::Bc1RgbaSrgbBlock;
            case vk::Format::eBc2UnormBlock:
                return Format::Bc2UnormBlock;
            case vk::Format::eBc2SrgbBlock:
                return Format::Bc2SrgbBlock;
            case vk::Format::eBc3UnormBlock:
                return Format::Bc3UnormBlock;
            case vk::Format::eBc3SrgbBlock:
                return Format::Bc3SrgbBlock;
            case vk::Format::eBc4UnormBlock:
                return Format::Bc4UnormBlock;
            case vk::Format::eBc4SnormBlock:
                return Format::Bc4SnormBlock;
            case vk::Format::eBc5UnormBlock:
                return Format::Bc5UnormBlock;
            case vk::Format::eBc5SnormBlock:
                return Format::Bc5SnormBlock;
            case vk::Format::eBc6HUfloatBlock:
                return Format::Bc6HUfloatBlock;
            case vk::Format::eBc6HSfloatBlock:
                return Format::Bc6HSfloatBlock;
            case vk::Format::eBc7UnormBlock:
                return Format::Bc7UnormBlock;
            case vk::Format::eBc7SrgbBlock:
                return Format::Bc7SrgbBlock;
            case vk::Format::eEtc2R8G8B8UnormBlock:
                return Format::Etc2R8G8B8UnormBlock;
            case vk::Format::eEtc2R8G8B8SrgbBlock:
                return Format::Etc2R8G8B8SrgbBlock;
            case vk::Format::eEtc2R8G8B8A1UnormBlock:
                return Format::Etc2R8G8B8A1UnormBlock;
            case vk::Format::eEtc2R8G8B8A1SrgbBlock:
                return Format::Etc2R8G8B8A1SrgbBlock;
            case vk::Format::eEtc2R8G8B8A8UnormBlock:
                return Format::Etc2R8G8B8A8UnormBlock;
            case vk::Format::eEtc2R8G8B8A8SrgbBlock:
                return Format::Etc2R8G8B8A8SrgbBlock;
            case vk::Format::eEacR11UnormBlock:
                return Format::EacR11UnormBlock;
            case vk::Format::eEacR11SnormBlock:
                return Format::EacR11SnormBlock;
            case vk::Format::eEacR11G11UnormBlock:
                return Format::EacR11G11UnormBlock;
            case vk::Format::eEacR11G11SnormBlock:
                return Format::EacR11G11SnormBlock;
            case vk::Format::eAstc4x4UnormBlock:
                return Format::Astc4x4UnormBlock;
            case vk::Format::eAstc4x4SrgbBlock:
                return Format::Astc4x4SrgbBlock;
            case vk::Format::eAstc5x4UnormBlock:
                return Format::Astc5x4UnormBlock;
            case vk::Format::eAstc5x4SrgbBlock:
                return Format::Astc5x4SrgbBlock;
            case vk::Format::eAstc5x5UnormBlock:
                return Format::Astc5x5UnormBlock;
            case vk::Format::eAstc5x5SrgbBlock:
                return Format::Astc5x5SrgbBlock;
            case vk::Format::eAstc6x5UnormBlock:
                return Format::Astc6x5UnormBlock;
            case vk::Format::eAstc6x5SrgbBlock:
                return Format::Astc6x5SrgbBlock;
            case vk::Format::eAstc6x6UnormBlock:
                return Format::Astc6x6UnormBlock;
            case vk::Format::eAstc6x6SrgbBlock:
                return Format::Astc6x6SrgbBlock;
            case vk::Format::eAstc8x5UnormBlock:
                return Format::Astc8x5UnormBlock;
            case vk::Format::eAstc8x5SrgbBlock:
                return Format::Astc8x5SrgbBlock;
            case vk::Format::eAstc8x6UnormBlock:
                return Format::Astc8x6UnormBlock;
            case vk::Format::eAstc8x6SrgbBlock:
                return Format::Astc8x6SrgbBlock;
            case vk::Format::eAstc8x8UnormBlock:
                return Format::Astc8x8UnormBlock;
            case vk::Format::eAstc8x8SrgbBlock:
                return Format::Astc8x8SrgbBlock;
            case vk::Format::eAstc10x5UnormBlock:
                return Format::Astc10x5UnormBlock;
            case vk::Format::eAstc10x5SrgbBlock:
                return Format::Astc10x5SrgbBlock;
            case vk::Format::eAstc10x6UnormBlock:
                return Format::Astc10x6UnormBlock;
            case vk::Format::eAstc10x6SrgbBlock:
                return Format::Astc10x6SrgbBlock;
            case vk::Format::eAstc10x8UnormBlock:
                return Format::Astc10x8UnormBlock;
            case vk::Format::eAstc10x8SrgbBlock:
                return Format::Astc10x8SrgbBlock;
            case vk::Format::eAstc10x10UnormBlock:
                return Format::Astc10x10UnormBlock;
            case vk::Format::eAstc10x10SrgbBlock:
                return Format::Astc10x10SrgbBlock;
            case vk::Format::eAstc12x10UnormBlock:
                return Format::Astc12x10UnormBlock;
            case vk::Format::eAstc12x10SrgbBlock:
                return Format::Astc12x10SrgbBlock;
            case vk::Format::eAstc12x12UnormBlock:
                return Format::Astc12x12UnormBlock;
            case vk::Format::eAstc12x12SrgbBlock:
                return Format::Astc12x12SrgbBlock;
            case vk::Format::eG8B8G8R8422Unorm:
                return Format::G8B8G8R8422Unorm;
            // case vk::Format::eG8B8G8R8422UnormKHR:
            //     return Format::G8B8G8R8422UnormKHR;
            case vk::Format::eB8G8R8G8422Unorm:
                return Format::B8G8R8G8422Unorm;
            // case vk::Format::eB8G8R8G8422UnormKHR:
            //     return Format::B8G8R8G8422UnormKHR;
            case vk::Format::eG8B8R83Plane420Unorm:
                return Format::G8B8R83Plane420Unorm;
            // case vk::Format::eG8B8R83Plane420UnormKHR:
            //     return Format::G8B8R83Plane420UnormKHR;
            case vk::Format::eG8B8R82Plane420Unorm:
                return Format::G8B8R82Plane420Unorm;
            // case vk::Format::eG8B8R82Plane420UnormKHR:
            //     return Format::G8B8R82Plane420UnormKHR;
            case vk::Format::eG8B8R83Plane422Unorm:
                return Format::G8B8R83Plane422Unorm;
            // case vk::Format::eG8B8R83Plane422UnormKHR:
            //     return Format::G8B8R83Plane422UnormKHR;
            case vk::Format::eG8B8R82Plane422Unorm:
                return Format::G8B8R82Plane422Unorm;
            // case vk::Format::eG8B8R82Plane422UnormKHR:
            //     return Format::G8B8R82Plane422UnormKHR;
            case vk::Format::eG8B8R83Plane444Unorm:
                return Format::G8B8R83Plane444Unorm;
            // case vk::Format::eG8B8R83Plane444UnormKHR:
            //     return Format::G8B8R83Plane444UnormKHR;
            case vk::Format::eR10X6UnormPack16:
                return Format::R10X6UnormPack16;
            // case vk::Format::eR10X6UnormPack16KHR:
            //     return Format::R10X6UnormPack16KHR;
            case vk::Format::eR10X6G10X6Unorm2Pack16:
                return Format::R10X6G10X6Unorm2Pack16;
            // case vk::Format::eR10X6G10X6Unorm2Pack16KHR:
            //     return Format::R10X6G10X6Unorm2Pack16KHR;
            case vk::Format::eR10X6G10X6B10X6A10X6Unorm4Pack16:
                return Format::R10X6G10X6B10X6A10X6Unorm4Pack16;
            // case vk::Format::eR10X6G10X6B10X6A10X6Unorm4Pack16KHR:
            //     return Format::R10X6G10X6B10X6A10X6Unorm4Pack16KHR;
            case vk::Format::eG10X6B10X6G10X6R10X6422Unorm4Pack16:
                return Format::G10X6B10X6G10X6R10X6422Unorm4Pack16;
            // case vk::Format::eG10X6B10X6G10X6R10X6422Unorm4Pack16KHR:
            //     return Format::G10X6B10X6G10X6R10X6422Unorm4Pack16KHR;
            case vk::Format::eB10X6G10X6R10X6G10X6422Unorm4Pack16:
                return Format::B10X6G10X6R10X6G10X6422Unorm4Pack16;
            // case vk::Format::eB10X6G10X6R10X6G10X6422Unorm4Pack16KHR:
            //     return Format::B10X6G10X6R10X6G10X6422Unorm4Pack16KHR;
            case vk::Format::eG10X6B10X6R10X63Plane420Unorm3Pack16:
                return Format::G10X6B10X6R10X63Plane420Unorm3Pack16;
            // case vk::Format::eG10X6B10X6R10X63Plane420Unorm3Pack16KHR:
            //     return Format::G10X6B10X6R10X63Plane420Unorm3Pack16KHR;
            case vk::Format::eG10X6B10X6R10X62Plane420Unorm3Pack16:
                return Format::G10X6B10X6R10X62Plane420Unorm3Pack16;
            // case vk::Format::eG10X6B10X6R10X62Plane420Unorm3Pack16KHR:
            //     return Format::G10X6B10X6R10X62Plane420Unorm3Pack16KHR;
            case vk::Format::eG10X6B10X6R10X63Plane422Unorm3Pack16:
                return Format::G10X6B10X6R10X63Plane422Unorm3Pack16;
            // case vk::Format::eG10X6B10X6R10X63Plane422Unorm3Pack16KHR:
            //     return Format::G10X6B10X6R10X63Plane422Unorm3Pack16KHR;
            case vk::Format::eG10X6B10X6R10X62Plane422Unorm3Pack16:
                return Format::G10X6B10X6R10X62Plane422Unorm3Pack16;
            // case vk::Format::eG10X6B10X6R10X62Plane422Unorm3Pack16KHR:
            //     return Format::G10X6B10X6R10X62Plane422Unorm3Pack16KHR;
            case vk::Format::eG10X6B10X6R10X63Plane444Unorm3Pack16:
                return Format::G10X6B10X6R10X63Plane444Unorm3Pack16;
            // case vk::Format::eG10X6B10X6R10X63Plane444Unorm3Pack16KHR:
            //     return Format::G10X6B10X6R10X63Plane444Unorm3Pack16KHR;
            case vk::Format::eR12X4UnormPack16:
                return Format::R12X4UnormPack16;
            // case vk::Format::eR12X4UnormPack16KHR:
            //     return Format::R12X4UnormPack16KHR;
            case vk::Format::eR12X4G12X4Unorm2Pack16:
                return Format::R12X4G12X4Unorm2Pack16;
            // case vk::Format::eR12X4G12X4Unorm2Pack16KHR:
            //     return Format::R12X4G12X4Unorm2Pack16KHR;
            case vk::Format::eR12X4G12X4B12X4A12X4Unorm4Pack16:
                return Format::R12X4G12X4B12X4A12X4Unorm4Pack16;
            // case vk::Format::eR12X4G12X4B12X4A12X4Unorm4Pack16KHR:
            //     return Format::R12X4G12X4B12X4A12X4Unorm4Pack16KHR;
            case vk::Format::eG12X4B12X4G12X4R12X4422Unorm4Pack16:
                return Format::G12X4B12X4G12X4R12X4422Unorm4Pack16;
            // case vk::Format::eG12X4B12X4G12X4R12X4422Unorm4Pack16KHR:
            //     return Format::G12X4B12X4G12X4R12X4422Unorm4Pack16KHR;
            case vk::Format::eB12X4G12X4R12X4G12X4422Unorm4Pack16:
                return Format::B12X4G12X4R12X4G12X4422Unorm4Pack16;
            // case vk::Format::eB12X4G12X4R12X4G12X4422Unorm4Pack16KHR:
            //     return Format::B12X4G12X4R12X4G12X4422Unorm4Pack16KHR;
            case vk::Format::eG12X4B12X4R12X43Plane420Unorm3Pack16:
                return Format::G12X4B12X4R12X43Plane420Unorm3Pack16;
            // case vk::Format::eG12X4B12X4R12X43Plane420Unorm3Pack16KHR:
            //     return Format::G12X4B12X4R12X43Plane420Unorm3Pack16KHR;
            case vk::Format::eG12X4B12X4R12X42Plane420Unorm3Pack16:
                return Format::G12X4B12X4R12X42Plane420Unorm3Pack16;
            // case vk::Format::eG12X4B12X4R12X42Plane420Unorm3Pack16KHR:
            //     return Format::G12X4B12X4R12X42Plane420Unorm3Pack16KHR;
            case vk::Format::eG12X4B12X4R12X43Plane422Unorm3Pack16:
                return Format::G12X4B12X4R12X43Plane422Unorm3Pack16;
            // case vk::Format::eG12X4B12X4R12X43Plane422Unorm3Pack16KHR:
            //     return Format::G12X4B12X4R12X43Plane422Unorm3Pack16KHR;
            case vk::Format::eG12X4B12X4R12X42Plane422Unorm3Pack16:
                return Format::G12X4B12X4R12X42Plane422Unorm3Pack16;
            // case vk::Format::eG12X4B12X4R12X42Plane422Unorm3Pack16KHR:
            //     return Format::G12X4B12X4R12X42Plane422Unorm3Pack16KHR;
            case vk::Format::eG12X4B12X4R12X43Plane444Unorm3Pack16:
                return Format::G12X4B12X4R12X43Plane444Unorm3Pack16;
            // case vk::Format::eG12X4B12X4R12X43Plane444Unorm3Pack16KHR:
            //     return Format::G12X4B12X4R12X43Plane444Unorm3Pack16KHR;
            case vk::Format::eG16B16G16R16422Unorm:
                return Format::G16B16G16R16422Unorm;
            // case vk::Format::eG16B16G16R16422UnormKHR:
            //     return Format::G16B16G16R16422UnormKHR;
            case vk::Format::eB16G16R16G16422Unorm:
                return Format::B16G16R16G16422Unorm;
            // case vk::Format::eB16G16R16G16422UnormKHR:
            //     return Format::B16G16R16G16422UnormKHR;
            case vk::Format::eG16B16R163Plane420Unorm:
                return Format::G16B16R163Plane420Unorm;
            // case vk::Format::eG16B16R163Plane420UnormKHR:
            //     return Format::G16B16R163Plane420UnormKHR;
            case vk::Format::eG16B16R162Plane420Unorm:
                return Format::G16B16R162Plane420Unorm;
            // case vk::Format::eG16B16R162Plane420UnormKHR:
            //     return Format::G16B16R162Plane420UnormKHR;
            case vk::Format::eG16B16R163Plane422Unorm:
                return Format::G16B16R163Plane422Unorm;
            // case vk::Format::eG16B16R163Plane422UnormKHR:
            //     return Format::G16B16R163Plane422UnormKHR;
            case vk::Format::eG16B16R162Plane422Unorm:
                return Format::G16B16R162Plane422Unorm;
            // case vk::Format::eG16B16R162Plane422UnormKHR:
            //     return Format::G16B16R162Plane422UnormKHR;
            case vk::Format::eG16B16R163Plane444Unorm:
                return Format::G16B16R163Plane444Unorm;
            // case vk::Format::eG16B16R163Plane444UnormKHR:
            //     return Format::G16B16R163Plane444UnormKHR;
            case vk::Format::eG8B8R82Plane444Unorm:
                return Format::G8B8R82Plane444Unorm;
            // case vk::Format::eG8B8R82Plane444UnormEXT:
            //     return Format::G8B8R82Plane444UnormEXT;
            case vk::Format::eG10X6B10X6R10X62Plane444Unorm3Pack16:
                return Format::G10X6B10X6R10X62Plane444Unorm3Pack16;
            // case vk::Format::eG10X6B10X6R10X62Plane444Unorm3Pack16EXT:
            //     return Format::G10X6B10X6R10X62Plane444Unorm3Pack16EXT;
            case vk::Format::eG12X4B12X4R12X42Plane444Unorm3Pack16:
                return Format::G12X4B12X4R12X42Plane444Unorm3Pack16;
            // case vk::Format::eG12X4B12X4R12X42Plane444Unorm3Pack16EXT:
            //     return Format::G12X4B12X4R12X42Plane444Unorm3Pack16EXT;
            case vk::Format::eG16B16R162Plane444Unorm:
                return Format::G16B16R162Plane444Unorm;
            // case vk::Format::eG16B16R162Plane444UnormEXT:
            //     return Format::G16B16R162Plane444UnormEXT;
            case vk::Format::eA4R4G4B4UnormPack16:
                return Format::A4R4G4B4UnormPack16;
            // case vk::Format::eA4R4G4B4UnormPack16EXT:
            //     return Format::A4R4G4B4UnormPack16EXT;
            case vk::Format::eA4B4G4R4UnormPack16:
                return Format::A4B4G4R4UnormPack16;
            // case vk::Format::eA4B4G4R4UnormPack16EXT:
            //     return Format::A4B4G4R4UnormPack16EXT;
            case vk::Format::eAstc4x4SfloatBlock:
                return Format::Astc4x4SfloatBlock;
            // case vk::Format::eAstc4x4SfloatBlockEXT:
            //     return Format::Astc4x4SfloatBlockEXT;
            case vk::Format::eAstc5x4SfloatBlock:
                return Format::Astc5x4SfloatBlock;
            // case vk::Format::eAstc5x4SfloatBlockEXT:
            //     return Format::Astc5x4SfloatBlockEXT;
            case vk::Format::eAstc5x5SfloatBlock:
                return Format::Astc5x5SfloatBlock;
            // case vk::Format::eAstc5x5SfloatBlockEXT:
                // return Format::Astc5x5SfloatBlockEXT;
            case vk::Format::eAstc6x5SfloatBlock:
                return Format::Astc6x5SfloatBlock;
            // case vk::Format::eAstc6x5SfloatBlockEXT:
                // return Format::Astc6x5SfloatBlockEXT;
            case vk::Format::eAstc6x6SfloatBlock:
                return Format::Astc6x6SfloatBlock;
            // case vk::Format::eAstc6x6SfloatBlockEXT:
                // return Format::Astc6x6SfloatBlockEXT;
            case vk::Format::eAstc8x5SfloatBlock:
                return Format::Astc8x5SfloatBlock;
            // case vk::Format::eAstc8x5SfloatBlockEXT:
                // return Format::Astc8x5SfloatBlockEXT;
            case vk::Format::eAstc8x6SfloatBlock:
                return Format::Astc8x6SfloatBlock;
            // case vk::Format::eAstc8x6SfloatBlockEXT:
                // return Format::Astc8x6SfloatBlockEXT;
            case vk::Format::eAstc8x8SfloatBlock:
                return Format::Astc8x8SfloatBlock;
            // case vk::Format::eAstc8x8SfloatBlockEXT:
                // return Format::Astc8x8SfloatBlockEXT;
            case vk::Format::eAstc10x5SfloatBlock:
                return Format::Astc10x5SfloatBlock;
            // case vk::Format::eAstc10x5SfloatBlockEXT:
                // return Format::Astc10x5SfloatBlockEXT;
            case vk::Format::eAstc10x6SfloatBlock:
                return Format::Astc10x6SfloatBlock;
            // case vk::Format::eAstc10x6SfloatBlockEXT:
                // return Format::Astc10x6SfloatBlockEXT;
            case vk::Format::eAstc10x8SfloatBlock:
                return Format::Astc10x8SfloatBlock;
            // case vk::Format::eAstc10x8SfloatBlockEXT:
                // return Format::Astc10x8SfloatBlockEXT;
            case vk::Format::eAstc10x10SfloatBlock:
                return Format::Astc10x10SfloatBlock;
            // case vk::Format::eAstc10x10SfloatBlockEXT:
                // return Format::Astc10x10SfloatBlockEXT;
            case vk::Format::eAstc12x10SfloatBlock:
                return Format::Astc12x10SfloatBlock;
            // case vk::Format::eAstc12x10SfloatBlockEXT:
                // return Format::Astc12x10SfloatBlockEXT;
            case vk::Format::eAstc12x12SfloatBlock:
                return Format::Astc12x12SfloatBlock;
            // case vk::Format::eAstc12x12SfloatBlockEXT:
                // return Format::Astc12x12SfloatBlockEXT;
            case vk::Format::eA1B5G5R5UnormPack16:
                return Format::A1B5G5R5UnormPack16;
            // case vk::Format::eA1B5G5R5UnormPack16KHR:
                // return Format::A1B5G5R5UnormPack16KHR;
            case vk::Format::eA8Unorm:
                return Format::A8Unorm;
            // case vk::Format::eA8UnormKHR:
                // return Format::A8UnormKHR;
            case vk::Format::ePvrtc12BppUnormBlockIMG:
                return Format::Pvrtc12BppUnormBlockIMG;
            case vk::Format::ePvrtc14BppUnormBlockIMG:
                return Format::Pvrtc14BppUnormBlockIMG;
            case vk::Format::ePvrtc22BppUnormBlockIMG:
                return Format::Pvrtc22BppUnormBlockIMG;
            case vk::Format::ePvrtc24BppUnormBlockIMG:
                return Format::Pvrtc24BppUnormBlockIMG;
            case vk::Format::ePvrtc12BppSrgbBlockIMG:
                return Format::Pvrtc12BppSrgbBlockIMG;
            case vk::Format::ePvrtc14BppSrgbBlockIMG:
                return Format::Pvrtc14BppSrgbBlockIMG;
            case vk::Format::ePvrtc22BppSrgbBlockIMG:
                return Format::Pvrtc22BppSrgbBlockIMG;
            case vk::Format::ePvrtc24BppSrgbBlockIMG:
                return Format::Pvrtc24BppSrgbBlockIMG;
            case vk::Format::eAstc3x3x3UnormBlockEXT:
                return Format::Astc3x3x3UnormBlockEXT;
            case vk::Format::eAstc3x3x3SrgbBlockEXT:
                return Format::Astc3x3x3SrgbBlockEXT;
            case vk::Format::eAstc3x3x3SfloatBlockEXT:
                return Format::Astc3x3x3SfloatBlockEXT;
            case vk::Format::eAstc4x3x3UnormBlockEXT:
                return Format::Astc4x3x3UnormBlockEXT;
            case vk::Format::eAstc4x3x3SrgbBlockEXT:
                return Format::Astc4x3x3SrgbBlockEXT;
            case vk::Format::eAstc4x3x3SfloatBlockEXT:
                return Format::Astc4x3x3SfloatBlockEXT;
            case vk::Format::eAstc4x4x3UnormBlockEXT:
                return Format::Astc4x4x3UnormBlockEXT;
            case vk::Format::eAstc4x4x3SrgbBlockEXT:
                return Format::Astc4x4x3SrgbBlockEXT;
            case vk::Format::eAstc4x4x3SfloatBlockEXT:
                return Format::Astc4x4x3SfloatBlockEXT;
            case vk::Format::eAstc4x4x4UnormBlockEXT:
                return Format::Astc4x4x4UnormBlockEXT;
            case vk::Format::eAstc4x4x4SrgbBlockEXT:
                return Format::Astc4x4x4SrgbBlockEXT;
            case vk::Format::eAstc4x4x4SfloatBlockEXT:
                return Format::Astc4x4x4SfloatBlockEXT;
            case vk::Format::eAstc5x4x4UnormBlockEXT:
                return Format::Astc5x4x4UnormBlockEXT;
            case vk::Format::eAstc5x4x4SrgbBlockEXT:
                return Format::Astc5x4x4SrgbBlockEXT;
            case vk::Format::eAstc5x4x4SfloatBlockEXT:
                return Format::Astc5x4x4SfloatBlockEXT;
            case vk::Format::eAstc5x5x4UnormBlockEXT:
                return Format::Astc5x5x4UnormBlockEXT;
            case vk::Format::eAstc5x5x4SrgbBlockEXT:
                return Format::Astc5x5x4SrgbBlockEXT;
            case vk::Format::eAstc5x5x4SfloatBlockEXT:
                return Format::Astc5x5x4SfloatBlockEXT;
            case vk::Format::eAstc5x5x5UnormBlockEXT:
                return Format::Astc5x5x5UnormBlockEXT;
            case vk::Format::eAstc5x5x5SrgbBlockEXT:
                return Format::Astc5x5x5SrgbBlockEXT;
            case vk::Format::eAstc5x5x5SfloatBlockEXT:
                return Format::Astc5x5x5SfloatBlockEXT;
            case vk::Format::eAstc6x5x5UnormBlockEXT:
                return Format::Astc6x5x5UnormBlockEXT;
            case vk::Format::eAstc6x5x5SrgbBlockEXT:
                return Format::Astc6x5x5SrgbBlockEXT;
            case vk::Format::eAstc6x5x5SfloatBlockEXT:
                return Format::Astc6x5x5SfloatBlockEXT;
            case vk::Format::eAstc6x6x5UnormBlockEXT:
                return Format::Astc6x6x5UnormBlockEXT;
            case vk::Format::eAstc6x6x5SrgbBlockEXT:
                return Format::Astc6x6x5SrgbBlockEXT;
            case vk::Format::eAstc6x6x5SfloatBlockEXT:
                return Format::Astc6x6x5SfloatBlockEXT;
            case vk::Format::eAstc6x6x6UnormBlockEXT:
                return Format::Astc6x6x6UnormBlockEXT;
            case vk::Format::eAstc6x6x6SrgbBlockEXT:
                return Format::Astc6x6x6SrgbBlockEXT;
            case vk::Format::eAstc6x6x6SfloatBlockEXT:
                return Format::Astc6x6x6SfloatBlockEXT;
            case vk::Format::eR8BoolARM:
                return Format::R8BoolARM;
            case vk::Format::eR16SfloatFpencodingBfloat16ARM:
                return Format::R16SfloatFpencodingBfloat16ARM;
            case vk::Format::eR8SfloatFpencodingFloat8E4M3ARM:
                return Format::R8SfloatFpencodingFloat8E4M3ARM;
            case vk::Format::eR8SfloatFpencodingFloat8E5M2ARM:
                return Format::R8SfloatFpencodingFloat8E5M2ARM;
            case vk::Format::eR16G16Sfixed5NV:
                return Format::R16G16Sfixed5NV;
            // case vk::Format::eR16G16S105NV:
                // return Format::R16G16S105NV;
            case vk::Format::eR10X6UintPack16ARM:
                return Format::R10X6UintPack16ARM;
            case vk::Format::eR10X6G10X6Uint2Pack16ARM:
                return Format::R10X6G10X6Uint2Pack16ARM;
            case vk::Format::eR10X6G10X6B10X6A10X6Uint4Pack16ARM:
                return Format::R10X6G10X6B10X6A10X6Uint4Pack16ARM;
            case vk::Format::eR12X4UintPack16ARM:
                return Format::R12X4UintPack16ARM;
            case vk::Format::eR12X4G12X4Uint2Pack16ARM:
                return Format::R12X4G12X4Uint2Pack16ARM;
            case vk::Format::eR12X4G12X4B12X4A12X4Uint4Pack16ARM:
                return Format::R12X4G12X4B12X4A12X4Uint4Pack16ARM;
            case vk::Format::eR14X2UintPack16ARM:
                return Format::R14X2UintPack16ARM;
            case vk::Format::eR14X2G14X2Uint2Pack16ARM:
                return Format::R14X2G14X2Uint2Pack16ARM;
            case vk::Format::eR14X2G14X2B14X2A14X2Uint4Pack16ARM:
                return Format::R14X2G14X2B14X2A14X2Uint4Pack16ARM;
            case vk::Format::eR14X2UnormPack16ARM:
                return Format::R14X2UnormPack16ARM;
            case vk::Format::eR14X2G14X2Unorm2Pack16ARM:
                return Format::R14X2G14X2Unorm2Pack16ARM;
            case vk::Format::eR14X2G14X2B14X2A14X2Unorm4Pack16ARM:
                return Format::R14X2G14X2B14X2A14X2Unorm4Pack16ARM;
            case vk::Format::eG14X2B14X2R14X22Plane420Unorm3Pack16ARM:
                return Format::G14X2B14X2R14X22Plane420Unorm3Pack16ARM;
            case vk::Format::eG14X2B14X2R14X22Plane422Unorm3Pack16ARM:
                return Format::G14X2B14X2R14X22Plane422Unorm3Pack16ARM;
            }
            return Format::Undefined;
        }
        PresentMode ExtractPresentMode(vk::PresentModeKHR value)
        {
            switch (value) {
            case vk::PresentModeKHR::eImmediate:
                return PresentMode::Immediate;
            case vk::PresentModeKHR::eMailbox:
                return PresentMode::Mailbox;
            case vk::PresentModeKHR::eFifo:
                return PresentMode::Fifo;
            case vk::PresentModeKHR::eFifoRelaxed:
                return PresentMode::FifoRelaxed;
            case vk::PresentModeKHR::eSharedDemandRefresh:
                return PresentMode::SharedDemandRefresh;
            case vk::PresentModeKHR::eSharedContinuousRefresh:
                return PresentMode::SharedContinuousRefresh;
            case vk::PresentModeKHR::eFifoLatestReady:
                return PresentMode::FifoLatestReady;
                // case vk::PresentModeKHR::eFifoLatestReadyEXT:
                //     break;
            }

            return PresentMode::Fifo;
        }
    }
    
    VulkanPhysicalDevice::VulkanPhysicalDevice(const RenderBackend* backend, const vk::raii::PhysicalDevice& physicalDevice) :
    PhysicalDevice(backend),
    _physicalDevice(physicalDevice),
    Internal(this)
    {
    }

    VulkanPhysicalDevice::~VulkanPhysicalDevice() = default;

    LogicalDevice VulkanPhysicalDevice::CreateLogicalDevice(const LogicalDeviceProperties& properties) const
    {
        return VulkanLogicalDevice(this, properties);
    }

    bool VulkanPhysicalDevice::HasExtension(const char* extensionName) const
    {
        const auto extensions = _physicalDevice.enumerateDeviceExtensionProperties();

        return std::any_of(
            extensions.begin(),
            extensions.end(),
            [extensionName](const auto& extension)
            {
                return strcmp(extension.extensionName, extensionName) == 0;
            });
    }

    bool VulkanPhysicalDevice::HasFeature(const char* featureName) const
    {
        return PhysicalDevice::HasFeature(featureName);
    }

    bool VulkanPhysicalDevice::IsWindowSupported(uint32_t queueFamilyIndex, const BackendWindowData* data) const
    {
        if (data == nullptr) return false;
        const auto vkWindowData = dynamic_cast<const VulkanWindowData*>(data);
        return _physicalDevice.getSurfaceSupportKHR(queueFamilyIndex, vkWindowData->getSurface());
    }


    SurfaceCapabilities VulkanPhysicalDevice::GetSurfaceCapabilities(const BackendWindowData* data) const
    {
        const auto vkWindowData = dynamic_cast<const VulkanWindowData*>(data);
        auto surfaceCapabilities = _physicalDevice.getSurfaceCapabilitiesKHR(vkWindowData->getSurface());
        SurfaceCapabilities surfaceCapabilitiesResult;
        surfaceCapabilitiesResult.currentExtent = Extent2D{
            surfaceCapabilities.currentExtent.width,
            surfaceCapabilities.currentExtent.height
        };
        surfaceCapabilitiesResult.maxImageArrayLayers = surfaceCapabilities.maxImageArrayLayers;
        surfaceCapabilitiesResult.maxImageCount = surfaceCapabilities.maxImageCount;
        surfaceCapabilitiesResult.maxImageExtent = Extent2D{
            surfaceCapabilities.maxImageExtent.width,
            surfaceCapabilities.maxImageExtent.height
        };
        surfaceCapabilitiesResult.minImageCount = surfaceCapabilities.minImageCount;
        surfaceCapabilitiesResult.minImageExtent = Extent2D{
            surfaceCapabilities.minImageExtent.width,
            surfaceCapabilities.minImageExtent.height
        };
        surfaceCapabilitiesResult.currentTransform = ConvertCurrentTransform(surfaceCapabilities.currentTransform);
        surfaceCapabilitiesResult.supportedCompositeAlpha = ExtractCompositeAlpha(surfaceCapabilities.supportedCompositeAlpha);
        surfaceCapabilitiesResult.supportedTransforms = ExtractSurfaceTransforms(surfaceCapabilities.supportedTransforms);
        surfaceCapabilitiesResult.supportedUsageFlags = ExtractSupportedUsageFlags(surfaceCapabilities.supportedUsageFlags);
        return surfaceCapabilitiesResult;
    }

    std::vector<SurfaceFormat> VulkanPhysicalDevice::GetSurfaceFormats(const BackendWindowData* data) const
    {
        const auto vkWindowData = dynamic_cast<const VulkanWindowData*>(data);
        std::vector<vk::SurfaceFormatKHR> availableFormats = _physicalDevice.getSurfaceFormatsKHR(vkWindowData->getSurface());
        std::vector<SurfaceFormat> surfaceFormats;
        surfaceFormats.reserve(availableFormats.size());
        for (const auto format : availableFormats)
            surfaceFormats.push_back(SurfaceFormat{
                ExtractColorSpace(format.colorSpace),
                ExtractFormat(format.format)
            });
        return surfaceFormats;
    }

    std::vector<PresentMode> VulkanPhysicalDevice::GetSurfacePresentModes(const BackendWindowData* data) const
    {
        const auto vkWindowData = dynamic_cast<const VulkanWindowData*>(data);
        std::vector<vk::PresentModeKHR> availablePresentModes = _physicalDevice.getSurfacePresentModesKHR(vkWindowData->getSurface());
        std::vector<PresentMode> presentModes;
        presentModes.reserve(availablePresentModes.size());
        for (const auto presentMode : availablePresentModes)
            presentModes.push_back(ExtractPresentMode(presentMode));
        return presentModes;
    }

    void VulkanPhysicalDevice::ExtractDefaultFeatures(std::set<const char*>& features, const PhysicalDeviceFeatureQuery& query) const
    {
        const auto vkFeatures = _physicalDevice.getFeatures();
        TryAddFeature(features, query, vkFeatures.robustBufferAccess, "robustBufferAccess");
        TryAddFeature(features, query, vkFeatures.fullDrawIndexUint32, "fullDrawIndexUint32");
        TryAddFeature(features, query, vkFeatures.imageCubeArray, "imageCubeArray");
        TryAddFeature(features, query, vkFeatures.independentBlend, "independentBlend");
        TryAddFeature(features, query, vkFeatures.geometryShader, "geometryShader");
        TryAddFeature(features, query, vkFeatures.tessellationShader, "tessellationShader");
        TryAddFeature(features, query, vkFeatures.sampleRateShading, "sampleRateShading");
        TryAddFeature(features, query, vkFeatures.dualSrcBlend, "dualSrcBlend");
        TryAddFeature(features, query, vkFeatures.logicOp, "logicOp");
        TryAddFeature(features, query, vkFeatures.multiDrawIndirect, "multiDrawIndirect");
        TryAddFeature(features, query, vkFeatures.drawIndirectFirstInstance, "drawIndirectFirstInstance");
        TryAddFeature(features, query, vkFeatures.depthClamp, "depthClamp");
        TryAddFeature(features, query, vkFeatures.depthBiasClamp, "depthBiasClamp");
        TryAddFeature(features, query, vkFeatures.fillModeNonSolid, "fillModeNonSolid");
        TryAddFeature(features, query, vkFeatures.depthBounds, "depthBounds");
        TryAddFeature(features, query, vkFeatures.wideLines, "wideLines");
        TryAddFeature(features, query, vkFeatures.largePoints, "largePoints");
        TryAddFeature(features, query, vkFeatures.alphaToOne, "alphaToOne");
        TryAddFeature(features, query, vkFeatures.multiViewport, "multiViewport");
        TryAddFeature(features, query, vkFeatures.samplerAnisotropy, "samplerAnisotropy");
        TryAddFeature(features, query, vkFeatures.textureCompressionETC2, "textureCompressionETC2");
        TryAddFeature(features, query, vkFeatures.textureCompressionASTC_LDR, "textureCompressionASTC_LDR");
        TryAddFeature(features, query, vkFeatures.textureCompressionBC, "textureCompressionBC");
        TryAddFeature(features, query, vkFeatures.occlusionQueryPrecise, "occlusionQueryPrecise");
        TryAddFeature(features, query, vkFeatures.pipelineStatisticsQuery, "pipelineStatisticsQuery");
        TryAddFeature(features, query, vkFeatures.vertexPipelineStoresAndAtomics, "vertexPipelineStoresAndAtomics");
        TryAddFeature(features, query, vkFeatures.fragmentStoresAndAtomics, "fragmentStoresAndAtomics");
        TryAddFeature(features, query, vkFeatures.shaderTessellationAndGeometryPointSize, "shaderTessellationAndGeometryPointSize");
        TryAddFeature(features, query, vkFeatures.shaderImageGatherExtended, "shaderImageGatherExtended");
        TryAddFeature(features, query, vkFeatures.shaderStorageImageExtendedFormats, "shaderStorageImageExtendedFormats");
        TryAddFeature(features, query, vkFeatures.shaderStorageImageMultisample, "shaderStorageImageMultisample");
        TryAddFeature(features, query, vkFeatures.shaderStorageImageReadWithoutFormat, "shaderStorageImageReadWithoutFormat");
        TryAddFeature(features, query, vkFeatures.shaderStorageImageWriteWithoutFormat, "shaderStorageImageWriteWithoutFormat");
        TryAddFeature(features, query, vkFeatures.shaderUniformBufferArrayDynamicIndexing, "shaderUniformBufferArrayDynamicIndexing");
        TryAddFeature(features, query, vkFeatures.shaderSampledImageArrayDynamicIndexing, "shaderSampledImageArrayDynamicIndexing");
        TryAddFeature(features, query, vkFeatures.shaderStorageBufferArrayDynamicIndexing, "shaderStorageBufferArrayDynamicIndexing");
        TryAddFeature(features, query, vkFeatures.shaderStorageImageArrayDynamicIndexing, "shaderStorageImageArrayDynamicIndexing");
        TryAddFeature(features, query, vkFeatures.shaderClipDistance, "shaderClipDistance");
        TryAddFeature(features, query, vkFeatures.shaderCullDistance, "shaderCullDistance");
        TryAddFeature(features, query, vkFeatures.shaderFloat64, "shaderFloat64");
        TryAddFeature(features, query, vkFeatures.shaderInt64, "shaderInt64");
        TryAddFeature(features, query, vkFeatures.shaderInt16, "shaderInt16");
        TryAddFeature(features, query, vkFeatures.shaderResourceResidency, "shaderResourceResidency");
        TryAddFeature(features, query, vkFeatures.shaderResourceMinLod, "shaderResourceMinLod");
        TryAddFeature(features, query, vkFeatures.sparseBinding, "sparseBinding");
        TryAddFeature(features, query, vkFeatures.sparseResidencyBuffer, "sparseResidencyBuffer");
        TryAddFeature(features, query, vkFeatures.sparseResidencyImage2D, "sparseResidencyImage2D");
        TryAddFeature(features, query, vkFeatures.sparseResidencyImage3D, "sparseResidencyImage3D");
        TryAddFeature(features, query, vkFeatures.sparseResidency2Samples, "sparseResidency2Samples");
        TryAddFeature(features, query, vkFeatures.sparseResidency4Samples, "sparseResidency4Samples");
        TryAddFeature(features, query, vkFeatures.sparseResidency8Samples, "sparseResidency8Samples");
        TryAddFeature(features, query, vkFeatures.sparseResidency16Samples, "sparseResidency16Samples");
        TryAddFeature(features, query, vkFeatures.sparseResidencyAliased, "sparseResidencyAliased");
        TryAddFeature(features, query, vkFeatures.variableMultisampleRate, "variableMultisampleRate");
        TryAddFeature(features, query, vkFeatures.inheritedQueries, "inheritedQueries");
    }

    static void AddVulkan12Features(
        const PhysicalDeviceFeatureQuery& query,
        std::set<const char*> features,
        const vk::PhysicalDeviceVulkan12Features& vkFeatures)
    {
        TryAddFeature(features, query, vkFeatures.samplerMirrorClampToEdge, "samplerMirrorClampToEdge");
        TryAddFeature(features, query, vkFeatures.drawIndirectCount, "drawIndirectCount");
        TryAddFeature(features, query, vkFeatures.storageBuffer8BitAccess, "storageBuffer8BitAccess");
        TryAddFeature(features, query, vkFeatures.uniformAndStorageBuffer8BitAccess, "uniformAndStorageBuffer8BitAccess");
        TryAddFeature(features, query, vkFeatures.storagePushConstant8, "storagePushConstant8");
        TryAddFeature(features, query, vkFeatures.shaderBufferInt64Atomics, "shaderBufferInt64Atomics");
        TryAddFeature(features, query, vkFeatures.shaderSharedInt64Atomics, "shaderSharedInt64Atomics");
        TryAddFeature(features, query, vkFeatures.shaderFloat16, "shaderFloat16");
        TryAddFeature(features, query, vkFeatures.shaderInt8, "shaderInt8");
        TryAddFeature(features, query, vkFeatures.descriptorIndexing, "descriptorIndexing");
        TryAddFeature(features, query, vkFeatures.shaderInputAttachmentArrayDynamicIndexing, "shaderInputAttachmentArrayDynamicIndexing");
        TryAddFeature(features, query, vkFeatures.shaderUniformTexelBufferArrayDynamicIndexing, "shaderUniformTexelBufferArrayDynamicIndexing");
        TryAddFeature(features, query, vkFeatures.shaderStorageTexelBufferArrayDynamicIndexing, "shaderStorageTexelBufferArrayDynamicIndexing");
        TryAddFeature(features, query, vkFeatures.shaderUniformBufferArrayNonUniformIndexing, "shaderUniformBufferArrayNonUniformIndexing");
        TryAddFeature(features, query, vkFeatures.shaderSampledImageArrayNonUniformIndexing, "shaderSampledImageArrayNonUniformIndexing");
        TryAddFeature(features, query, vkFeatures.shaderStorageBufferArrayNonUniformIndexing, "shaderStorageBufferArrayNonUniformIndexing");
        TryAddFeature(features, query, vkFeatures.shaderStorageImageArrayNonUniformIndexing, "shaderStorageImageArrayNonUniformIndexing");
        TryAddFeature(features, query, vkFeatures.shaderInputAttachmentArrayNonUniformIndexing, "shaderInputAttachmentArrayNonUniformIndexing");
        TryAddFeature(features, query, vkFeatures.shaderUniformTexelBufferArrayNonUniformIndexing, "shaderUniformTexelBufferArrayNonUniformIndexing");
        TryAddFeature(features, query, vkFeatures.shaderStorageTexelBufferArrayNonUniformIndexing, "shaderStorageTexelBufferArrayNonUniformIndexing");
        TryAddFeature(features, query, vkFeatures.descriptorBindingUniformBufferUpdateAfterBind, "descriptorBindingUniformBufferUpdateAfterBind");
        TryAddFeature(features, query, vkFeatures.descriptorBindingSampledImageUpdateAfterBind, "descriptorBindingSampledImageUpdateAfterBind");
        TryAddFeature(features, query, vkFeatures.descriptorBindingStorageImageUpdateAfterBind, "descriptorBindingStorageImageUpdateAfterBind");
        TryAddFeature(features, query, vkFeatures.descriptorBindingStorageBufferUpdateAfterBind, "descriptorBindingStorageBufferUpdateAfterBind");
        TryAddFeature(features, query, vkFeatures.descriptorBindingUniformTexelBufferUpdateAfterBind, "descriptorBindingUniformTexelBufferUpdateAfterBind");
        TryAddFeature(features, query, vkFeatures.descriptorBindingStorageTexelBufferUpdateAfterBind, "descriptorBindingStorageTexelBufferUpdateAfterBind");
        TryAddFeature(features, query, vkFeatures.descriptorBindingUpdateUnusedWhilePending, "descriptorBindingUpdateUnusedWhilePending");
        TryAddFeature(features, query, vkFeatures.descriptorBindingPartiallyBound, "descriptorBindingPartiallyBound");
        TryAddFeature(features, query, vkFeatures.descriptorBindingVariableDescriptorCount, "descriptorBindingVariableDescriptorCount");
        TryAddFeature(features, query, vkFeatures.runtimeDescriptorArray, "runtimeDescriptorArray");
        TryAddFeature(features, query, vkFeatures.samplerFilterMinmax, "samplerFilterMinmax");
        TryAddFeature(features, query, vkFeatures.scalarBlockLayout, "scalarBlockLayout");
        TryAddFeature(features, query, vkFeatures.imagelessFramebuffer, "imagelessFramebuffer");
        TryAddFeature(features, query, vkFeatures.uniformBufferStandardLayout, "uniformBufferStandardLayout");
        TryAddFeature(features, query, vkFeatures.shaderSubgroupExtendedTypes, "shaderSubgroupExtendedTypes");
        TryAddFeature(features, query, vkFeatures.separateDepthStencilLayouts, "separateDepthStencilLayouts");
        TryAddFeature(features, query, vkFeatures.hostQueryReset, "hostQueryReset");
        TryAddFeature(features, query, vkFeatures.timelineSemaphore, "timelineSemaphore");
        TryAddFeature(features, query, vkFeatures.bufferDeviceAddress, "bufferDeviceAddress");
        TryAddFeature(features, query, vkFeatures.bufferDeviceAddressCaptureReplay, "bufferDeviceAddressCaptureReplay");
        TryAddFeature(features, query, vkFeatures.bufferDeviceAddressMultiDevice, "bufferDeviceAddressMultiDevice");
        TryAddFeature(features, query, vkFeatures.vulkanMemoryModel, "vulkanMemoryModel");
        TryAddFeature(features, query, vkFeatures.vulkanMemoryModelDeviceScope, "vulkanMemoryModelDeviceScope");
        TryAddFeature(features, query, vkFeatures.vulkanMemoryModelAvailabilityVisibilityChains, "vulkanMemoryModelAvailabilityVisibilityChains");
        TryAddFeature(features, query, vkFeatures.shaderOutputViewportIndex, "shaderOutputViewportIndex");
        TryAddFeature(features, query, vkFeatures.shaderOutputLayer, "shaderOutputLayer");
        TryAddFeature(features, query, vkFeatures.subgroupBroadcastDynamicId, "subgroupBroadcastDynamicId");
    }
    
    static void AddVulkan13Features(
        const PhysicalDeviceFeatureQuery& query,
        std::set<const char*> features,
        const vk::PhysicalDeviceVulkan13Features& vkFeatures)
    {
        TryAddFeature(features, query, vkFeatures.robustImageAccess, "robustImageAccess");
        TryAddFeature(features, query, vkFeatures.inlineUniformBlock, "inlineUniformBlock");
        TryAddFeature(features, query, vkFeatures.descriptorBindingInlineUniformBlockUpdateAfterBind, "descriptorBindingInlineUniformBlockUpdateAfterBind");
        TryAddFeature(features, query, vkFeatures.pipelineCreationCacheControl, "pipelineCreationCacheControl");
        TryAddFeature(features, query, vkFeatures.privateData, "privateData");
        TryAddFeature(features, query, vkFeatures.shaderDemoteToHelperInvocation, "shaderDemoteToHelperInvocation");
        TryAddFeature(features, query, vkFeatures.shaderTerminateInvocation, "shaderTerminateInvocation");
        TryAddFeature(features, query, vkFeatures.subgroupSizeControl, "subgroupSizeControl");
        TryAddFeature(features, query, vkFeatures.computeFullSubgroups, "computeFullSubgroups");
        TryAddFeature(features, query, vkFeatures.synchronization2, "synchronization2");
        TryAddFeature(features, query, vkFeatures.textureCompressionASTC_HDR, "textureCompressionASTC_HDR");
        TryAddFeature(features, query, vkFeatures.shaderZeroInitializeWorkgroupMemory, "shaderZeroInitializeWorkgroupMemory");
        TryAddFeature(features, query, vkFeatures.dynamicRendering, "dynamicRendering");
        TryAddFeature(features, query, vkFeatures.shaderIntegerDotProduct, "shaderIntegerDotProduct");
        TryAddFeature(features, query, vkFeatures.maintenance4, "maintenance4");
    }

    std::set<const char*> VulkanPhysicalDevice::QueryFeaturesInternal(const PhysicalDeviceFeatureQuery& query) const
    {
        std::set<const char*> features;
        const bool includeFeatures12 = HasFeatureSet(query.featureSets, "Vulkan12");
        const bool includeFeatures13 = HasFeatureSet(query.featureSets, "Vulkan13");
        const bool includeFeaturesExtendedDynamicState = HasFeatureSet(query.featureSets, "ExtendedDynamicState");

        if (query.includeDefaultFeatures)
            ExtractDefaultFeatures(features, query);

        if (!includeFeatures12 && !includeFeatures13 && !includeFeaturesExtendedDynamicState)
            return features;

        auto featureChain = _physicalDevice.getFeatures2<
            vk::PhysicalDeviceFeatures2,
            vk::PhysicalDeviceVulkan12Features,
            vk::PhysicalDeviceVulkan13Features,
            vk::PhysicalDeviceExtendedDynamicStateFeaturesEXT
        >();

        const auto& features12 = featureChain.get<vk::PhysicalDeviceVulkan12Features>();
        const auto& features13 = featureChain.get<vk::PhysicalDeviceVulkan13Features>();
        const auto& featuresExtendedDynamicState = featureChain.get<vk::PhysicalDeviceExtendedDynamicStateFeaturesEXT>();

        if (includeFeatures12) AddVulkan12Features(query, features, features12);
        if (includeFeatures13) AddVulkan13Features(query, features, features13);
        if (includeFeaturesExtendedDynamicState) TryAddFeature(features, query, featuresExtendedDynamicState.extendedDynamicState, "extendedDynamicState");
    
        // Bool32        (.+?)\s*?\= \{\}\;     -->     TryAddFeature(features, query, features13.$1, "$1");

        return features;
    }

    std::set<const char*> VulkanPhysicalDevice::GetFeatures() const
    {
        return QueryFeatures({});
    }

    PhysicalDeviceProperties VulkanPhysicalDevice::GetProperties() const
    {
        const auto vkProperties = _physicalDevice.getProperties();
        auto properties = PhysicalDeviceProperties();
        properties.deviceName = vkProperties.deviceName;
        properties.deviceId = vkProperties.deviceID;
        properties.vendorId = vkProperties.vendorID;
        switch (vkProperties.deviceType) {
        case vk::PhysicalDeviceType::eOther:
            properties.deviceType = Other;
            break;
        case vk::PhysicalDeviceType::eIntegratedGpu:
            properties.deviceType = IntegratedGPU;
            break;
        case vk::PhysicalDeviceType::eDiscreteGpu:
            properties.deviceType = DiscreteGPU;
            break;
        case vk::PhysicalDeviceType::eVirtualGpu:
            properties.deviceType = VirtualGPU;
            break;
        case vk::PhysicalDeviceType::eCpu:
            properties.deviceType = CPU;
            break;
        }

        properties.apiVersionMajor = VK_VERSION_MAJOR(vkProperties.apiVersion);
        properties.apiVersionMinor = VK_VERSION_MINOR(vkProperties.apiVersion);
        properties.apiVersionPatch = VK_VERSION_PATCH(vkProperties.apiVersion);

        properties.driverVersionMajor = VK_VERSION_MAJOR(vkProperties.driverVersion);
        properties.driverVersionMinor = VK_VERSION_MINOR(vkProperties.driverVersion);
        properties.driverVersionPatch = VK_VERSION_PATCH(vkProperties.driverVersion);

        properties.limits.maxImageDimension2D = vkProperties.limits.maxImageDimension2D;
        properties.limits.maxImageDimension3D = vkProperties.limits.maxImageDimension3D;
        properties.limits.maxImageDimensionCube = vkProperties.limits.maxImageDimensionCube;
        properties.limits.maxImageArrayLayers = vkProperties.limits.maxImageArrayLayers;
        properties.limits.maxTexelBufferElements = vkProperties.limits.maxTexelBufferElements;
        properties.limits.maxUniformBufferRange = vkProperties.limits.maxUniformBufferRange;
        properties.limits.maxStorageBufferRange = vkProperties.limits.maxStorageBufferRange;
        properties.limits.maxPushConstantsSize = vkProperties.limits.maxPushConstantsSize;
        properties.limits.maxMemoryAllocationCount = vkProperties.limits.maxMemoryAllocationCount;
        properties.limits.maxSamplerAllocationCount = vkProperties.limits.maxSamplerAllocationCount;
        properties.limits.bufferImageGranularity = vkProperties.limits.bufferImageGranularity;
        properties.limits.sparseAddressSpaceSize = vkProperties.limits.sparseAddressSpaceSize;
        properties.limits.maxBoundDescriptorSets = vkProperties.limits.maxBoundDescriptorSets;
        properties.limits.maxPerStageDescriptorSamplers = vkProperties.limits.maxPerStageDescriptorSamplers;
        properties.limits.maxPerStageDescriptorUniformBuffers = vkProperties.limits.maxPerStageDescriptorUniformBuffers;
        properties.limits.maxPerStageDescriptorStorageBuffers = vkProperties.limits.maxPerStageDescriptorStorageBuffers;
        properties.limits.maxPerStageDescriptorSampledImages = vkProperties.limits.maxPerStageDescriptorSampledImages;
        properties.limits.maxPerStageDescriptorStorageImages = vkProperties.limits.maxPerStageDescriptorStorageImages;
        properties.limits.maxPerStageDescriptorInputAttachments = vkProperties.limits.maxPerStageDescriptorInputAttachments;
        properties.limits.maxPerStageResources = vkProperties.limits.maxPerStageResources;
        properties.limits.maxDescriptorSetSamplers = vkProperties.limits.maxDescriptorSetSamplers;
        properties.limits.maxDescriptorSetUniformBuffers = vkProperties.limits.maxDescriptorSetUniformBuffers;
        properties.limits.maxDescriptorSetUniformBuffersDynamic = vkProperties.limits.maxDescriptorSetUniformBuffersDynamic;
        properties.limits.maxDescriptorSetStorageBuffers = vkProperties.limits.maxDescriptorSetStorageBuffers;
        properties.limits.maxDescriptorSetStorageBuffersDynamic = vkProperties.limits.maxDescriptorSetStorageBuffersDynamic;
        properties.limits.maxDescriptorSetSampledImages = vkProperties.limits.maxDescriptorSetSampledImages;
        properties.limits.maxDescriptorSetStorageImages = vkProperties.limits.maxDescriptorSetStorageImages;
        properties.limits.maxDescriptorSetInputAttachments = vkProperties.limits.maxDescriptorSetInputAttachments;
        properties.limits.maxVertexInputAttributes = vkProperties.limits.maxVertexInputAttributes;
        properties.limits.maxVertexInputBindings = vkProperties.limits.maxVertexInputBindings;
        properties.limits.maxVertexInputAttributeOffset = vkProperties.limits.maxVertexInputAttributeOffset;
        properties.limits.maxVertexInputBindingStride = vkProperties.limits.maxVertexInputBindingStride;
        properties.limits.maxVertexOutputComponents = vkProperties.limits.maxVertexOutputComponents;
        properties.limits.maxTessellationGenerationLevel = vkProperties.limits.maxTessellationGenerationLevel;
        properties.limits.maxTessellationPatchSize = vkProperties.limits.maxTessellationPatchSize;
        properties.limits.maxTessellationControlPerVertexInputComponents = vkProperties.limits.maxTessellationControlPerVertexInputComponents;
        properties.limits.maxTessellationControlPerVertexOutputComponents = vkProperties.limits.maxTessellationControlPerVertexOutputComponents;
        properties.limits.maxTessellationControlPerPatchOutputComponents = vkProperties.limits.maxTessellationControlPerPatchOutputComponents;
        properties.limits.maxTessellationControlTotalOutputComponents = vkProperties.limits.maxTessellationControlTotalOutputComponents;
        properties.limits.maxTessellationEvaluationInputComponents = vkProperties.limits.maxTessellationEvaluationInputComponents;
        properties.limits.maxTessellationEvaluationOutputComponents = vkProperties.limits.maxTessellationEvaluationOutputComponents;
        properties.limits.maxGeometryShaderInvocations = vkProperties.limits.maxGeometryShaderInvocations;

        if (vkProperties.sparseProperties.residencyAlignedMipSize) properties.sparseProperties.insert("residencyAlignedMipSize");
        if (vkProperties.sparseProperties.residencyNonResidentStrict) properties.sparseProperties.insert("residencyNonResidentStrict");
        if (vkProperties.sparseProperties.residencyStandard2DBlockShape) properties.sparseProperties.insert("residencyStandard2DBlockShape");
        if (vkProperties.sparseProperties.residencyStandard2DMultisampleBlockShape) properties.sparseProperties.insert("residencyStandard2DMultisampleBlockShape");
        if (vkProperties.sparseProperties.residencyStandard3DBlockShape) properties.sparseProperties.insert("residencyStandard3DBlockShape");
        return properties;
    }

    std::vector<QueueFamiliyProperties> VulkanPhysicalDevice::GetQueueFamilies() const
    {
        const auto queueFamilyProperties = _physicalDevice.getQueueFamilyProperties();
        std::vector<QueueFamiliyProperties> queueFamilies(queueFamilyProperties.size());
        for (auto i = 0; i < queueFamilyProperties.size(); i++)
        {
            const auto& properties = queueFamilyProperties[i];
            QueueFamiliyProperties queueFamily;
            queueFamily.familyIndex = i;
            queueFamily.queueCount = properties.queueCount;
            queueFamily.queueFlags = static_cast<QueueFamilyFlags>(0);

            if ((properties.queueFlags & vk::QueueFlagBits::eGraphics) == vk::QueueFlagBits::eGraphics) queueFamily.queueFlags |= QueueFamilyFlags::Graphics;
            if ((properties.queueFlags & vk::QueueFlagBits::eCompute) == vk::QueueFlagBits::eCompute) queueFamily.queueFlags |= QueueFamilyFlags::Compute;
            if ((properties.queueFlags & vk::QueueFlagBits::eTransfer) == vk::QueueFlagBits::eTransfer) queueFamily.queueFlags |= QueueFamilyFlags::Transfer;
            if ((properties.queueFlags & vk::QueueFlagBits::eSparseBinding) == vk::QueueFlagBits::eSparseBinding) queueFamily.queueFlags |= QueueFamilyFlags::SparseBinding;
            if ((properties.queueFlags & vk::QueueFlagBits::eProtected) == vk::QueueFlagBits::eProtected) queueFamily.queueFlags |= QueueFamilyFlags::Protected;
            if ((properties.queueFlags & vk::QueueFlagBits::eVideoDecodeKHR) == vk::QueueFlagBits::eVideoDecodeKHR) queueFamily.queueFlags |= QueueFamilyFlags::VideoDecode;
            if ((properties.queueFlags & vk::QueueFlagBits::eVideoEncodeKHR) == vk::QueueFlagBits::eVideoEncodeKHR) queueFamily.queueFlags |= QueueFamilyFlags::VideoEncode;
            if ((properties.queueFlags & vk::QueueFlagBits::eOpticalFlowNV) == vk::QueueFlagBits::eOpticalFlowNV) queueFamily.queueFlags |= QueueFamilyFlags::OpticalFlow;
            if ((properties.queueFlags & vk::QueueFlagBits::eDataGraphARM) == vk::QueueFlagBits::eDataGraphARM) queueFamily.queueFlags |= QueueFamilyFlags::DataGraph;

            queueFamilies[i] = queueFamily;
        }
        return queueFamilies;
    }

    std::vector<PhysicalDeviceExtensions> VulkanPhysicalDevice::GetExtensions() const
    {
        const auto vkExtensions = _physicalDevice.enumerateDeviceExtensionProperties();
        std::vector<PhysicalDeviceExtensions> extensions(vkExtensions.size());
        for (auto i = 0; i < vkExtensions.size(); i++)
        {
            const auto& extension = vkExtensions[i];
            PhysicalDeviceExtensions physicalDeviceExtension;
            physicalDeviceExtension.extensionName = extension.extensionName;
            physicalDeviceExtension.specVersionMajor = VK_VERSION_MAJOR(extension.specVersion);
            physicalDeviceExtension.specVersionMinor = VK_VERSION_MINOR(extension.specVersion);
            physicalDeviceExtension.specVersionPatch = VK_VERSION_PATCH(extension.specVersion);
            extensions[i] = physicalDeviceExtension;
        }
        return extensions;
    }
}
