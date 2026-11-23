#include "SwapChain.h"

#include "../../LogicalDevices/LogicalDevice.h"

namespace bifrost
{
    SwapChain::SwapChain(LogicalDevice& device) :
    _device(&device),
    Device(this),
    IsReleased(this)
    {
        _device->RegisterSwapChain(this);
    }

    SwapChain::~SwapChain()
    {
        SwapChain::Release();
    }

    void SwapChain::Recreate()
    {
        
    }

    void SwapChain::Release()
    {
        if (_released) return;
        _device->UnregisterSwapChain(this);
        _device = nullptr;
        _released = true;
    }
}
