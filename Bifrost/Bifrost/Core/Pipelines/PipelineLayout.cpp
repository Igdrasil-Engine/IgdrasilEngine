#include "PipelineLayout.h"
#include "../Descriptors/DescriptorSetLayout.h"
#include <algorithm>
namespace bifrost
{
    PipelineLayout::PipelineLayout(LogicalDevice& device, const PipelineLayoutProperties& p) : DeviceResource(device)
    {
        for (auto* layout : p.setLayouts)
        {
            AddDependency(*layout);
            auto bindings = layout->getProperties().bindings;
            std::sort(bindings.begin(), bindings.end(), [](const auto& a, const auto& b) { return a.binding < b.binding; });
            _signature.sets.push_back(std::move(bindings));
        }
        _signature.pushConstants = p.pushConstants;
        std::sort(_signature.pushConstants.begin(), _signature.pushConstants.end(), [](const auto& a, const auto& b) { return a.offset < b.offset; });
    }
}
