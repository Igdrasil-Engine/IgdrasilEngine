#pragma once
#include "../../Bifrost/Core/Descriptors/DescriptorSet.h"
#include "../../Bifrost/Core/Descriptors/DescriptorPool.h"
#include <string>
class TestDescriptorSet final : public bifrost::DescriptorSet
{
    std::vector<std::string>& _events;
    uint32_t _updates = 0;
protected:
    void UpdateInternal(const std::vector<bifrost::DescriptorWrite>&) override { ++_updates; }
public:
    TestDescriptorSet(bifrost::DescriptorPool& pool, bifrost::DescriptorSetLayout& layout, std::vector<std::string>& events)
        : DescriptorSet(pool, layout), _events(events) {}
    ~TestDescriptorSet() override { Release(); }
    uint32_t getUpdateCount() const { return _updates; }
    void Release() override
    {
        if (getIsReleased()) return;
        _events.push_back("descriptor set released"); DescriptorSet::Release();
    }
};
