#pragma once
#include "../Memory/MemoryResource.h"
#include "ImageProperties.h"
#include "ImageAspect.h"
namespace bifrost
{
    class Image : public MemoryResource
    {
        ImageProperties _properties;
        bool _external = false;
    protected:
        Image(LogicalDevice& device, const ImageProperties& properties, bool external = false) : MemoryResource(device), _properties(properties), _external(external) {}
    public:
        const ImageProperties& getProperties() const { return _properties; }
        bool getIsExternal() const { return _external; }
        Extent3D GetMipExtent(uint32_t mipLevel) const;
        ImageAspect GetAspects() const;
    };
}
