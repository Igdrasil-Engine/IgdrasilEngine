#pragma once
#include <stdexcept>
#include <vector>

namespace bifrost
{
    class LogicalDevice;

    /// Base for resources owned by a logical device. Handles are borrowed.
    class DeviceResource
    {
        LogicalDevice& _device;
        bool _released = false;
        std::vector<DeviceResource*> _dependencies;
        std::vector<DeviceResource*> _dependents;
    protected:
        explicit DeviceResource(LogicalDevice& device) : _device(device) {}
        /// Backend resources register parents; released parents release their dependents first.
        void AddDependency(DeviceResource& resource);
        /// Call before destroying a native parent handle in an override of Release().
        void ReleaseDependents();
        void EnsureAlive() const
        {
            if (_released) throw std::logic_error("Resource has been released.");
        }
    public:
        virtual ~DeviceResource();
        DeviceResource(const DeviceResource&) = delete;
        DeviceResource& operator=(const DeviceResource&) = delete;
        DeviceResource(DeviceResource&&) = delete;
        DeviceResource& operator=(DeviceResource&&) = delete;
        LogicalDevice& getDevice() const { return _device; }
        bool getIsReleased() const { return _released; }
        /// Idempotent; the owning device retains this wrapper until destruction.
        virtual void Release();
    };
}
