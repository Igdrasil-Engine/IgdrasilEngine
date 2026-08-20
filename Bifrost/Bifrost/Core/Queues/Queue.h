#pragma once
#include <cstdint>
#include <vector>
#include <Windows.h>

#include "../../Utils/properties.h"

namespace bifrost
{
    class LogicalDevice;

    enum class QueueCreateFlags : uint32_t
    {
        Protected = 0,
        InternallySynchronized
    };

#if defined(_WIN32) || defined(_WIN64)
    DEFINE_ENUM_FLAG_OPERATORS(QueueCreateFlags)
#endif

    
    struct QueueProperties
    {
        uint32_t familyIndex;
        std::vector<float> queuePriorities;
        QueueCreateFlags queueCreateFlags;
    };
    
    class Queue
    {
    private:
        bool _released = false;
        uint32_t _familyIndex;
        uint32_t _queueIndex;
        const LogicalDevice* _logicalDevice;
    public:
        Queue(const LogicalDevice* logicalDevice, uint32_t familyIndex, uint32_t queueIndex);
        virtual ~Queue();
        virtual void Release();

        GET(Queue, bool, IsReleased, {
            return _released;
        })
        GET(Queue, uint32_t, FamilyIndex, {
            return _familyIndex;
        })
        GET(Queue, uint32_t, QueueIndex, {
            return _queueIndex;
        })
        GET(Queue, const LogicalDevice*, Parent, {
            return _logicalDevice;
        })
    };
}
