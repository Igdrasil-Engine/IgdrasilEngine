#pragma once
#include <cstdint>
#include <vector>
#include <Windows.h>

namespace bifrost
{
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
    public:
        virtual ~Queue();
        virtual void Release();
    };
}
