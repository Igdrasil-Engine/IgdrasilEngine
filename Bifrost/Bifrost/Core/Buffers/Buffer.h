#pragma once
#include "../Memory/MemoryResource.h"
#include "BufferProperties.h"
namespace bifrost
{
    class Buffer : public MemoryResource
    {
        BufferProperties _properties;
    protected:
        Buffer(LogicalDevice& device, const BufferProperties& properties) : MemoryResource(device), _properties(properties) {}
    public:
        const BufferProperties& getProperties() const { return _properties; }
    };
}
