#define NOMINMAX

// #include <cstdint> // Necessary for uint32_t
#include <limits> // Necessary for std::numeric_limits
#include <algorithm> // Necessary for std::clamp

#include "VulkanSwapChain.h"
#include "../LogicalDevices/VulkanLogicalDevice.h"


namespace bifrost::vulkan
{
    
    const std::vector preferredPresentModes = {
        PresentMode::Mailbox,
        PresentMode::FifoRelaxed,
        PresentMode::Fifo,
        PresentMode::Immediate
    };
    namespace
    {
        vk::PresentModeKHR ConvertPresentMode(PresentMode presentMode)
        {
            switch (presentMode) {
            case PresentMode::Immediate:
                return vk::PresentModeKHR::eImmediate;
            case PresentMode::Mailbox:
                return vk::PresentModeKHR::eMailbox;
            case PresentMode::Fifo:
                return vk::PresentModeKHR::eFifo;
            case PresentMode::FifoRelaxed:
                return vk::PresentModeKHR::eFifoRelaxed;
            case PresentMode::SharedDemandRefresh:
                return vk::PresentModeKHR::eSharedDemandRefresh;
            case PresentMode::SharedContinuousRefresh:
                return vk::PresentModeKHR::eSharedContinuousRefresh;
            case PresentMode::FifoLatestReady:
                return vk::PresentModeKHR::eFifoLatestReady;
            case PresentMode::Undefined:
                break;
                // case vk::PresentModeKHR::eFifoLatestReadyEXT:
                //     break;
            }
            return vk::PresentModeKHR::eFifo;
        }

