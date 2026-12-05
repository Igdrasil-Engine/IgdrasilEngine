#pragma once
#include "../Resources/DeviceResource.h"
#include "ImageViewProperties.h"
namespace bifrost
{
    class ImageView : public DeviceResource
    {
        ImageViewProperties _properties;
    protected:
        ImageView(LogicalDevice& device, const ImageViewProperties& properties);
    public:
        const ImageViewProperties& getProperties() const { return _properties; }
        Image* getImage() const { return getIsReleased() ? nullptr : _properties.image; }
    };
}
