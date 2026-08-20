#include "Queue.h"

namespace bifrost
{
    Queue::Queue(const LogicalDevice* logicalDevice, uint32_t familyIndex, uint32_t queueIndex) :
    _familyIndex(familyIndex),
    _queueIndex(queueIndex),
    _logicalDevice(logicalDevice),
    IsReleased(this),
    FamilyIndex(this),
    QueueIndex(this),
    Parent(this)
    {
    }

    Queue::~Queue() = default;

    void Queue::Release()
    {
        _released = true;
    }
}
