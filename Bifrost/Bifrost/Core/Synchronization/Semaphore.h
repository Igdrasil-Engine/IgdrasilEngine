#pragma once
#include "../Resources/DeviceResource.h"
#include "SemaphoreProperties.h"
#include <limits>

namespace bifrost
{
    /// Device-owned binary or timeline GPU synchronization primitive.
    class Semaphore : public DeviceResource
    {
        SemaphoreType _type;
        void EnsureTimeline() const
        {
            EnsureAlive();
            if (_type != SemaphoreType::Timeline)
                throw std::logic_error("Host operations require a timeline semaphore.");
        }
    protected:
        Semaphore(LogicalDevice& device, SemaphoreType type) : DeviceResource(device), _type(type) {}
        virtual uint64_t GetValueInternal() const = 0;
        virtual bool WaitInternal(uint64_t value, uint64_t timeoutNanoseconds) const = 0;
        virtual void SignalInternal(uint64_t value) = 0;
    public:
        SemaphoreType getType() const { return _type; }
        uint64_t GetValue() const { EnsureTimeline(); return GetValueInternal(); }
        bool Wait(uint64_t value, uint64_t timeoutNanoseconds = (std::numeric_limits<uint64_t>::max)()) const
        { EnsureTimeline(); return WaitInternal(value, timeoutNanoseconds); }
        /// Timeline value must increase; callers must serialize host and queue signals.
        void Signal(uint64_t value)
        {
            EnsureTimeline();
            if (value <= GetValueInternal()) throw std::invalid_argument("Timeline signal value must increase.");
            SignalInternal(value);
        }
    };
}
