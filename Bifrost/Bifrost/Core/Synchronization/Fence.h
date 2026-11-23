#pragma once
#include "../Resources/DeviceResource.h"
#include <cstdint>
#include <limits>

namespace bifrost
{
    /// Device-owned CPU/GPU completion primitive.
    class Fence : public DeviceResource
    {
    protected:
        explicit Fence(LogicalDevice& device) : DeviceResource(device) {}
        virtual bool IsSignaledInternal() const = 0;
        virtual bool WaitInternal(uint64_t timeoutNanoseconds) const = 0;
        virtual void ResetInternal() = 0;
    public:
        bool IsSignaled() const { EnsureAlive(); return IsSignaledInternal(); }
        /// Returns false on timeout. Other backend errors are reported as exceptions.
        bool Wait(uint64_t timeoutNanoseconds = (std::numeric_limits<uint64_t>::max)()) const
        { EnsureAlive(); return WaitInternal(timeoutNanoseconds); }
        /// Reset only after any previous submission using this fence has completed.
        void Reset() { EnsureAlive(); ResetInternal(); }
    };
}
