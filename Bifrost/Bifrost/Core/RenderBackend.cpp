#include "RenderBackend.h"




RenderBackend::RenderBackend(const bool useDefaultBufferSwapchain, const int api) :
    _useDefaultBufferSwapchain(useDefaultBufferSwapchain),
    _api(api),
    UseDefaultBufferSwapchain(this),
    API(this),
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
}

LogicalDevice RenderBackend::CreateLogicalDevice(const char* name)
{
    return nullptr;
}

LogicalDevice RenderBackend::GetLogicalDevice(const char* name)
{
    return nullptr;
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
