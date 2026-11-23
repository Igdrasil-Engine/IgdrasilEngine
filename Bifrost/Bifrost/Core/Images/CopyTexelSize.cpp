#include "CopyTexelSize.h"
#include <stdexcept>
namespace bifrost
{
    uint32_t GetCopyTexelSize(Format format, ImageAspect aspect)
    {
        if (aspect == ImageAspect::Stencil)
        {
            switch(format) {
            case Format::S8Uint: case Format::D16UnormS8Uint: case Format::D24UnormS8Uint: case Format::D32SfloatS8Uint: return 1;
            default: throw std::invalid_argument("Format does not have a stencil aspect.");
            }
        }
        if (aspect == ImageAspect::Depth)
        {
            switch(format) {
            case Format::D16Unorm: case Format::D16UnormS8Uint: return 2;
            case Format::X8D24UnormPack32: case Format::D32Sfloat: case Format::D24UnormS8Uint: case Format::D32SfloatS8Uint: return 4;
            default: throw std::invalid_argument("Format does not have a depth aspect.");
            }
        }
        if (aspect != ImageAspect::Color) throw std::invalid_argument("A copy must select one image aspect.");
        switch(format)
        {
        case Format::R4G4UnormPack8:
        case Format::R8Unorm:
        case Format::R8Snorm:
        case Format::R8Uscaled:
        case Format::R8Sscaled:
        case Format::R8Uint:
        case Format::R8Sint:
        case Format::R8Srgb:
        case Format::A8Unorm:
            return 1;
        case Format::R4G4B4A4UnormPack16:
        case Format::B4G4R4A4UnormPack16:
        case Format::R5G6B5UnormPack16:
        case Format::B5G6R5UnormPack16:
        case Format::R5G5B5A1UnormPack16:
        case Format::B5G5R5A1UnormPack16:
        case Format::A1R5G5B5UnormPack16:
        case Format::R8G8Unorm:
        case Format::R8G8Snorm:
        case Format::R8G8Uscaled:
        case Format::R8G8Sscaled:
        case Format::R8G8Uint:
        case Format::R8G8Sint:
        case Format::R8G8Srgb:
        case Format::R16Unorm:
        case Format::R16Snorm:
        case Format::R16Uscaled:
        case Format::R16Sscaled:
        case Format::R16Uint:
        case Format::R16Sint:
        case Format::R16Sfloat:
        case Format::A4R4G4B4UnormPack16:
        case Format::A4B4G4R4UnormPack16:
        case Format::A1B5G5R5UnormPack16:
            return 2;
        case Format::R8G8B8Unorm:
        case Format::R8G8B8Snorm:
        case Format::R8G8B8Uscaled:
        case Format::R8G8B8Sscaled:
        case Format::R8G8B8Uint:
        case Format::R8G8B8Sint:
        case Format::R8G8B8Srgb:
        case Format::B8G8R8Unorm:
        case Format::B8G8R8Snorm:
        case Format::B8G8R8Uscaled:
        case Format::B8G8R8Sscaled:
        case Format::B8G8R8Uint:
        case Format::B8G8R8Sint:
        case Format::B8G8R8Srgb:
            return 3;
        case Format::R8G8B8A8Unorm:
        case Format::R8G8B8A8Snorm:
        case Format::R8G8B8A8Uscaled:
        case Format::R8G8B8A8Sscaled:
        case Format::R8G8B8A8Uint:
        case Format::R8G8B8A8Sint:
        case Format::R8G8B8A8Srgb:
        case Format::B8G8R8A8Unorm:
        case Format::B8G8R8A8Snorm:
        case Format::B8G8R8A8Uscaled:
        case Format::B8G8R8A8Sscaled:
        case Format::B8G8R8A8Uint:
        case Format::B8G8R8A8Sint:
        case Format::B8G8R8A8Srgb:
        case Format::A8B8G8R8UnormPack32:
        case Format::A8B8G8R8SnormPack32:
        case Format::A8B8G8R8UscaledPack32:
        case Format::A8B8G8R8SscaledPack32:
        case Format::A8B8G8R8UintPack32:
        case Format::A8B8G8R8SintPack32:
        case Format::A8B8G8R8SrgbPack32:
        case Format::A2R10G10B10UnormPack32:
        case Format::A2R10G10B10SnormPack32:
        case Format::A2R10G10B10UscaledPack32:
        case Format::A2R10G10B10SscaledPack32:
        case Format::A2R10G10B10UintPack32:
        case Format::A2R10G10B10SintPack32:
        case Format::A2B10G10R10UnormPack32:
        case Format::A2B10G10R10SnormPack32:
        case Format::A2B10G10R10UscaledPack32:
        case Format::A2B10G10R10SscaledPack32:
        case Format::A2B10G10R10UintPack32:
        case Format::A2B10G10R10SintPack32:
        case Format::R16G16Unorm:
        case Format::R16G16Snorm:
        case Format::R16G16Uscaled:
        case Format::R16G16Sscaled:
        case Format::R16G16Uint:
        case Format::R16G16Sint:
        case Format::R16G16Sfloat:
        case Format::R32Uint:
        case Format::R32Sint:
        case Format::R32Sfloat:
            return 4;
        case Format::R16G16B16Unorm:
        case Format::R16G16B16Snorm:
        case Format::R16G16B16Uscaled:
        case Format::R16G16B16Sscaled:
        case Format::R16G16B16Uint:
        case Format::R16G16B16Sint:
        case Format::R16G16B16Sfloat:
            return 6;
        case Format::R16G16B16A16Unorm:
        case Format::R16G16B16A16Snorm:
        case Format::R16G16B16A16Uscaled:
        case Format::R16G16B16A16Sscaled:
        case Format::R16G16B16A16Uint:
        case Format::R16G16B16A16Sint:
        case Format::R16G16B16A16Sfloat:
        case Format::R32G32Uint:
        case Format::R32G32Sint:
        case Format::R32G32Sfloat:
        case Format::R64Uint:
        case Format::R64Sint:
        case Format::R64Sfloat:
            return 8;
        case Format::R32G32B32Uint:
        case Format::R32G32B32Sint:
        case Format::R32G32B32Sfloat:
            return 12;
        case Format::R32G32B32A32Uint:
        case Format::R32G32B32A32Sint:
        case Format::R32G32B32A32Sfloat:
        case Format::R64G64Uint:
        case Format::R64G64Sint:
        case Format::R64G64Sfloat:
            return 16;
        case Format::R64G64B64Uint:
        case Format::R64G64B64Sint:
        case Format::R64G64B64Sfloat:
            return 24;
        case Format::R64G64B64A64Uint:
        case Format::R64G64B64A64Sint:
        case Format::R64G64B64A64Sfloat:
            return 32;
        default: throw std::invalid_argument("Buffer/image copies currently require a supported uncompressed texel format.");
        }
    }
}
