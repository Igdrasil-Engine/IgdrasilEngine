#include "RenderBackend.h"

#include "../Vulkan/Window/VulkanWindowData.h"


RenderBackend::RenderBackend(const bool useDefaultBufferSwapchain, const int api) :
    _useDefaultBufferSwapchain(useDefaultBufferSwapchain),
    _api(api),
    UseDefaultBufferSwapchain(this),
    API(this),
    PhysicalDevices(this)
{
}

void RenderBackend::Initialize(const RenderBackendInitProperties& properties)
{
}

void RenderBackend::Shutdown()
{
}


void RenderBackend::SetPreferredPhysicalDevice(PhysicalDevice* device)
{
}

LogicalDevice* RenderBackend::CreateLogicalDevice(const char* name)
{
    return nullptr;
}

LogicalDevice* RenderBackend::GetLogicalDevice(const char* name)
{
    return nullptr;
}

void RenderBackend::DestroyLogicalDevice(const char* name)
{
}

void RenderBackend::DestroyLogicalDevice(LogicalDevice* device)
{
}

BackendWindowData* RenderBackend::InitializeWindow(Window* window) const
{
    auto windowData = new VulkanWindowData();
    return windowData;
}
