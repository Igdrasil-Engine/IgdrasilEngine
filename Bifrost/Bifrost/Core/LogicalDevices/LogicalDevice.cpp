#include "LogicalDevice.h"

using namespace bifrost;
LogicalDevice::LogicalDevice(const PhysicalDevice* parent, const char* name) :
_name(name),
_parent(parent),
IsReleased(this),
Name(this),
Queues(this),
Parent(this)
{
}

LogicalDevice::~LogicalDevice()
{
    LogicalDevice::Release();   
}

void LogicalDevice::Release()
{
    for (auto& queue : _queues)
        queue.Release();
    _released = true;
}

void LogicalDevice::WaitIdle() const
{
    
}
