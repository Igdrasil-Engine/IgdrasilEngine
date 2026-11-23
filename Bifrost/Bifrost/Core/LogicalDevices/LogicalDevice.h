#pragma once

#include "../../Utils/properties.h"
#include "../Queues/Queue.h"
#include <vector>
#include <set>
#include <memory>
#include <string>


namespace bifrost
{
    class PhysicalDevice;
    class SwapChain;

    struct LogicalDeviceProperties
    {
        const char* name;
        std::vector<QueueProperties> queueProperties;
        std::set<const char*> enabledFeatures;
        std::vector<const char*> enabledExtensions;
    };
    
    class LogicalDevice
    {
        friend class SwapChain;
    private:
        std::string _name;
        bool _released = false;
        const PhysicalDevice* _parent;
        std::vector<SwapChain*> _swapChains;
        void RegisterSwapChain(SwapChain* swapChain);
        void UnregisterSwapChain(SwapChain* swapChain);
    protected:
        std::vector<std::unique_ptr<Queue>> _queues;
        
        GET(LogicalDevice, bool, IsReleased, {
            return _released;
        })
    public:
        LogicalDevice(const PhysicalDevice* parent, const char* name);
        LogicalDevice(const LogicalDevice&) = delete;
        LogicalDevice& operator=(const LogicalDevice&) = delete;
        LogicalDevice(LogicalDevice&&) = delete;
        LogicalDevice& operator=(LogicalDevice&&) = delete;
    
        GET(LogicalDevice, const char*, Name, {
            return _name.c_str();
        })

        // Borrowed queue handles remain valid until Release().
        GET(LogicalDevice, std::vector<Queue*>, Queues, {
            std::vector<Queue*> queues;
            for (const auto& queue : _queues)
                queues.push_back(queue.get());
            return queues;
        })

        GET(LogicalDevice, const PhysicalDevice*, Parent, {
            return _parent;
        })
        
        virtual ~LogicalDevice();
        virtual void Release();

        virtual void WaitIdle() const;
    };
}
