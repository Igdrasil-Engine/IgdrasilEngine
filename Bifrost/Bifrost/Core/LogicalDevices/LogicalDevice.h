#pragma once

#include "../../Utils/properties.h"
#include "../Queues/Queue.h"
#include <vector>
#include <set>


namespace bifrost
{
    class PhysicalDevice;

    struct LogicalDeviceProperties
    {
        const char* name;
        std::vector<QueueProperties> queueProperties;
        std::set<const char*> enabledFeatures;
        std::vector<const char*> enabledExtensions;
    };
    
    class LogicalDevice
    {
    private:
        const char* _name;
        bool _released = false;
        const PhysicalDevice* _parent;
    protected:
        std::vector<Queue> _queues;
        
        GET(LogicalDevice, bool, IsReleased, {
            return _released;
        })
    public:
        LogicalDevice(const PhysicalDevice* parent, const char* name);
    
        GET(LogicalDevice, const char*, Name, {
            return _name;
        })

        GET(LogicalDevice, const std::vector<Queue>&, Queues, {
            return _queues;
        })

        GET(LogicalDevice, const PhysicalDevice*, Parent, {
            return _parent;
        })
        
        virtual ~LogicalDevice();
        virtual void Release();

        virtual void WaitIdle() const;
    };
}
