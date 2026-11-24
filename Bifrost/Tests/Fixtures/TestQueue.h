#pragma once
#include "../../Bifrost/Core/Queues/Queue.h"
#include <string>
#include "TestFence.h"

class TestQueue final : public bifrost::Queue
{
    std::vector<std::string>& _events;
    uint32_t _submissionCount = 0;
    bool _failNextSubmit = false;
    bool _deferCompletion = false;
    std::vector<TestFence*> _submissionFences;
    std::vector<bifrost::Semaphore*> _signals;
protected:
    void SubmitInternal(const bifrost::QueueSubmitInfo& info, bifrost::Fence* fence) override
    {
        if (_failNextSubmit) { _failNextSubmit = false; throw std::runtime_error("Injected submission failure."); }
        ++_submissionCount;
        for (const auto& signal : info.signalSemaphores) _signals.push_back(signal.semaphore);
        auto* completion = dynamic_cast<TestFence*>(fence);
        _submissionFences.push_back(completion);
        if (completion && !_deferCompletion) completion->Complete();
    }
public:
    uint32_t getSubmissionCount() const { return _submissionCount; }
    void FailNextSubmit() { _failNextSubmit = true; }
    void DeferCompletion() { _deferCompletion = true; }
    void CompleteSubmission(size_t index) { _submissionFences.at(index)->Complete(); }
    bool IsSubmissionComplete(size_t index) const { return _submissionFences.at(index)->IsSignaled(); }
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
