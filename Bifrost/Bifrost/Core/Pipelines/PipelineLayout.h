#pragma once
#include "../Resources/DeviceResource.h"
#include "PipelineLayoutProperties.h"
#include "PipelineLayoutSignature.h"
namespace bifrost
{
    class PipelineLayout : public DeviceResource
    {
        PipelineLayoutSignature _signature;
    protected:
        PipelineLayout(LogicalDevice& device, const PipelineLayoutProperties& properties);
    public:
        const PipelineLayoutSignature& getSignature() const { return _signature; }
    };
}
