#include "DescriptorSetLayout.h"
namespace bifrost
{
    const DescriptorBinding& DescriptorSetLayout::GetBinding(uint32_t binding) const
    {
        EnsureAlive();
        for (const auto& candidate : _properties.bindings) if (candidate.binding == binding) return candidate;
        throw std::out_of_range("Descriptor binding is absent from the layout.");
    }
}
