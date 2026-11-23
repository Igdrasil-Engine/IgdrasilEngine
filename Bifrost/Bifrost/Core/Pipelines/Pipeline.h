#pragma once
#include "../Resources/DeviceResource.h"
#include "PipelineLayout.h"
#include "PipelineBindPoint.h"
namespace bifrost
{
    class Pipeline : public DeviceResource
    {
        PipelineLayout* _layout;
        PipelineBindPoint _bindPoint;
    protected:
        Pipeline(LogicalDevice& device, PipelineLayout& layout, PipelineBindPoint bindPoint)
            : DeviceResource(device), _layout(&layout), _bindPoint(bindPoint) { AddDependency(layout); }
    public:
        PipelineLayout* getLayout() const { return getIsReleased() ? nullptr : _layout; }
        PipelineBindPoint getBindPoint() const { return _bindPoint; }
    };
}