        vk::Format ConvertFormat(const Format& format)
        {
            switch (format)
            {
            case Format::Undefined:
                return vk::Format::eUndefined;
            case Format::R4G4UnormPack8:
                return vk::Format::eR4G4UnormPack8;
            case Format::R4G4B4A4UnormPack16:
                return vk::Format::eR4G4B4A4UnormPack16;
            case Format::B4G4R4A4UnormPack16:
                return vk::Format::eB4G4R4A4UnormPack16;
            case Format::R5G6B5UnormPack16:
                return vk::Format::eR5G6B5UnormPack16;
            case Format::B5G6R5UnormPack16:
                return vk::Format::eB5G6R5UnormPack16;
            case Format::R5G5B5A1UnormPack16:
                return vk::Format::eR5G5B5A1UnormPack16;
            case Format::B5G5R5A1UnormPack16:
                return vk::Format::eB5G5R5A1UnormPack16;
            case Format::A1R5G5B5UnormPack16:
                return vk::Format::eA1R5G5B5UnormPack16;
            case Format::R8Unorm:
                return vk::Format::eR8Unorm;
            case Format::R8Snorm:
                return vk::Format::eR8Snorm;
            case Format::R8Uscaled:
                return vk::Format::eR8Uscaled;
            case Format::R8Sscaled:
                return vk::Format::eR8Sscaled;
            case Format::R8Uint:
                return vk::Format::eR8Uint;
            case Format::R8Sint:
                return vk::Format::eR8Sint;
            case Format::R8Srgb:
                return vk::Format::eR8Srgb;
            case Format::R8G8Unorm:
                return vk::Format::eR8G8Unorm;
            case Format::R8G8Snorm:
                return vk::Format::eR8G8Snorm;
            case Format::R8G8Uscaled:
                return vk::Format::eR8G8Uscaled;
            case Format::R8G8Sscaled:
                return vk::Format::eR8G8Sscaled;
            case Format::R8G8Uint:
                return vk::Format::eR8G8Uint;
            case Format::R8G8Sint:
                return vk::Format::eR8G8Sint;
            case Format::R8G8Srgb:
                return vk::Format::eR8G8Srgb;
            case Format::R8G8B8Unorm:
                return vk::Format::eR8G8B8Unorm;
            case Format::R8G8B8Snorm:
                return vk::Format::eR8G8B8Snorm;
            case Format::R8G8B8Uscaled:
                return vk::Format::eR8G8B8Uscaled;
            case Format::R8G8B8Sscaled:
                return vk::Format::eR8G8B8Sscaled;
            case Format::R8G8B8Uint:
                return vk::Format::eR8G8B8Uint;
            case Format::R8G8B8Sint:
                return vk::Format::eR8G8B8Sint;
            case Format::R8G8B8Srgb:
                return vk::Format::eR8G8B8Srgb;
            case Format::B8G8R8Unorm:
                return vk::Format::eB8G8R8Unorm;
            case Format::B8G8R8Snorm:
                return vk::Format::eB8G8R8Snorm;
            case Format::B8G8R8Uscaled:
                return vk::Format::eB8G8R8Uscaled;
            case Format::B8G8R8Sscaled:
                return vk::Format::eB8G8R8Sscaled;
            case Format::B8G8R8Uint:
                return vk::Format::eB8G8R8Uint;
            case Format::B8G8R8Sint:
                return vk::Format::eB8G8R8Sint;
            case Format::B8G8R8Srgb:
                return vk::Format::eB8G8R8Srgb;
            case Format::R8G8B8A8Unorm:
                return vk::Format::eR8G8B8A8Unorm;
            case Format::R8G8B8A8Snorm:
                return vk::Format::eR8G8B8A8Snorm;
            case Format::R8G8B8A8Uscaled:
                return vk::Format::eR8G8B8A8Uscaled;
            case Format::R8G8B8A8Sscaled:
                return vk::Format::eR8G8B8A8Sscaled;
            case Format::R8G8B8A8Uint:
                return vk::Format::eR8G8B8A8Uint;
            case Format::R8G8B8A8Sint:
                return vk::Format::eR8G8B8A8Sint;
            case Format::R8G8B8A8Srgb:
                return vk::Format::eR8G8B8A8Srgb;
            case Format::B8G8R8A8Unorm:
                return vk::Format::eB8G8R8A8Unorm;
            case Format::B8G8R8A8Snorm:
                return vk::Format::eB8G8R8A8Snorm;
            case Format::B8G8R8A8Uscaled:
                return vk::Format::eB8G8R8A8Uscaled;
            case Format::B8G8R8A8Sscaled:
                return vk::Format::eB8G8R8A8Sscaled;
            case Format::B8G8R8A8Uint:
                return vk::Format::eB8G8R8A8Uint;
            case Format::B8G8R8A8Sint:
                return vk::Format::eB8G8R8A8Sint;
            case Format::B8G8R8A8Srgb:
                return vk::Format::eB8G8R8A8Srgb;
            case Format::A8B8G8R8UnormPack32:
                return vk::Format::eA8B8G8R8UnormPack32;
            case Format::A8B8G8R8SnormPack32:
                return vk::Format::eA8B8G8R8SnormPack32;
            case Format::A8B8G8R8UscaledPack32:
                return vk::Format::eA8B8G8R8UscaledPack32;
            case Format::A8B8G8R8SscaledPack32:
                return vk::Format::eA8B8G8R8SscaledPack32;
            case Format::A8B8G8R8UintPack32:
                return vk::Format::eA8B8G8R8UintPack32;
            case Format::A8B8G8R8SintPack32:
                return vk::Format::eA8B8G8R8SintPack32;
            case Format::A8B8G8R8SrgbPack32:
                return vk::Format::eA8B8G8R8SrgbPack32;
            case Format::A2R10G10B10UnormPack32:
                return vk::Format::eA2R10G10B10UnormPack32;
            case Format::A2R10G10B10SnormPack32:
                return vk::Format::eA2R10G10B10SnormPack32;
            case Format::A2R10G10B10UscaledPack32:
                return vk::Format::eA2R10G10B10UscaledPack32;
            case Format::A2R10G10B10SscaledPack32:
                return vk::Format::eA2R10G10B10SscaledPack32;
            case Format::A2R10G10B10UintPack32:
                return vk::Format::eA2R10G10B10UintPack32;
            case Format::A2R10G10B10SintPack32:
                return vk::Format::eA2R10G10B10SintPack32;
            case Format::A2B10G10R10UnormPack32:
                return vk::Format::eA2B10G10R10UnormPack32;
            case Format::A2B10G10R10SnormPack32:
                return vk::Format::eA2B10G10R10SnormPack32;
            case Format::A2B10G10R10UscaledPack32:
                return vk::Format::eA2B10G10R10UscaledPack32;
            case Format::A2B10G10R10SscaledPack32:
                return vk::Format::eA2B10G10R10SscaledPack32;
            case Format::A2B10G10R10UintPack32:
                return vk::Format::eA2B10G10R10UintPack32;
            case Format::A2B10G10R10SintPack32:
                return vk::Format::eA2B10G10R10SintPack32;
            case Format::R16Unorm:
                return vk::Format::eR16Unorm;
            case Format::R16Snorm:
                return vk::Format::eR16Snorm;
            case Format::R16Uscaled:
                return vk::Format::eR16Uscaled;
            case Format::R16Sscaled:
                return vk::Format::eR16Sscaled;
            case Format::R16Uint:
                return vk::Format::eR16Uint;
            case Format::R16Sint:
                return vk::Format::eR16Sint;
            case Format::R16Sfloat:
                return vk::Format::eR16Sfloat;
            case Format::R16G16Unorm:
                return vk::Format::eR16G16Unorm;
            case Format::R16G16Snorm:
                return vk::Format::eR16G16Snorm;
            case Format::R16G16Uscaled:
                return vk::Format::eR16G16Uscaled;
            case Format::R16G16Sscaled:
                return vk::Format::eR16G16Sscaled;
            case Format::R16G16Uint:
                return vk::Format::eR16G16Uint;
            case Format::R16G16Sint:
                return vk::Format::eR16G16Sint;
            case Format::R16G16Sfloat:
                return vk::Format::eR16G16Sfloat;
            case Format::R16G16B16Unorm:
                return vk::Format::eR16G16B16Unorm;
            case Format::R16G16B16Snorm:
                return vk::Format::eR16G16B16Snorm;
            case Format::R16G16B16Uscaled:
                return vk::Format::eR16G16B16Uscaled;
            case Format::R16G16B16Sscaled:
                return vk::Format::eR16G16B16Sscaled;
            case Format::R16G16B16Uint:
                return vk::Format::eR16G16B16Uint;
            case Format::R16G16B16Sint:
                return vk::Format::eR16G16B16Sint;
            case Format::R16G16B16Sfloat:
                return vk::Format::eR16G16B16Sfloat;
            case Format::R16G16B16A16Unorm:
                return vk::Format::eR16G16B16A16Unorm;
            case Format::R16G16B16A16Snorm:
                return vk::Format::eR16G16B16A16Snorm;
            case Format::R16G16B16A16Uscaled:
                return vk::Format::eR16G16B16A16Uscaled;
            case Format::R16G16B16A16Sscaled:
                return vk::Format::eR16G16B16A16Sscaled;
            case Format::R16G16B16A16Uint:
                return vk::Format::eR16G16B16A16Uint;
            case Format::R16G16B16A16Sint:
                return vk::Format::eR16G16B16A16Sint;
            case Format::R16G16B16A16Sfloat:
                return vk::Format::eR16G16B16A16Sfloat;
            case Format::R32Uint:
                return vk::Format::eR32Uint;
            case Format::R32Sint:
                return vk::Format::eR32Sint;
            case Format::R32Sfloat:
                return vk::Format::eR32Sfloat;
            case Format::R32G32Uint:
                return vk::Format::eR32G32Uint;
            case Format::R32G32Sint:
                return vk::Format::eR32G32Sint;
            case Format::R32G32Sfloat:
                return vk::Format::eR32G32Sfloat;
            case Format::R32G32B32Uint:
                return vk::Format::eR32G32B32Uint;
            case Format::R32G32B32Sint:
                return vk::Format::eR32G32B32Sint;
            case Format::R32G32B32Sfloat:
                return vk::Format::eR32G32B32Sfloat;
            case Format::R32G32B32A32Uint:
                return vk::Format::eR32G32B32A32Uint;
            case Format::R32G32B32A32Sint:
                return vk::Format::eR32G32B32A32Sint;
            case Format::R32G32B32A32Sfloat:
                return vk::Format::eR32G32B32A32Sfloat;
            case Format::R64Uint:
                return vk::Format::eR64Uint;
            case Format::R64Sint:
                return vk::Format::eR64Sint;
            case Format::R64Sfloat:
                return vk::Format::eR64Sfloat;
            case Format::R64G64Uint:
                return vk::Format::eR64G64Uint;
            case Format::R64G64Sint:
                return vk::Format::eR64G64Sint;
            case Format::R64G64Sfloat:
                return vk::Format::eR64G64Sfloat;
            case Format::R64G64B64Uint:
                return vk::Format::eR64G64B64Uint;
            case Format::R64G64B64Sint:
                return vk::Format::eR64G64B64Sint;
            case Format::R64G64B64Sfloat:
                return vk::Format::eR64G64B64Sfloat;
            case Format::R64G64B64A64Uint:
                return vk::Format::eR64G64B64A64Uint;
            case Format::R64G64B64A64Sint:
                return vk::Format::eR64G64B64A64Sint;
            case Format::R64G64B64A64Sfloat:
                return vk::Format::eR64G64B64A64Sfloat;
            case Format::B10G11R11UfloatPack32:
                return vk::Format::eB10G11R11UfloatPack32;
            case Format::E5B9G9R9UfloatPack32:
                return vk::Format::eE5B9G9R9UfloatPack32;
            case Format::D16Unorm:
                return vk::Format::eD16Unorm;
            case Format::X8D24UnormPack32:
                return vk::Format::eX8D24UnormPack32;
            case Format::D32Sfloat:
                return vk::Format::eD32Sfloat;
            case Format::S8Uint:
                return vk::Format::eS8Uint;
            case Format::D16UnormS8Uint:
                return vk::Format::eD16UnormS8Uint;
            case Format::D24UnormS8Uint:
                return vk::Format::eD24UnormS8Uint;
            case Format::D32SfloatS8Uint:
                return vk::Format::eD32SfloatS8Uint;
            case Format::Bc1RgbUnormBlock:
                return vk::Format::eBc1RgbUnormBlock;
            case Format::Bc1RgbSrgbBlock:
                return vk::Format::eBc1RgbSrgbBlock;
            case Format::Bc1RgbaUnormBlock:
                return vk::Format::eBc1RgbaUnormBlock;
            case Format::Bc1RgbaSrgbBlock:
                return vk::Format::eBc1RgbaSrgbBlock;
            case Format::Bc2UnormBlock:
                return vk::Format::eBc2UnormBlock;
            case Format::Bc2SrgbBlock:
                return vk::Format::eBc2SrgbBlock;
            case Format::Bc3UnormBlock:
                return vk::Format::eBc3UnormBlock;
            case Format::Bc3SrgbBlock:
                return vk::Format::eBc3SrgbBlock;
            case Format::Bc4UnormBlock:
                return vk::Format::eBc4UnormBlock;
            case Format::Bc4SnormBlock:
                return vk::Format::eBc4SnormBlock;
            case Format::Bc5UnormBlock:
                return vk::Format::eBc5UnormBlock;
            case Format::Bc5SnormBlock:
                return vk::Format::eBc5SnormBlock;
            case Format::Bc6HUfloatBlock:
                return vk::Format::eBc6HUfloatBlock;
            case Format::Bc6HSfloatBlock:
                return vk::Format::eBc6HSfloatBlock;
            case Format::Bc7UnormBlock:
                return vk::Format::eBc7UnormBlock;
            case Format::Bc7SrgbBlock:
                return vk::Format::eBc7SrgbBlock;
            case Format::Etc2R8G8B8UnormBlock:
                return vk::Format::eEtc2R8G8B8UnormBlock;
            case Format::Etc2R8G8B8SrgbBlock:
                return vk::Format::eEtc2R8G8B8SrgbBlock;
            case Format::Etc2R8G8B8A1UnormBlock:
                return vk::Format::eEtc2R8G8B8A1UnormBlock;
            case Format::Etc2R8G8B8A1SrgbBlock:
                return vk::Format::eEtc2R8G8B8A1SrgbBlock;
            case Format::Etc2R8G8B8A8UnormBlock:
                return vk::Format::eEtc2R8G8B8A8UnormBlock;
            case Format::Etc2R8G8B8A8SrgbBlock:
                return vk::Format::eEtc2R8G8B8A8SrgbBlock;
            case Format::EacR11UnormBlock:
                return vk::Format::eEacR11UnormBlock;
            case Format::EacR11SnormBlock:
                return vk::Format::eEacR11SnormBlock;
            case Format::EacR11G11UnormBlock:
                return vk::Format::eEacR11G11UnormBlock;
            case Format::EacR11G11SnormBlock:
                return vk::Format::eEacR11G11SnormBlock;
            case Format::Astc4x4UnormBlock:
                return vk::Format::eAstc4x4UnormBlock;
            case Format::Astc4x4SrgbBlock:
                return vk::Format::eAstc4x4SrgbBlock;
            case Format::Astc5x4UnormBlock:
                return vk::Format::eAstc5x4UnormBlock;
            case Format::Astc5x4SrgbBlock:
                return vk::Format::eAstc5x4SrgbBlock;
            case Format::Astc5x5UnormBlock:
                return vk::Format::eAstc5x5UnormBlock;
            case Format::Astc5x5SrgbBlock:
                return vk::Format::eAstc5x5SrgbBlock;
            case Format::Astc6x5UnormBlock:
                return vk::Format::eAstc6x5UnormBlock;
            case Format::Astc6x5SrgbBlock:
                return vk::Format::eAstc6x5SrgbBlock;
            case Format::Astc6x6UnormBlock:
                return vk::Format::eAstc6x6UnormBlock;
            case Format::Astc6x6SrgbBlock:
                return vk::Format::eAstc6x6SrgbBlock;
            case Format::Astc8x5UnormBlock:
                return vk::Format::eAstc8x5UnormBlock;
            case Format::Astc8x5SrgbBlock:
                return vk::Format::eAstc8x5SrgbBlock;
            case Format::Astc8x6UnormBlock:
                return vk::Format::eAstc8x6UnormBlock;
            case Format::Astc8x6SrgbBlock:
                return vk::Format::eAstc8x6SrgbBlock;
            case Format::Astc8x8UnormBlock:
                return vk::Format::eAstc8x8UnormBlock;
            case Format::Astc8x8SrgbBlock:
                return vk::Format::eAstc8x8SrgbBlock;
            case Format::Astc10x5UnormBlock:
                return vk::Format::eAstc10x5UnormBlock;
            case Format::Astc10x5SrgbBlock:
                return vk::Format::eAstc10x5SrgbBlock;
            case Format::Astc10x6UnormBlock:
                return vk::Format::eAstc10x6UnormBlock;
            case Format::Astc10x6SrgbBlock:
                return vk::Format::eAstc10x6SrgbBlock;
            case Format::Astc10x8UnormBlock:
                return vk::Format::eAstc10x8UnormBlock;
            case Format::Astc10x8SrgbBlock:
                return vk::Format::eAstc10x8SrgbBlock;
            case Format::Astc10x10UnormBlock:
                return vk::Format::eAstc10x10UnormBlock;
            case Format::Astc10x10SrgbBlock:
                return vk::Format::eAstc10x10SrgbBlock;
            case Format::Astc12x10UnormBlock:
                return vk::Format::eAstc12x10UnormBlock;
            case Format::Astc12x10SrgbBlock:
                return vk::Format::eAstc12x10SrgbBlock;
            case Format::Astc12x12UnormBlock:
                return vk::Format::eAstc12x12UnormBlock;
            case Format::Astc12x12SrgbBlock:
                return vk::Format::eAstc12x12SrgbBlock;
            case Format::G8B8G8R8422Unorm:
                return vk::Format::eG8B8G8R8422Unorm;
            case Format::B8G8R8G8422Unorm:
                return vk::Format::eB8G8R8G8422Unorm;
            case Format::G8B8R83Plane420Unorm:
                return vk::Format::eG8B8R83Plane420Unorm;
            case Format::G8B8R82Plane420Unorm:
                return vk::Format::eG8B8R82Plane420Unorm;
            case Format::G8B8R83Plane422Unorm:
                return vk::Format::eG8B8R83Plane422Unorm;
            case Format::G8B8R82Plane422Unorm:
                return vk::Format::eG8B8R82Plane422Unorm;
            case Format::G8B8R83Plane444Unorm:
                return vk::Format::eG8B8R83Plane444Unorm;
            case Format::R10X6UnormPack16:
                return vk::Format::eR10X6UnormPack16;
            case Format::R10X6G10X6Unorm2Pack16:
                return vk::Format::eR10X6G10X6Unorm2Pack16;
            case Format::R10X6G10X6B10X6A10X6Unorm4Pack16:
                return vk::Format::eR10X6G10X6B10X6A10X6Unorm4Pack16;
            case Format::G10X6B10X6G10X6R10X6422Unorm4Pack16:
                return vk::Format::eG10X6B10X6G10X6R10X6422Unorm4Pack16;
            case Format::B10X6G10X6R10X6G10X6422Unorm4Pack16:
                return vk::Format::eB10X6G10X6R10X6G10X6422Unorm4Pack16;
            case Format::G10X6B10X6R10X63Plane420Unorm3Pack16:
                return vk::Format::eG10X6B10X6R10X63Plane420Unorm3Pack16;
            case Format::G10X6B10X6R10X62Plane420Unorm3Pack16:
                return vk::Format::eG10X6B10X6R10X62Plane420Unorm3Pack16;
            case Format::G10X6B10X6R10X63Plane422Unorm3Pack16:
                return vk::Format::eG10X6B10X6R10X63Plane422Unorm3Pack16;
            case Format::G10X6B10X6R10X62Plane422Unorm3Pack16:
                return vk::Format::eG10X6B10X6R10X62Plane422Unorm3Pack16;
            case Format::G10X6B10X6R10X63Plane444Unorm3Pack16:
                return vk::Format::eG10X6B10X6R10X63Plane444Unorm3Pack16;
            case Format::R12X4UnormPack16:
                return vk::Format::eR12X4UnormPack16;
            case Format::R12X4G12X4Unorm2Pack16:
                return vk::Format::eR12X4G12X4Unorm2Pack16;
            case Format::R12X4G12X4B12X4A12X4Unorm4Pack16:
                return vk::Format::eR12X4G12X4B12X4A12X4Unorm4Pack16;
            case Format::G12X4B12X4G12X4R12X4422Unorm4Pack16:
                return vk::Format::eG12X4B12X4G12X4R12X4422Unorm4Pack16;
            case Format::B12X4G12X4R12X4G12X4422Unorm4Pack16:
                return vk::Format::eB12X4G12X4R12X4G12X4422Unorm4Pack16;
            case Format::G12X4B12X4R12X43Plane420Unorm3Pack16:
                return vk::Format::eG12X4B12X4R12X43Plane420Unorm3Pack16;
            case Format::G12X4B12X4R12X42Plane420Unorm3Pack16:
                return vk::Format::eG12X4B12X4R12X42Plane420Unorm3Pack16;
            case Format::G12X4B12X4R12X43Plane422Unorm3Pack16:
                return vk::Format::eG12X4B12X4R12X43Plane422Unorm3Pack16;
            case Format::G12X4B12X4R12X42Plane422Unorm3Pack16:
                return vk::Format::eG12X4B12X4R12X42Plane422Unorm3Pack16;
            case Format::G12X4B12X4R12X43Plane444Unorm3Pack16:
                return vk::Format::eG12X4B12X4R12X43Plane444Unorm3Pack16;
            case Format::G16B16G16R16422Unorm:
                return vk::Format::eG16B16G16R16422Unorm;
            case Format::B16G16R16G16422Unorm:
                return vk::Format::eB16G16R16G16422Unorm;
            case Format::G16B16R163Plane420Unorm:
                return vk::Format::eG16B16R163Plane420Unorm;
            case Format::G16B16R162Plane420Unorm:
                return vk::Format::eG16B16R162Plane420Unorm;
            case Format::G16B16R163Plane422Unorm:
                return vk::Format::eG16B16R163Plane422Unorm;
            case Format::G16B16R162Plane422Unorm:
                return vk::Format::eG16B16R162Plane422Unorm;
            case Format::G16B16R163Plane444Unorm:
                return vk::Format::eG16B16R163Plane444Unorm;
            case Format::G8B8R82Plane444Unorm:
                return vk::Format::eG8B8R82Plane444Unorm;
            case Format::G10X6B10X6R10X62Plane444Unorm3Pack16:
                return vk::Format::eG10X6B10X6R10X62Plane444Unorm3Pack16;
            case Format::G12X4B12X4R12X42Plane444Unorm3Pack16:
                return vk::Format::eG12X4B12X4R12X42Plane444Unorm3Pack16;
            case Format::G16B16R162Plane444Unorm:
                return vk::Format::eG16B16R162Plane444Unorm;
            case Format::A4R4G4B4UnormPack16:
                return vk::Format::eA4R4G4B4UnormPack16;
            case Format::A4B4G4R4UnormPack16:
                return vk::Format::eA4B4G4R4UnormPack16;
            case Format::Astc4x4SfloatBlock:
                return vk::Format::eAstc4x4SfloatBlock;
            case Format::Astc5x4SfloatBlock:
                return vk::Format::eAstc5x4SfloatBlock;
            case Format::Astc5x5SfloatBlock:
                return vk::Format::eAstc5x5SfloatBlock;
            case Format::Astc6x5SfloatBlock:
                return vk::Format::eAstc6x5SfloatBlock;
            case Format::Astc6x6SfloatBlock:
                return vk::Format::eAstc6x6SfloatBlock;
            case Format::Astc8x5SfloatBlock:
                return vk::Format::eAstc8x5SfloatBlock;
            case Format::Astc8x6SfloatBlock:
                return vk::Format::eAstc8x6SfloatBlock;
            case Format::Astc8x8SfloatBlock:
                return vk::Format::eAstc8x8SfloatBlock;
            case Format::Astc10x5SfloatBlock:
                return vk::Format::eAstc10x5SfloatBlock;
            case Format::Astc10x6SfloatBlock:
                return vk::Format::eAstc10x6SfloatBlock;
            case Format::Astc10x8SfloatBlock:
                return vk::Format::eAstc10x8SfloatBlock;
            case Format::Astc10x10SfloatBlock:
                return vk::Format::eAstc10x10SfloatBlock;
            case Format::Astc12x10SfloatBlock:
                return vk::Format::eAstc12x10SfloatBlock;
            case Format::Astc12x12SfloatBlock:
                return vk::Format::eAstc12x12SfloatBlock;
            case Format::A1B5G5R5UnormPack16:
                return vk::Format::eA1B5G5R5UnormPack16;
            case Format::A8Unorm:
                return vk::Format::eA8Unorm;
            case Format::Pvrtc12BppUnormBlockIMG:
                return vk::Format::ePvrtc12BppUnormBlockIMG;
            case Format::Pvrtc14BppUnormBlockIMG:
                return vk::Format::ePvrtc14BppUnormBlockIMG;
            case Format::Pvrtc22BppUnormBlockIMG:
                return vk::Format::ePvrtc22BppUnormBlockIMG;
            case Format::Pvrtc24BppUnormBlockIMG:
                return vk::Format::ePvrtc24BppUnormBlockIMG;
            case Format::Pvrtc12BppSrgbBlockIMG:
                return vk::Format::ePvrtc12BppSrgbBlockIMG;
            case Format::Pvrtc14BppSrgbBlockIMG:
                return vk::Format::ePvrtc14BppSrgbBlockIMG;
            case Format::Pvrtc22BppSrgbBlockIMG:
                return vk::Format::ePvrtc22BppSrgbBlockIMG;
            case Format::Pvrtc24BppSrgbBlockIMG:
                return vk::Format::ePvrtc24BppSrgbBlockIMG;
            case Format::Astc3x3x3UnormBlockEXT:
                return vk::Format::eAstc3x3x3UnormBlockEXT;
            case Format::Astc3x3x3SrgbBlockEXT:
                return vk::Format::eAstc3x3x3SrgbBlockEXT;
            case Format::Astc3x3x3SfloatBlockEXT:
                return vk::Format::eAstc3x3x3SfloatBlockEXT;
            case Format::Astc4x3x3UnormBlockEXT:
                return vk::Format::eAstc4x3x3UnormBlockEXT;
            case Format::Astc4x3x3SrgbBlockEXT:
                return vk::Format::eAstc4x3x3SrgbBlockEXT;
            case Format::Astc4x3x3SfloatBlockEXT:
                return vk::Format::eAstc4x3x3SfloatBlockEXT;
            case Format::Astc4x4x3UnormBlockEXT:
                return vk::Format::eAstc4x4x3UnormBlockEXT;
            case Format::Astc4x4x3SrgbBlockEXT:
                return vk::Format::eAstc4x4x3SrgbBlockEXT;
            case Format::Astc4x4x3SfloatBlockEXT:
                return vk::Format::eAstc4x4x3SfloatBlockEXT;
            case Format::Astc4x4x4UnormBlockEXT:
                return vk::Format::eAstc4x4x4UnormBlockEXT;
            case Format::Astc4x4x4SrgbBlockEXT:
                return vk::Format::eAstc4x4x4SrgbBlockEXT;
            case Format::Astc4x4x4SfloatBlockEXT:
                return vk::Format::eAstc4x4x4SfloatBlockEXT;
            case Format::Astc5x4x4UnormBlockEXT:
                return vk::Format::eAstc5x4x4UnormBlockEXT;
            case Format::Astc5x4x4SrgbBlockEXT:
                return vk::Format::eAstc5x4x4SrgbBlockEXT;
            case Format::Astc5x4x4SfloatBlockEXT:
                return vk::Format::eAstc5x4x4SfloatBlockEXT;
            case Format::Astc5x5x4UnormBlockEXT:
                return vk::Format::eAstc5x5x4UnormBlockEXT;
            case Format::Astc5x5x4SrgbBlockEXT:
                return vk::Format::eAstc5x5x4SrgbBlockEXT;
            case Format::Astc5x5x4SfloatBlockEXT:
                return vk::Format::eAstc5x5x4SfloatBlockEXT;
            case Format::Astc5x5x5UnormBlockEXT:
                return vk::Format::eAstc5x5x5UnormBlockEXT;
            case Format::Astc5x5x5SrgbBlockEXT:
                return vk::Format::eAstc5x5x5SrgbBlockEXT;
            case Format::Astc5x5x5SfloatBlockEXT:
                return vk::Format::eAstc5x5x5SfloatBlockEXT;
            case Format::Astc6x5x5UnormBlockEXT:
                return vk::Format::eAstc6x5x5UnormBlockEXT;
            case Format::Astc6x5x5SrgbBlockEXT:
                return vk::Format::eAstc6x5x5SrgbBlockEXT;
            case Format::Astc6x5x5SfloatBlockEXT:
                return vk::Format::eAstc6x5x5SfloatBlockEXT;
            case Format::Astc6x6x5UnormBlockEXT:
                return vk::Format::eAstc6x6x5UnormBlockEXT;
            case Format::Astc6x6x5SrgbBlockEXT:
                return vk::Format::eAstc6x6x5SrgbBlockEXT;
            case Format::Astc6x6x5SfloatBlockEXT:
                return vk::Format::eAstc6x6x5SfloatBlockEXT;
            case Format::Astc6x6x6UnormBlockEXT:
                return vk::Format::eAstc6x6x6UnormBlockEXT;
            case Format::Astc6x6x6SrgbBlockEXT:
                return vk::Format::eAstc6x6x6SrgbBlockEXT;
            case Format::Astc6x6x6SfloatBlockEXT:
                return vk::Format::eAstc6x6x6SfloatBlockEXT;
            case Format::R8BoolARM:
                return vk::Format::eR8BoolARM;
            case Format::R16SfloatFpencodingBfloat16ARM:
                return vk::Format::eR16SfloatFpencodingBfloat16ARM;
            case Format::R8SfloatFpencodingFloat8E4M3ARM:
                return vk::Format::eR8SfloatFpencodingFloat8E4M3ARM;
            case Format::R8SfloatFpencodingFloat8E5M2ARM:
                return vk::Format::eR8SfloatFpencodingFloat8E5M2ARM;
            case Format::R16G16Sfixed5NV:
                return vk::Format::eR16G16Sfixed5NV;
            case Format::R10X6UintPack16ARM:
                return vk::Format::eR10X6UintPack16ARM;
            case Format::R10X6G10X6Uint2Pack16ARM:
                return vk::Format::eR10X6G10X6Uint2Pack16ARM;
            case Format::R10X6G10X6B10X6A10X6Uint4Pack16ARM:
                return vk::Format::eR10X6G10X6B10X6A10X6Uint4Pack16ARM;
            case Format::R12X4UintPack16ARM:
                return vk::Format::eR12X4UintPack16ARM;
            case Format::R12X4G12X4Uint2Pack16ARM:
                return vk::Format::eR12X4G12X4Uint2Pack16ARM;
            case Format::R12X4G12X4B12X4A12X4Uint4Pack16ARM:
                return vk::Format::eR12X4G12X4B12X4A12X4Uint4Pack16ARM;
            case Format::R14X2UintPack16ARM:
                return vk::Format::eR14X2UintPack16ARM;
            case Format::R14X2G14X2Uint2Pack16ARM:
                return vk::Format::eR14X2G14X2Uint2Pack16ARM;
            case Format::R14X2G14X2B14X2A14X2Uint4Pack16ARM:
                return vk::Format::eR14X2G14X2B14X2A14X2Uint4Pack16ARM;
            case Format::R14X2UnormPack16ARM:
                return vk::Format::eR14X2UnormPack16ARM;
            case Format::R14X2G14X2Unorm2Pack16ARM:
                return vk::Format::eR14X2G14X2Unorm2Pack16ARM;
            case Format::R14X2G14X2B14X2A14X2Unorm4Pack16ARM:
                return vk::Format::eR14X2G14X2B14X2A14X2Unorm4Pack16ARM;
            case Format::G14X2B14X2R14X22Plane420Unorm3Pack16ARM:
                return vk::Format::eG14X2B14X2R14X22Plane420Unorm3Pack16ARM;
            case Format::G14X2B14X2R14X22Plane422Unorm3Pack16ARM:
                return vk::Format::eG14X2B14X2R14X22Plane422Unorm3Pack16ARM;
            }
            return vk::Format::eUndefined;
        }

