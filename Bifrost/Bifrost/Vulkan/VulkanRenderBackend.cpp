#include "VulkanRenderBackend.h"

#include  <algorithm>

#include "Window/VulkanWindowData.h"
#include <GLFW/glfw3.h>

#include  "../Utils/BifrostLogging.h"


VulkanRenderBackend::VulkanRenderBackend() : RenderBackend(false)
{
    
}

VulkanRenderBackend::~VulkanRenderBackend()
{
    
}

std::vector<PhysicalDevice*> VulkanRenderBackend::GetPhysicalDevices() const
{
    return std::vector<PhysicalDevice*>();
}

void VulkanRenderBackend::Initialize(const RenderBackendInitProperties& properties)
{
    constexpr vk::ApplicationInfo appInfo{
        .pApplicationName   = properties.applicationName,
        .applicationVersion = VK_MAKE_VERSION(
            properties.appVersionMajor,
            properties.appVersionMinor,
            properties.appVersionPatch),
        .pEngineName        = BIFROST_ENGINE_NAME,
        .engineVersion      = VK_MAKE_VERSION(
            BIFROST_ENGINE_VERSION_MAJOR,
            BIFROST_ENGINE_VERSION_MINOR,
            BIFROST_ENGINE_VERSION_PATCH
        ),
        .apiVersion         = vk::ApiVersion14};

    uint32_t glfwExtensionCount = 0;
    auto glfwExtensions = glfwGetRequiredInstanceExtensions(&glfwExtensionCount);
    auto extensionProperties = _context.enumerateInstanceExtensionProperties();
    for (uint32_t i = 0; i < glfwExtensionCount; ++i)
    {
        if (std::ranges::none_of(extensionProperties,
                                 [glfwExtension = glfwExtensions[i]](auto const& extensionProperty)
                                 { return strcmp(extensionProperty.extensionName, glfwExtension) == 0; }))
        {
            BF_LOG_ERROR("VulkanRenderBackend", "Required GLFW extension not supported: {}", glfwExtensions[i]);
            throw std::runtime_error("Required GLFW extension not supported: " + std::string(glfwExtensions[i]));
        }
    }
    vk::InstanceCreateInfo createInfo{
        .pApplicationInfo = &appInfo,
        .enabledExtensionCount = glfwExtensionCount,
        .ppEnabledExtensionNames = glfwExtensions
    };
    _instance = new vk::raii::Instance(_context, createInfo);
}

void VulkanRenderBackend::Shutdown()
{
    delete _instance;
    _instance = nullptr;
}

BackendWindowData* VulkanRenderBackend::InitializeWindow(Window* window) const
{
    return new VulkanWindowData();
}

void VulkanRenderBackend::SetPreferredPhysicalDevice(PhysicalDevice* device)
{
    RenderBackend::SetPreferredPhysicalDevice(device);
}

LogicalDevice* VulkanRenderBackend::CreateLogicalDevice(const char* name)
{
    return RenderBackend::CreateLogicalDevice(name);
}

LogicalDevice* VulkanRenderBackend::GetLogicalDevice(const char* name)
{
    return RenderBackend::GetLogicalDevice(name);
}

void VulkanRenderBackend::DestroyLogicalDevice(const char* name)
{
    RenderBackend::DestroyLogicalDevice(name);
}

void VulkanRenderBackend::DestroyLogicalDevice(LogicalDevice* device)
{
    RenderBackend::DestroyLogicalDevice(device);
}
