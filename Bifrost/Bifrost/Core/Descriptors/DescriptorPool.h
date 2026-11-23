#pragma once
#include "../Resources/DeviceResource.h"
#include "DescriptorPoolProperties.h"
#include "DescriptorSet.h"
#include <memory>
namespace bifrost
{
    class DescriptorPool : public DeviceResource
    {
        DescriptorPoolProperties _properties;
        std::vector<std::unique_ptr<DescriptorSet>> _sets;
    protected:
        DescriptorPool(LogicalDevice& device, const DescriptorPoolProperties& properties) : DeviceResource(device), _properties(properties) {}
        virtual std::unique_ptr<DescriptorSet> AllocateInternal(DescriptorSetLayout& layout) = 0;
        virtual void ResetInternal() = 0;
    public:
        ~DescriptorPool() override;
        const DescriptorPoolProperties& getProperties() const { return _properties; }
        /// Borrowed set valid until Free(), Reset(), pool/device Release(), or destruction.
        DescriptorSet& Allocate(DescriptorSetLayout& layout);
        void Free(DescriptorSet& set);
        void Reset();
        void Release() override;
    };
}
