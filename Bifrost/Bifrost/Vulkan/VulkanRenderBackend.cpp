#include "VulkanRenderBackend.h"

#include <algorithm>
#include <cstring>
#include <stdexcept>

#include "Window/VulkanWindowData.h"

#include <GLFW/glfw3.h>

#include "../Utils/BifrostLogging.h"

VulkanRenderBackend::VulkanRenderBackend() : RenderBackend(false)
{
}

VulkanRenderBackend::~VulkanRenderBackend()
{
}

std::vector<PhysicalDevice*> VulkanRenderBackend::GetPhysicalDevices() const
{
    return {};
}

std::vector<const char*> getRequiredInstanceExtensions()
{
    uint32_t glfwExtensionCount = 0;
    auto glfwExtensions = glfwGetRequiredInstanceExtensions(&glfwExtensionCount);

    std::vector<char const*> extensions(glfwExtensions, glfwExtensions + glfwExtensionCount);

    return extensions;
}

void VulkanRenderBackend::Initialize(const RenderBackendInitProperties& properties)
{
    try
    {
        vk::ApplicationInfo appInfo{};
        appInfo.pApplicationName = properties.applicationName;
        appInfo.applicationVersion = VK_MAKE_VERSION(
            properties.appVersionMajor,
            properties.appVersionMinor,
            properties.appVersionPatch
        );
        appInfo.pEngineName = BIFROST_ENGINE_NAME;
        appInfo.engineVersion = VK_MAKE_VERSION(
            BIFROST_ENGINE_VERSION_MAJOR,
            BIFROST_ENGINE_VERSION_MINOR,
            BIFROST_ENGINE_VERSION_PATCH
        );
        appInfo.apiVersion = vk::ApiVersion14;

        // Layers 
        std::vector<char const*> requiredLayers;
        if (properties.enableValidationLayers)
        {
            requiredLayers.assign(properties.validationLayers.begin(), properties.validationLayers.end());
        }

        // Check if the required layers are supported by the Vulkan implementation.
        auto layerProperties = _context.enumerateInstanceLayerProperties();
        auto unsupportedLayerIt = std::find_if(
            requiredLayers.begin(),
            requiredLayers.end(),
            [&layerProperties](auto const &requiredLayer) {
                return std::none_of(
                    layerProperties.begin(),
                    layerProperties.end(),
                    [requiredLayer](auto const &layerProperty)
                    {
                        return strcmp(layerProperty.layerName, requiredLayer) == 0;
                    });
        });
        if (unsupportedLayerIt != requiredLayers.end())
        {
            BF_LOG_ERROR(("Required layer not supported: " + std::string(*unsupportedLayerIt)).c_str());
            throw std::runtime_error("Required layer not supported: " + std::string(*unsupportedLayerIt));
        }

        // Extensions
        auto requiredExtensions = getRequiredInstanceExtensions();

        // Check if the required extensions are supported by the Vulkan implementation.
        auto extensionProperties = _context.enumerateInstanceExtensionProperties();
        auto unsupportedPropertyIt =
            std::find_if(
                requiredExtensions.begin(),
                requiredExtensions.end(),
                [&extensionProperties](auto const &requiredExtension) {
                    return std::none_of(
                        extensionProperties.begin(),
                        extensionProperties.end(),
                        [requiredExtension](auto const &extensionProperty)
                        {
                            return strcmp(extensionProperty.extensionName, requiredExtension) == 0;
                        });
        });
        if (unsupportedPropertyIt != requiredExtensions.end())
        {
            BF_LOG_ERROR(("Required extension not supported: " + std::string(*unsupportedPropertyIt)).c_str());
            throw std::runtime_error("Required extension not supported: " + std::string(*unsupportedPropertyIt));
        }

        vk::InstanceCreateInfo createInfo{};
        createInfo.pApplicationInfo = &appInfo;
        createInfo.enabledExtensionCount = requiredExtensions.size();
        createInfo.ppEnabledExtensionNames = requiredExtensions.data();
        createInfo.enabledLayerCount = requiredLayers.size();
        createInfo.ppEnabledLayerNames = requiredLayers.data();
        _instance = vk::raii::Instance(_context, createInfo);
    }
    catch (const vk::SystemError& e)
    {
        BF_LOG_ERROR(("Failed to initialize VulkanRenderBackend: " + std::string(e.what())).c_str());
        throw;
    }
    catch (const std::exception& e)
    {
        BF_LOG_ERROR(("Failed to initialize VulkanRenderBackend: " + std::string(e.what())).c_str());
        throw;
    }
}

void VulkanRenderBackend::Shutdown()
{
    _instance.release();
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
