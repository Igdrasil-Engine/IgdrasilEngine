#pragma once
#include "../../Bifrost/Core/Commands/CommandPool.h"
#include "TestCommandBuffer.h"

class TestCommandPool final : public bifrost::CommandPool
{
    std::vector<std::string>& _events;
protected:
    std::unique_ptr<bifrost::CommandBuffer> AllocateInternal(bifrost::CommandBufferLevel level) override
    { return std::make_unique<TestCommandBuffer>(*this, level, _events); }
    void ResetInternal(bool) override {}
public:
    TestCommandPool(bifrost::LogicalDevice& device, const bifrost::CommandPoolProperties& properties,
        std::vector<std::string>& events) : CommandPool(device, properties), _events(events) {}
    ~TestCommandPool() override { Release(); }
    void Release() override
    {
        if (getIsReleased()) return;
        CommandPool::Release();
        _events.push_back("command pool released");
    }
};
