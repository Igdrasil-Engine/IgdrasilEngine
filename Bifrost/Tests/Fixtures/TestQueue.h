#pragma once
#include "../../Bifrost/Core/Queues/Queue.h"
#include <string>
#include "TestFence.h"

class TestQueue final : public bifrost::Queue
{
    std::vector<std::string>& _events;
    uint32_t _submissionCount = 0;
    bool _failNextSubmit = false;
    std::vector<bifrost::Semaphore*> _signals;
protected:
    void SubmitInternal(const bifrost::QueueSubmitInfo& info, bifrost::Fence* fence) override
    {
        if (_failNextSubmit) { _failNextSubmit = false; throw std::runtime_error("Injected submission failure."); }
        ++_submissionCount;
        for (const auto& signal : info.signalSemaphores) _signals.push_back(signal.semaphore);
        if (fence != nullptr) dynamic_cast<TestFence&>(*fence).Complete();
    }
public:
    uint32_t getSubmissionCount() const { return _submissionCount; }
    void FailNextSubmit() { _failNextSubmit = true; }
    const std::vector<bifrost::Semaphore*>& getSignals() const { return _signals; }
    void WaitIdle() const override {}
    TestQueue(const bifrost::LogicalDevice* parent, std::vector<std::string>& events, uint32_t family = 0)
        : Queue(parent, family, 0), _events(events) {}
    void Release() override
    {
        if (getIsReleased()) return;
        _events.push_back("queue released");
        Queue::Release();
    }
};
