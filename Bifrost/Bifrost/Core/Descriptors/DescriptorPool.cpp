#include "DescriptorPool.h"
#include "DescriptorSetLayout.h"
#include <map>
#include <algorithm>
namespace bifrost
{
    DescriptorPool::~DescriptorPool() { DescriptorPool::Release(); }
    DescriptorSet& DescriptorPool::Allocate(DescriptorSetLayout& layout)
    {
        EnsureAlive();
        if (layout.getIsReleased() || &layout.getDevice() != &getDevice())
            throw std::invalid_argument("Descriptor layout must be a live resource of this device.");
        uint64_t live = 0;
        std::map<DescriptorType, uint64_t> available, needed;
        for (const auto& size : _properties.sizes) available[size.type] += size.count;
        for (const auto& set : _sets)
        {
            if (set->getIsReleased()) continue;
            ++live;
            for (const auto& binding : set->getLayout()->getProperties().bindings) needed[binding.type] += binding.count;
        }
        if (live >= _properties.maxSets) throw std::out_of_range("Descriptor pool maxSets exhausted.");
        for (const auto& binding : layout.getProperties().bindings) needed[binding.type] += binding.count;
        for (const auto& count : needed)
            if (count.second > available[count.first]) throw std::out_of_range("Descriptor pool type capacity exhausted.");
        auto set = AllocateInternal(layout);
        if (!set) throw std::runtime_error("Backend returned an empty descriptor set.");
        auto& result = *set; _sets.push_back(std::move(set)); return result;
    }
    void DescriptorPool::Free(DescriptorSet& set)
    {
        EnsureAlive();
        const auto it = std::find_if(_sets.begin(), _sets.end(), [&set](const auto& owned) { return owned.get() == &set; });
        if (it == _sets.end()) throw std::invalid_argument("Descriptor set is not owned by this pool.");
        set.Release(); _sets.erase(it);
    }
    void DescriptorPool::Reset()
    {
        EnsureAlive();
        for (auto& set : _sets) set->Release();
        _sets.clear();
        ResetInternal();
    }
    void DescriptorPool::Release()
    {
        if (getIsReleased()) return;
        ReleaseDependents();
        for (auto& set : _sets) set->Release();
        _sets.clear();
        DeviceResource::Release();
    }
}