        vk::ColorSpaceKHR ConvertColorSpace(const ColorSpace& colorSpace)
        {
            switch (colorSpace)
            {
            case ColorSpace::SrgbNonlinear:
                return vk::ColorSpaceKHR::eSrgbNonlinear;
            case ColorSpace::DisplayP3NonlinearEXT:
                return vk::ColorSpaceKHR::eDisplayP3NonlinearEXT;
            case ColorSpace::ExtendedSrgbLinearEXT:
                return vk::ColorSpaceKHR::eExtendedSrgbLinearEXT;
            case ColorSpace::DciP3LinearEXT:
                return vk::ColorSpaceKHR::eDciP3LinearEXT;
            case ColorSpace::DciP3NonlinearEXT:
                return vk::ColorSpaceKHR::eDciP3NonlinearEXT;
            case ColorSpace::Bt709LinearEXT:
                return vk::ColorSpaceKHR::eBt709LinearEXT;
            case ColorSpace::Bt709NonlinearEXT:
                return vk::ColorSpaceKHR::eBt709NonlinearEXT;
            case ColorSpace::Bt2020LinearEXT:
                return vk::ColorSpaceKHR::eBt2020LinearEXT;
            case ColorSpace::Hdr10St2084EXT:
                return vk::ColorSpaceKHR::eHdr10St2084EXT;
            case ColorSpace::Hdr10HlgEXT:
                return vk::ColorSpaceKHR::eHdr10HlgEXT;
            case ColorSpace::AdobergbLinearEXT:
                return vk::ColorSpaceKHR::eAdobergbLinearEXT;
            case ColorSpace::AdobergbNonlinearEXT:
                return vk::ColorSpaceKHR::eAdobergbNonlinearEXT;
            case ColorSpace::PassThroughEXT:
                return vk::ColorSpaceKHR::ePassThroughEXT;
            case ColorSpace::ExtendedSrgbNonlinearEXT:
                return vk::ColorSpaceKHR::eExtendedSrgbNonlinearEXT;
            case ColorSpace::DisplayNativeAMD:
                return vk::ColorSpaceKHR::eDisplayNativeAMD;
            case ColorSpace::Unknown:
                break;
            }
            return vk::ColorSpaceKHR::eSrgbNonlinear;
        }

