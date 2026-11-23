#pragma once
#include "../../../Utils/properties.h"

namespace bifrost
{
    class LogicalDevice;
    class SwapChain
    {
    private:
        bool _released = false;
        LogicalDevice* _device;
    public:
        explicit SwapChain(LogicalDevice& device);
        SwapChain(const SwapChain&) = delete;
        SwapChain& operator=(const SwapChain&) = delete;
        SwapChain(SwapChain&&) = delete;
        SwapChain& operator=(SwapChain&&) = delete;
        virtual ~SwapChain();
        virtual void Recreate();
        virtual void Release();
        // Null after Release(); ownership remains with the backend.
        GET(SwapChain, LogicalDevice*, Device, {
            return _device;
        })
        GET(SwapChain, bool, IsReleased, {
            return _released;
        })
    };
}
