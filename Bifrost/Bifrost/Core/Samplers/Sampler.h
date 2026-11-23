#pragma once
#include "../Resources/DeviceResource.h"
#include "SamplerProperties.h"
namespace bifrost
{
    class Sampler : public DeviceResource
    {
        SamplerProperties _properties;
    protected:
        Sampler(LogicalDevice& device, const SamplerProperties& properties) : DeviceResource(device), _properties(properties) {}
    public:
        const SamplerProperties& getProperties() const { return _properties; }
    };
}