        vk::SurfaceTransformFlagBitsKHR ConvertSurfaceTransform(const SurfaceTransformFlag& transform)
        {
            switch (transform)
            {
            case SurfaceTransformFlag::Identity:
                return vk::SurfaceTransformFlagBitsKHR::eIdentity;
            case SurfaceTransformFlag::Rotate90:
                return vk::SurfaceTransformFlagBitsKHR::eRotate90;
            case SurfaceTransformFlag::Rotate180:
                return vk::SurfaceTransformFlagBitsKHR::eRotate180;
            case SurfaceTransformFlag::Rotate270:
                return vk::SurfaceTransformFlagBitsKHR::eRotate270;
            case SurfaceTransformFlag::HorizontalMirror:
                return vk::SurfaceTransformFlagBitsKHR::eHorizontalMirror;
            case SurfaceTransformFlag::HorizontalMirrorRotate90:
                return vk::SurfaceTransformFlagBitsKHR::eHorizontalMirrorRotate90;
            case SurfaceTransformFlag::HorizontalMirrorRotate180:
                return vk::SurfaceTransformFlagBitsKHR::eHorizontalMirrorRotate180;
            case SurfaceTransformFlag::HorizontalMirrorRotate270:
                return vk::SurfaceTransformFlagBitsKHR::eHorizontalMirrorRotate270;
            case SurfaceTransformFlag::Inherit:
                return vk::SurfaceTransformFlagBitsKHR::eInherit;
            }
            return vk::SurfaceTransformFlagBitsKHR::eIdentity;
        }
    }

