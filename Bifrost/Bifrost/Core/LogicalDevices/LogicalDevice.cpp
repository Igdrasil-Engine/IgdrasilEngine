#include "LogicalDevice.h"

#include "../Window/Backend/SwapChain.h"
#include <algorithm>
#include <stdexcept>

using namespace bifrost;
LogicalDevice::LogicalDevice(const PhysicalDevice* parent, const char* name) :
_name(name != nullptr ? name : ""),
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
    if (_released) return;
    while (!_swapChains.empty())
        _swapChains.back()->Release();
    for (auto& queue : _queues)
        queue->Release();
    _queues.clear();
    _released = true;
}

void LogicalDevice::RegisterSwapChain(SwapChain* swapChain)
{
    if (_released)
        throw std::logic_error("Cannot create a swap chain for a released device.");
    _swapChains.push_back(swapChain);
}

void LogicalDevice::UnregisterSwapChain(SwapChain* swapChain)
{
    _swapChains.erase(std::remove(_swapChains.begin(), _swapChains.end(), swapChain), _swapChains.end());
}

void LogicalDevice::WaitIdle() const
{
    
}
