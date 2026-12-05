#pragma once
#include "../Resources/DeviceResource.h"
#include "BufferViewProperties.h"
namespace bifrost
{
    class BufferView : public DeviceResource
    {
        BufferViewProperties _properties;
    protected:
        BufferView(LogicalDevice& device, const BufferViewProperties& properties);
    public:
        const BufferViewProperties& getProperties() const { return _properties; }
        Buffer* getBuffer() const { return getIsReleased() ? nullptr : _properties.buffer; }
    };
}
