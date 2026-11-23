#pragma once
#include <cstdint>
#include <vector>
#include <Windows.h>

#include "../../Utils/properties.h"
#include "QueueSubmitInfo.h"

namespace bifrost
{
    class LogicalDevice;
    class Fence;

    enum class QueueCreateFlags : uint32_t
    {
        None = 0,
        Protected = 1,
        InternallySynchronized = 2
    };

#if defined(_WIN32) || defined(_WIN64)
    DEFINE_ENUM_FLAG_OPERATORS(QueueCreateFlags)
#endif

    
    struct QueueProperties
    {
        uint32_t familyIndex;
        std::vector<float> queuePriorities;
        QueueCreateFlags queueCreateFlags = QueueCreateFlags::None;
    };
    
    class Queue
    {
    private:
        bool _released = false;
        uint32_t _familyIndex;
        uint32_t _queueIndex;
        const LogicalDevice* _logicalDevice;
    protected:
        virtual void SubmitInternal(const QueueSubmitInfo& info, Fence* fence);
    public:
        Queue(const LogicalDevice* logicalDevice, uint32_t familyIndex, uint32_t queueIndex);
        virtual ~Queue();
        Queue(const Queue&) = delete;
        Queue& operator=(const Queue&) = delete;
        Queue(Queue&&) = delete;
        Queue& operator=(Queue&&) = delete;
        virtual void Release();
        /// Submit executable primary buffers. The caller tracks GPU completion and serializes queue access.
        void Submit(const QueueSubmitInfo& info, Fence* fence = nullptr);
        virtual void WaitIdle() const;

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
