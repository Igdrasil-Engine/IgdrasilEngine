#pragma once
#include "../../Bifrost/Core/Queues/Queue.h"
#include <string>

class TestQueue final : public bifrost::Queue
{
    std::vector<std::string>& _events;
public:
    TestQueue(const bifrost::LogicalDevice* parent, std::vector<std::string>& events)
        : Queue(parent, 0, 0), _events(events) {}
    void Release() override
    {
        if (getIsReleased()) return;
        _events.push_back("queue released");
        Queue::Release();
    }
};
