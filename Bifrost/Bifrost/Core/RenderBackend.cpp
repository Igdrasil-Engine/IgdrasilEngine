#include "RenderBackend.h"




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
    }


    void RenderBackend::SetPreferredPhysicalDevice(PhysicalDevice device)
    {
        _preferredPhysicalDevice = device;
    }

    LogicalDevice RenderBackend::CreateLogicalDevice(const LogicalDeviceProperties& properties)
    {
        return LogicalDevice(nullptr, properties.name);
    }

    LogicalDevice RenderBackend::GetLogicalDevice(const char* name)
    {
        return LogicalDevice(nullptr, "");
    }

    void RenderBackend::DestroyLogicalDevice(const char* name)
    {
    }

    void RenderBackend::DestroyLogicalDevice(LogicalDevice device)
    {
    }

    BackendWindowData* RenderBackend::InitializeWindow(Window* window) const
    {
        return nullptr;
    }
}
