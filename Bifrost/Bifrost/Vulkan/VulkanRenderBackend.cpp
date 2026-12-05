#include "VulkanRenderBackend.h"

#include <algorithm>
#include <stdexcept>
#include <cstring>

#include "Window/VulkanWindowData.h"

#include <GLFW/glfw3.h>

#include "../Utils/BifrostLogging.h"
#include "PhysicalDevices/VulkanPhysicalDevice.h"

namespace bifrost::vulkan
{
    VulkanRenderBackend::VulkanRenderBackend() :
    RenderBackend(false),
    Context(this),
    Instance(this)
    {
    }

    VulkanRenderBackend::~VulkanRenderBackend()
    {
        Shutdown();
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
        appInfo.apiVersion = (std::min)(_context.enumerateInstanceVersion(), vk::ApiVersion14);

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
        if (!glfwInit()) throw std::runtime_error("GLFW initialization failed before surface extension discovery.");
        auto glfwExtensions = glfwGetRequiredInstanceExtensions(&glfwExtensionCount);
        if (!glfwExtensions || !glfwExtensionCount) throw std::runtime_error("GLFW did not report required Vulkan surface extensions.");

        std::vector requiredExtensions(glfwExtensions, glfwExtensions + glfwExtensionCount);
        if (properties.enableValidationLayers)
            requiredExtensions.push_back(vk::EXTDebugUtilsExtensionName);
        
        // Check if the required extensions are supported by the Vulkan implementation.
        auto extensionProperties = _context.enumerateInstanceExtensionProperties();
        vk::ValidationFeatureEnableEXT synchronization = vk::ValidationFeatureEnableEXT::eSynchronizationValidation;
        vk::ValidationFeaturesEXT validation{};
        if (properties.enableValidationLayers && properties.enableSynchronizationValidation)
        {
            bool supported = false;
            for (const auto* layer : requiredLayers)
            {
                const std::string name(layer);
                for (const auto& extension : _context.enumerateInstanceExtensionProperties(name))
                    if (std::strcmp(extension.extensionName, VK_EXT_VALIDATION_FEATURES_EXTENSION_NAME) == 0) supported = true;
            }
            if (!supported) throw std::logic_error("Requested synchronization validation is not available.");
            requiredExtensions.push_back(VK_EXT_VALIDATION_FEATURES_EXTENSION_NAME);
            // Layer-provided extensions are valid instance extensions too.
            vk::ExtensionProperties featureExtension{}; std::memcpy(featureExtension.extensionName.data(), VK_EXT_VALIDATION_FEATURES_EXTENSION_NAME, sizeof(VK_EXT_VALIDATION_FEATURES_EXTENSION_NAME));
            extensionProperties.push_back(featureExtension);
            validation.enabledValidationFeatureCount = 1; validation.pEnabledValidationFeatures = &synchronization;
        }
        auto available = [&extensionProperties](const char* name)
        {
            return std::any_of(extensionProperties.begin(), extensionProperties.end(), [name](const auto& extension)
                { return std::strcmp(extension.extensionName, name) == 0; });
        };
        if (available(VK_KHR_GET_SURFACE_CAPABILITIES_2_EXTENSION_NAME))
        {
            requiredExtensions.push_back(VK_KHR_GET_SURFACE_CAPABILITIES_2_EXTENSION_NAME);
            if (available(VK_EXT_SURFACE_MAINTENANCE_1_EXTENSION_NAME)) requiredExtensions.push_back(VK_EXT_SURFACE_MAINTENANCE_1_EXTENSION_NAME);
            if (available(VK_KHR_SURFACE_MAINTENANCE_1_EXTENSION_NAME)) requiredExtensions.push_back(VK_KHR_SURFACE_MAINTENANCE_1_EXTENSION_NAME);
        }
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
        if (validation.enabledValidationFeatureCount) createInfo.pNext = &validation;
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
        Shutdown();
        try
        {
            CreateInstance(properties);
            SetupDebugMessenger(properties);
            for (const auto& device : _instance.enumeratePhysicalDevices())
                _physicalDevices.push_back(std::make_unique<VulkanPhysicalDevice>(this, device));
        
        }
        catch (const vk::SystemError& e)
        {
            BF_LOG_ERROR(("Failed to initialize VulkanRenderBackend: " + std::string(e.what())).c_str());
            Shutdown();
            throw;
        }
        catch (const std::exception& e)
        {
            BF_LOG_ERROR(("Failed to initialize VulkanRenderBackend: " + std::string(e.what())).c_str());
            Shutdown();
            throw;
        }
    }

    void VulkanRenderBackend::Shutdown()
    {
        RenderBackend::Shutdown();
        _debugMessenger.clear();
        _instance.clear();
    }

    BackendWindowData* VulkanRenderBackend::InitializeWindow(Window* window) const
    {
        return new VulkanWindowData(window);
    }

}
