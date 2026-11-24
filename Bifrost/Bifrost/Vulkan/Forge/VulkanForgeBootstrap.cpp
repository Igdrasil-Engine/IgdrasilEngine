#include "../VulkanRenderBackend.h"
#include "../PhysicalDevices/VulkanPhysicalDevice.h"
#include "VulkanForgeBootstrap.h"
#include "../../Utils/BifrostLogging.h"
#include <cstring>
#include <string>
#include <stdexcept>

namespace bifrost::vulkan
{
    std::unique_ptr<bifrost::RenderBackend> CreateForgeBackend(bool validation)
    {
        auto backend = std::make_unique<bifrost::vulkan::VulkanRenderBackend>();
        bifrost::RenderBackendInitProperties properties{};
        properties.applicationName = "Bifrost Forge";
        properties.enableValidationLayers = validation;
        properties.enableSynchronizationValidation = validation;
        properties.validationLayers = {"VK_LAYER_KHRONOS_validation"};
        backend->Initialize(properties);
        return backend;
    }

    bifrost::LogicalDevice& CreateForgeDevice(bifrost::RenderBackend& backend, bifrost::BackendWindowData& window)
    {
        for (auto* candidate : backend.getPhysicalDevices())
        {
            auto& physical = dynamic_cast<bifrost::vulkan::VulkanPhysicalDevice&>(*candidate);
            const auto version = physical.getProperties();
            bifrost::PhysicalDeviceFeatureQuery query{};
            query.includeDefaultFeatures = false;
            query.featureSets = {"Vulkan13"};
            query.requestedFeatureNames = {"dynamicRendering"};
            bool dynamicRendering = false;
            for (const auto* feature : physical.QueryFeatures(query))
                if (std::strcmp(feature, "dynamicRendering") == 0) dynamicRendering = true;
            if (version.apiVersionMajor < 1 || (version.apiVersionMajor == 1 && version.apiVersionMinor < 3) ||
                !physical.HasExtension(VK_KHR_SWAPCHAIN_EXTENSION_NAME) || !dynamicRendering) continue;
            uint32_t graphics = UINT32_MAX, present = UINT32_MAX;
            const auto families = physical.getInternal().getQueueFamilyProperties();
            for (uint32_t i = 0; i < families.size(); ++i)
            {
                if (!families[i].queueCount) continue;
                if (graphics == UINT32_MAX && (families[i].queueFlags & vk::QueueFlagBits::eGraphics)) graphics = i;
                if (present == UINT32_MAX && physical.IsWindowSupported(i, &window)) present = i;
            }
            if (graphics == UINT32_MAX || present == UINT32_MAX) continue;
            bifrost::LogicalDeviceProperties properties{};
            properties.name = "forge";
            properties.enabledExtensions = {VK_KHR_SWAPCHAIN_EXTENSION_NAME};
            properties.enabledFeatures = {"dynamicRendering"};
            properties.queueProperties = {{graphics, {1.0f}, bifrost::QueueCreateFlags::None}};
            if (graphics != present) properties.queueProperties.push_back({present, {1.0f}, bifrost::QueueCreateFlags::None});
            // Prefer explicit presentation fences where device and surface support them.
            const auto instanceHas = [&backend](const char* name)
            {
                for (const auto* extension : backend.getExtensions()) if (std::strcmp(extension, name) == 0) return true;
                return false;
            };
            const char* maintenance = nullptr;
            if (physical.HasExtension(VK_KHR_SWAPCHAIN_MAINTENANCE_1_EXTENSION_NAME) && instanceHas(VK_KHR_SURFACE_MAINTENANCE_1_EXTENSION_NAME))
                maintenance = VK_KHR_SWAPCHAIN_MAINTENANCE_1_EXTENSION_NAME;
            else if (physical.HasExtension(VK_EXT_SWAPCHAIN_MAINTENANCE_1_EXTENSION_NAME) && instanceHas(VK_EXT_SURFACE_MAINTENANCE_1_EXTENSION_NAME))
                maintenance = VK_EXT_SWAPCHAIN_MAINTENANCE_1_EXTENSION_NAME;
            if (maintenance)
            {
                const auto features = physical.getInternal().getFeatures2<vk::PhysicalDeviceFeatures2, vk::PhysicalDeviceSwapchainMaintenance1FeaturesEXT>();
                if (features.get<vk::PhysicalDeviceSwapchainMaintenance1FeaturesEXT>().swapchainMaintenance1)
                {
                    properties.enabledExtensions.push_back(maintenance);
                    properties.enabledFeatures.insert("swapchainMaintenance1");
                }
            }
            backend.SetPreferredPhysicalDevice(candidate);
            const auto deviceProperties = physical.getInternal().getProperties();
            BF_LOG_INFO((std::string("Forge GPU: ") + deviceProperties.deviceName.data()).c_str());
            return backend.CreateLogicalDevice(properties);
        }
        throw std::runtime_error("No Vulkan 1.3 device with dynamic rendering and window presentation is available.");
    }
}
