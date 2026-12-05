#include "DeviceResource.h"
#include <algorithm>
namespace bifrost
{
    DeviceResource::~DeviceResource() { DeviceResource::Release(); }
    void DeviceResource::AddDependency(DeviceResource& resource)
    {
        EnsureAlive(); resource.EnsureAlive();
        if (&resource == this || &resource.getDevice() != &_device)
            throw std::invalid_argument("Dependency must belong to the same device.");
        if (std::find(_dependencies.begin(), _dependencies.end(), &resource) != _dependencies.end()) return;
        resource._dependents.push_back(this);
        try { _dependencies.push_back(&resource); }
        catch (...) { resource._dependents.pop_back(); throw; }
    }
    void DeviceResource::ReleaseDependents()
    {
        while (!_dependents.empty()) _dependents.back()->Release();
    }
    void DeviceResource::Release()
    {
        if (_released) return;
        ReleaseDependents();
        for (auto* dependency : _dependencies)
        {
            auto& dependents = dependency->_dependents;
            dependents.erase(std::remove(dependents.begin(), dependents.end(), this), dependents.end());
        }
        _dependencies.clear();
        _released = true;
    }
}
