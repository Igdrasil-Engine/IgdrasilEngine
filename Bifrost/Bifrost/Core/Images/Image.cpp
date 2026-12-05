#include "Image.h"
#include <algorithm>
#include <stdexcept>
namespace bifrost
{
    Extent3D Image::GetMipExtent(uint32_t mipLevel) const
    {
        EnsureAlive();
        if (mipLevel >= _properties.mipLevels) throw std::out_of_range("Mip level is outside the image.");
        return { (std::max)(1u, _properties.extent.width >> mipLevel),
                 (std::max)(1u, _properties.extent.height >> mipLevel),
                 (std::max)(1u, _properties.extent.depth >> mipLevel) };
    }
    ImageAspect Image::GetAspects() const
    {
        switch (_properties.format)
        {
        case Format::D16Unorm: case Format::X8D24UnormPack32: case Format::D32Sfloat: return ImageAspect::Depth;
        case Format::S8Uint: return ImageAspect::Stencil;
        case Format::D16UnormS8Uint: case Format::D24UnormS8Uint: case Format::D32SfloatS8Uint:
            return ImageAspect::Depth | ImageAspect::Stencil;
        default: return ImageAspect::Color;
        }
    }
}
