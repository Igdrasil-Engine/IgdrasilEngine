#pragma once
#include "../../Bifrost/Core/Synchronization/Semaphore.h"
#include <string>
#include <vector>

class TestSemaphore final : public bifrost::Semaphore
{
    uint64_t _value;
    std::vector<std::string>& _events;
protected:
    uint64_t GetValueInternal() const override { return _value; }
    bool WaitInternal(uint64_t value, uint64_t) const override { return _value >= value; }
    void SignalInternal(uint64_t value) override { _value = value; }
public:
    TestSemaphore(bifrost::LogicalDevice& device, const bifrost::SemaphoreProperties& properties,
        std::vector<std::string>& events) : Semaphore(device, properties.type), _value(properties.initialValue), _events(events) {}
    ~TestSemaphore() override { Release(); }
    void Release() override
    {
        if (getIsReleased()) return;
        _events.push_back("semaphore released");
        DeviceResource::Release();
    }
};
