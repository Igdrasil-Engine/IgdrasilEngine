#pragma once

#include <cstdint>
#include <vector>

#include "../Utils/properties.h"
#include "LogicalDevices/LogicalDevice.h"
#include "PhysicalDevices/PhysicalDevice.h"
#include "Window/BackendWindowData.h"

class Window;

#define BIFROST_ENGINE_NAME "Bifrost Engine"
#define BIFROST_ENGINE_VERSION_MAJOR 0
#define BIFROST_ENGINE_VERSION_MINOR 1
#define BIFROST_ENGINE_VERSION_PATCH 0

struct RenderBackendInitProperties
{
    const char* applicationName;
    uint32_t appVersionMajor, appVersionMinor, appVersionPatch;
    std::vector<char const*> validationLayers;
    bool enableValidationLayers = false;
};

class RenderBackend
{
private:
    bool _useDefaultBufferSwapchain;
    int _api;

protected:
    explicit RenderBackend(bool useDefaultBufferSwapchain, int api = 0);
    virtual ~RenderBackend() = default;

    virtual std::vector<PhysicalDevice*> GetPhysicalDevices() const = 0;
    
    
public:
    GET(RenderBackend, bool, UseDefaultBufferSwapchain, {
        return _useDefaultBufferSwapchain;
    })
    GET(RenderBackend, int, API, {
        return _api;
    })

    virtual void Initialize(const RenderBackendInitProperties& properties);
    virtual void Shutdown();

    GET(RenderBackend, std::vector<PhysicalDevice*>, PhysicalDevices, {
        return GetPhysicalDevices();
    })

    virtual void SetPreferredPhysicalDevice(PhysicalDevice* device);

    virtual LogicalDevice* CreateLogicalDevice(const char* name);
    virtual LogicalDevice* GetLogicalDevice(const char* name);
    virtual void DestroyLogicalDevice(const char* name);
    virtual void DestroyLogicalDevice(LogicalDevice* device);
    

    virtual BackendWindowData* InitializeWindow(Window* window) const;
};
