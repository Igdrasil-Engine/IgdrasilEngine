#include "RenderBackend.h"




#include <algorithm>
#include <stdexcept>

namespace bifrost
{
    RenderBackend::RenderBackend(const bool useDefaultBufferSwapchain, const int api) :
    _useDefaultBufferSwapchain(useDefaultBufferSwapchain),
    _api(api),
    UseDefaultBufferSwapchain(this),
    API(this),
    Layers(this),
    Extensions(this),
    PhysicalDevices(this)
    {
    }

    RenderBackend::~RenderBackend()
    {
        RenderBackend::Shutdown();
    }

    void RenderBackend::Initialize(const RenderBackendInitProperties& properties)
    {
    }

    void RenderBackend::Shutdown()
    {
        while (!_windows.empty())
            _windows.back()->Close();
        for (auto& entry : _logicalDevices)
            entry.second->Release();
        _logicalDevices.clear();
        _preferredPhysicalDevice = nullptr;
        _physicalDevices.clear();
    }


    std::vector<PhysicalDevice*> RenderBackend::GetPhysicalDevices() const
    {
        std::vector<PhysicalDevice*> devices;
        for (const auto& device : _physicalDevices)
            devices.push_back(device.get());
        return devices;
    }

    void RenderBackend::SetPreferredPhysicalDevice(PhysicalDevice* device)
    {
        if (device == nullptr || std::none_of(_physicalDevices.begin(), _physicalDevices.end(),
            [device](const auto& owned) { return owned.get() == device; }))
            throw std::invalid_argument("Physical device does not belong to this backend.");
        _preferredPhysicalDevice = device;
    }

    LogicalDevice& RenderBackend::CreateLogicalDevice(const LogicalDeviceProperties& properties)
    {
        if (_preferredPhysicalDevice == nullptr)
            throw std::logic_error("Select a physical device before creating a logical device.");
        if (properties.name == nullptr || properties.name[0] == '\0')
            throw std::invalid_argument("Logical device name must not be empty.");
        if (_logicalDevices.count(properties.name) != 0)
            throw std::invalid_argument("Logical device name is already in use.");
        auto device = _preferredPhysicalDevice->CreateLogicalDevice(properties);
        if (!device)
            throw std::runtime_error("Physical device returned an empty logical device.");
        auto& result = *device;
        _logicalDevices.emplace(properties.name, std::move(device));
        return result;
    }

    LogicalDevice& RenderBackend::GetLogicalDevice(const char* name)
    {
        if (name == nullptr)
            throw std::invalid_argument("Logical device name must not be null.");
        return *_logicalDevices.at(name);
    }

    void RenderBackend::DestroyLogicalDevice(const char* name)
    {
        auto& device = GetLogicalDevice(name);
        device.Release();
        _logicalDevices.erase(name);
    }

    void RenderBackend::DestroyLogicalDevice(LogicalDevice& device)
    {
        const auto it = std::find_if(_logicalDevices.begin(), _logicalDevices.end(),
            [&device](const auto& entry) { return entry.second.get() == &device; });
        if (it == _logicalDevices.end())
            throw std::invalid_argument("Logical device does not belong to this backend.");
        device.Release();
        _logicalDevices.erase(it);
    }

    void RenderBackend::RegisterWindow(BackendWindowData* window) const
    {
        _windows.push_back(window);
    }

    void RenderBackend::UnregisterWindow(BackendWindowData* window) const
    {
        _windows.erase(std::remove(_windows.begin(), _windows.end(), window), _windows.end());
    }

    BackendWindowData* RenderBackend::InitializeWindow(Window* window) const
    {
        return nullptr;
    }
}
