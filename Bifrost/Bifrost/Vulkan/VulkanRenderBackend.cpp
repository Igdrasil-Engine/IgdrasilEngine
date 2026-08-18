#include "VulkanRenderBackend.h"

#include <algorithm>
#include <cstring>
#include <stdexcept>

#include "Window/VulkanWindowData.h"

#include <GLFW/glfw3.h>

#include "../Utils/BifrostLogging.h"
#include "PhysicalDevices/VulkanPhysicalDevice.h"

namespace bifrost::vulkan
{
    VulkanRenderBackend::VulkanRenderBackend() : RenderBackend(false)
    {
    }

    static VKAPI_ATTR vk::Bool32 VKAPI_CALL DebugCallback(vk::DebugUtilsMessageSeverityFlagBitsEXT       severity,
                                                          vk::DebugUtilsMessageTypeFlagsEXT              type,
                                                          const vk::DebugUtilsMessengerCallbackDataEXT * pCallbackData,
                                                          void *                                         pUserData)
    {
        switch (severity)
        {
        case vk::DebugUtilsMessageSeverityFlagBitsEXT::eVerbose:
            BF_LOG_DEBUG(pCallbackData->pMessage);
            break;
        case vk::DebugUtilsMessageSeverityFlagBitsEXT::eInfo:
            BF_LOG_INFO(pCallbackData->pMessage);
            break;
        case vk::DebugUtilsMessageSeverityFlagBitsEXT::eWarning:
            BF_LOG_WARNING(pCallbackData->pMessage);
            break;
        case vk::DebugUtilsMessageSeverityFlagBitsEXT::eError:
            BF_LOG_ERROR(pCallbackData->pMessage);
            break;
        }
        // std::cerr << "validation layer: type " << to_string(type) << " msg: " << pCallbackData->pMessage << std::endl;
        return vk::False;
    }

    void VulkanRenderBackend::CreateInstance(const RenderBackendInitProperties& properties)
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
        uint32_t glfwExtensionCount = 0;
        auto glfwExtensions = glfwGetRequiredInstanceExtensions(&glfwExtensionCount);

        std::vector requiredExtensions(glfwExtensions, glfwExtensions + glfwExtensionCount);
        if (properties.enableValidationLayers)
            requiredExtensions.push_back(vk::EXTDebugUtilsExtensionName);
        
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
        _layers = requiredLayers;
        _extensions = requiredExtensions;
    }

    void VulkanRenderBackend::SetupDebugMessenger(const RenderBackendInitProperties& properties)
    {
        if (!properties.enableValidationLayers) return;

    
        vk::DebugUtilsMessageSeverityFlagsEXT severityFlags(0);
        if ((properties.validationSeverity & DebugMessengerSeverity::Debug) == DebugMessengerSeverity::Debug)
            severityFlags |= vk::DebugUtilsMessageSeverityFlagBitsEXT::eVerbose;
        if ((properties.validationSeverity & DebugMessengerSeverity::Info) == DebugMessengerSeverity::Info)
            severityFlags |= vk::DebugUtilsMessageSeverityFlagBitsEXT::eInfo;
        if ((properties.validationSeverity & DebugMessengerSeverity::Warning) == DebugMessengerSeverity::Warning)
            severityFlags |= vk::DebugUtilsMessageSeverityFlagBitsEXT::eWarning;
        if ((properties.validationSeverity & DebugMessengerSeverity::Error) == DebugMessengerSeverity::Error)
            severityFlags |= vk::DebugUtilsMessageSeverityFlagBitsEXT::eError;
    
        vk::DebugUtilsMessageTypeFlagsEXT messageTypeFlags(0);
        if ((properties.validationMessageType & DebugMessengerMessageType::General) == DebugMessengerMessageType::General)
            messageTypeFlags |= vk::DebugUtilsMessageTypeFlagBitsEXT::eGeneral;
        if ((properties.validationMessageType & DebugMessengerMessageType::Performance) == DebugMessengerMessageType::Performance)
            messageTypeFlags |= vk::DebugUtilsMessageTypeFlagBitsEXT::ePerformance;
        if ((properties.validationMessageType & DebugMessengerMessageType::Validation) == DebugMessengerMessageType::Validation)
            messageTypeFlags |= vk::DebugUtilsMessageTypeFlagBitsEXT::eValidation;
        if ((properties.validationMessageType & DebugMessengerMessageType::DeviceAddressBinding) == DebugMessengerMessageType::DeviceAddressBinding)
            messageTypeFlags |= vk::DebugUtilsMessageTypeFlagBitsEXT::eDeviceAddressBinding;
    
        vk::DebugUtilsMessengerCreateInfoEXT debugUtilsMessengerCreateInfoEXT{};
        debugUtilsMessengerCreateInfoEXT.messageSeverity = severityFlags;
        debugUtilsMessengerCreateInfoEXT.messageType = messageTypeFlags;
        debugUtilsMessengerCreateInfoEXT.pfnUserCallback = &DebugCallback;
        _debugMessenger = _instance.createDebugUtilsMessengerEXT( debugUtilsMessengerCreateInfoEXT );
    }

    void VulkanRenderBackend::Initialize(const RenderBackendInitProperties& properties)
    {
        try
        {
            CreateInstance(properties);
            SetupDebugMessenger(properties);
        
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
        for (auto& device : _logicalDevices)
            device.second.Release();
        _logicalDevices.clear();
        _debugMessenger.release();
        _instance.release();
    }

    std::vector<PhysicalDevice> VulkanRenderBackend::GetPhysicalDevices() const
    {
        const auto physicalDevices = _instance.enumeratePhysicalDevices();
        std::vector<PhysicalDevice> devices(physicalDevices.size());
        for (size_t i = 0; i < physicalDevices.size(); i++)
            devices[i] = static_cast<PhysicalDevice>(VulkanPhysicalDevice(this, physicalDevices[i]));
        return devices;
    }

    BackendWindowData* VulkanRenderBackend::InitializeWindow(Window* window) const
    {
        return new VulkanWindowData(window);
    }

    void VulkanRenderBackend::SetPreferredPhysicalDevice(PhysicalDevice device)
    {
        _preferredPhysicalDevice = device;
    }

    LogicalDevice VulkanRenderBackend::CreateLogicalDevice(const LogicalDeviceProperties& properties)
    {
        const auto device = _preferredPhysicalDevice.CreateLogicalDevice(properties);
        _logicalDevices.insert_or_assign(properties.name, device);
        return device;
    }

    LogicalDevice VulkanRenderBackend::GetLogicalDevice(const char* name)
    {
        return _logicalDevices.at(name);
    }

    void VulkanRenderBackend::DestroyLogicalDevice(const char* name)
    {
        auto device = _logicalDevices.at(name);
        device.Release();
        _logicalDevices.erase(name);
    }

    void VulkanRenderBackend::DestroyLogicalDevice(LogicalDevice device)
    {
        DestroyLogicalDevice(device.Name);
    }
}
