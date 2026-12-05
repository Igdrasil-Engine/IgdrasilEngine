#pragma once
#include "../Resources/DeviceResource.h"
#include "DescriptorSetLayoutProperties.h"
namespace bifrost
{
    class DescriptorSetLayout : public DeviceResource
    {
        DescriptorSetLayoutProperties _properties;
    protected:
        DescriptorSetLayout(LogicalDevice& device, const DescriptorSetLayoutProperties& properties) : DeviceResource(device), _properties(properties) {}
    public:
        const DescriptorSetLayoutProperties& getProperties() const { return _properties; }
        const DescriptorBinding& GetBinding(uint32_t binding) const;
    };
}
