#pragma once
#include "../Resources/DeviceResource.h"
#include "DeviceMemory.h"
#include "MemoryRequirements.h"
#include <memory>
namespace bifrost
{
    /// Backend buffer/image with a dedicated allocation; the native resource must be destroyed before Release().
    class MemoryResource : public DeviceResource
    {
    protected:
        std::unique_ptr<DeviceMemory> _memory;
        MemoryRequirements _requirements;
        explicit MemoryResource(LogicalDevice& device) : DeviceResource(device) {}
    public:
        DeviceMemory& getMemory() const
        {
            EnsureAlive();
            if (!_memory) throw std::logic_error("Resource has no allocation.");
            return *_memory;
        }
        const MemoryRequirements& getMemoryRequirements() const { EnsureAlive(); return _requirements; }
        void Release() override { if (getIsReleased()) return; ReleaseDependents(); _memory.reset(); DeviceResource::Release(); }
    };
}