    VulkanSwapChain::VulkanSwapChain(const VulkanWindowData* windowData, const LogicalDevice& device) :
    _device(device),
    SwapChain(this),
    Device(this)
    {
        const auto& vkDevice = dynamic_cast<const VulkanLogicalDevice&>(device);
        const auto formats = vkDevice.getParent()->GetSurfaceFormats(windowData);
        const auto capabilities = vkDevice.getParent()->GetSurfaceCapabilities(windowData);
        const auto presentModes = vkDevice.getParent()->GetSurfacePresentModes(windowData);

        const auto formatIt = std::find_if(
                formats.begin(),
                formats.end(),
                [](const SurfaceFormat& format)
                {
                    return format.format == Format::B8G8R8A8Srgb
                    && format.colorSpace == ColorSpace::SrgbNonlinear;
                });
        const auto format = formatIt != formats.end() ? *formatIt : formats[0];

        auto presentMode = PresentMode::Undefined;
        for (auto mode : preferredPresentModes)
            if (std::find(presentModes.begin(), presentModes.end(), mode) != presentModes.end())
            {
                presentMode = mode;
                break;
            }
        if (presentMode == PresentMode::Undefined) presentMode = presentModes[0];
        
        vk::Extent2D extent;
        if (capabilities.currentExtent.width != std::numeric_limits<uint32_t>::max())
        {
            extent.width = capabilities.currentExtent.width;
            extent.height = capabilities.currentExtent.height;
        }
        else
        {
            const Extent2D framebuffer = windowData->getParent()->FramebufferSize;
            extent.width = std::clamp<uint32_t>(
                framebuffer.width,
                capabilities.minImageExtent.width,
                capabilities.maxImageExtent.width);
            extent.height = std::clamp<uint32_t>(
                framebuffer.height,
                capabilities.minImageExtent.height,
                capabilities.maxImageExtent.height);
        }
        
        auto minImageCount = std::max(3u, capabilities.minImageCount);
        if (0 < capabilities.maxImageCount && capabilities.maxImageCount < minImageCount)
            minImageCount = capabilities.maxImageCount;
        
        
        auto swapChainCreateInfo = vk::SwapchainCreateInfoKHR{};
        swapChainCreateInfo.surface = windowData->getSurface();
        swapChainCreateInfo.minImageCount = minImageCount;
        swapChainCreateInfo.imageFormat = ConvertFormat(format.format);
        swapChainCreateInfo.imageColorSpace = ConvertColorSpace(format.colorSpace);
        swapChainCreateInfo.imageExtent = extent;
        swapChainCreateInfo.imageArrayLayers = 1;
        swapChainCreateInfo.imageUsage = vk::ImageUsageFlagBits::eColorAttachment;
        swapChainCreateInfo.imageSharingMode = vk::SharingMode::eExclusive;
        swapChainCreateInfo.preTransform = ConvertSurfaceTransform(capabilities.currentTransform);
        swapChainCreateInfo.presentMode = ConvertPresentMode(presentMode);
        swapChainCreateInfo.clipped = VK_TRUE;
        swapChainCreateInfo.compositeAlpha = vk::CompositeAlphaFlagBitsKHR::eOpaque;
        swapChainCreateInfo.oldSwapchain = nullptr;
        
        _swapChain = vk::raii::SwapchainKHR(vkDevice.Internal, swapChainCreateInfo );
    }

    void VulkanSwapChain::Recreate()
    {
        _device.WaitIdle();
        _swapChain.release();

        // TODO: Implement swap chain recreation
    }

    void VulkanSwapChain::Release()
    {
        SwapChain::Release();
        _swapChain.release();
    }
}
