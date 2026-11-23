#pragma once
#include "../../Bifrost/Core/Descriptors/DescriptorPool.h"
#include "TestDescriptorSet.h"
class TestDescriptorPool final : public bifrost::DescriptorPool
{
    std::vector<std::string>& _events;
protected:
    std::unique_ptr<bifrost::DescriptorSet> AllocateInternal(bifrost::DescriptorSetLayout& layout) override
    { return std::make_unique<TestDescriptorSet>(*this, layout, _events); }
    void ResetInternal() override { _events.push_back("descriptor pool reset"); }
public:
    TestDescriptorPool(bifrost::LogicalDevice& device, const bifrost::DescriptorPoolProperties& p, std::vector<std::string>& events)
        : DescriptorPool(device, p), _events(events) {}
    ~TestDescriptorPool() override { Release(); }
    void Release() override
    {
        if (getIsReleased()) return;
        DescriptorPool::Release(); _events.push_back("descriptor pool released");
    }
};
