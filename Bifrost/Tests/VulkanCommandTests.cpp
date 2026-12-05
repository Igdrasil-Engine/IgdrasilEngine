#include "../Bifrost/Vulkan/PhysicalDevices/VulkanPhysicalDevice.h"
#include "../Bifrost/Core/Commands/CommandPool.h"
#include "../Bifrost/Core/Synchronization/Fence.h"
#include "../Bifrost/Core/Synchronization/Semaphore.h"
#include <atomic>
#include <cstring>
#include <iostream>
#include <stdexcept>
#include <string>

using namespace bifrost;
void Check(bool condition, const char* message);
void RunVulkanResourceTests(LogicalDevice& device, Queue& queue);
void RunVulkanDescriptorTests(LogicalDevice& device, Queue& queue);
void RunVulkanPipelineTests(LogicalDevice& device, Queue& queue);

namespace
{
    std::atomic<uint32_t> validationErrors{0};

    VKAPI_ATTR VkBool32 VKAPI_CALL OnValidation(VkDebugUtilsMessageSeverityFlagBitsEXT severity,
        VkDebugUtilsMessageTypeFlagsEXT, const VkDebugUtilsMessengerCallbackDataEXT* message, void*)
    {
        if (severity & VK_DEBUG_UTILS_MESSAGE_SEVERITY_ERROR_BIT_EXT)
        {
            ++validationErrors;
            std::cerr << message->pMessage << '\n';
        }
        return VK_FALSE;
    }
}

void RunVulkanCommandTests()
{
    validationErrors = 0;
    vk::raii::Context context;
    bool validation = false;
    for (const auto& layer : context.enumerateInstanceLayerProperties())
        if (std::strcmp(layer.layerName, "VK_LAYER_KHRONOS_validation") == 0) validation = true;
    const char* layer = "VK_LAYER_KHRONOS_validation";
    std::vector<const char*> extensions{VK_EXT_DEBUG_UTILS_EXTENSION_NAME};
    bool synchronizationValidation = false;
    const std::string layerName(layer);
    if (validation)
        for (const auto& extension : context.enumerateInstanceExtensionProperties(layerName))
            if (std::strcmp(extension.extensionName, VK_EXT_VALIDATION_FEATURES_EXTENSION_NAME) == 0)
                synchronizationValidation = true;
    vk::ValidationFeatureEnableEXT enabledFeature = vk::ValidationFeatureEnableEXT::eSynchronizationValidation;
    vk::ValidationFeaturesEXT validationFeatures{};
    validationFeatures.enabledValidationFeatureCount = 1;
    validationFeatures.pEnabledValidationFeatures = &enabledFeature;
    if (synchronizationValidation) extensions.push_back(VK_EXT_VALIDATION_FEATURES_EXTENSION_NAME);
    vk::ApplicationInfo application{};
    application.pApplicationName = "Bifrost command tests";
    application.apiVersion = VK_API_VERSION_1_3;
    vk::InstanceCreateInfo instanceInfo{};
    instanceInfo.pApplicationInfo = &application;
    if (validation)
    {
        instanceInfo.enabledLayerCount = 1;
        instanceInfo.ppEnabledLayerNames = &layer;
        instanceInfo.enabledExtensionCount = static_cast<uint32_t>(extensions.size());
        instanceInfo.ppEnabledExtensionNames = extensions.data();
        if (synchronizationValidation) instanceInfo.pNext = &validationFeatures;
    }
    vk::raii::Instance instance(context, instanceInfo);
    vk::raii::DebugUtilsMessengerEXT messenger = nullptr;
    if (validation)
    {
        vk::DebugUtilsMessengerCreateInfoEXT info{};
        info.messageSeverity = vk::DebugUtilsMessageSeverityFlagBitsEXT::eError;
        info.messageType = vk::DebugUtilsMessageTypeFlagBitsEXT::eGeneral |
            vk::DebugUtilsMessageTypeFlagBitsEXT::eValidation | vk::DebugUtilsMessageTypeFlagBitsEXT::ePerformance;
        info.pfnUserCallback = reinterpret_cast<vk::PFN_DebugUtilsMessengerCallbackEXT>(&OnValidation);
        messenger = vk::raii::DebugUtilsMessengerEXT(instance, info);
    }
    {
        const auto physicalDevices = instance.enumeratePhysicalDevices();
        Check(!physicalDevices.empty(), "No Vulkan physical devices available.");
        const auto& native = physicalDevices.front();
        Check(native.getProperties().apiVersion >= VK_API_VERSION_1_3, "Smoke test requires Vulkan 1.3.");
        const auto families = native.getQueueFamilyProperties();
        uint32_t family = 0;
        while (family < families.size() && !(families[family].queueFlags & vk::QueueFlagBits::eGraphics)) ++family;
        Check(family < families.size(), "No graphics queue family available.");
        const auto features = native.getFeatures2<vk::PhysicalDeviceFeatures2, vk::PhysicalDeviceVulkan12Features, vk::PhysicalDeviceVulkan13Features>();
        const bool timeline = features.get<vk::PhysicalDeviceVulkan12Features>().timelineSemaphore;
        vulkan::VulkanPhysicalDevice physical(nullptr, native);
        // Both feature collectors must update the caller's result, rather than a copy.
        PhysicalDeviceFeatureQuery query{};
        query.includeDefaultFeatures = false;
        query.featureSets = {"Vulkan12", "Vulkan13"};
        query.requestedFeatureNames = {"timelineSemaphore", "dynamicRendering"};
        const auto queried = physical.QueryFeatures(query);
        const auto contains = [&queried](const char* name)
        {
            for (const auto* feature : queried) if (std::strcmp(feature, name) == 0) return true;
            return false;
        };
        Check(contains("timelineSemaphore") == timeline, "Query API lost Vulkan12 features.");
        Check(contains("dynamicRendering") == bool(features.get<vk::PhysicalDeviceVulkan13Features>().dynamicRendering),
            "Query API lost Vulkan13 features.");
        LogicalDeviceProperties properties{};
        properties.name = "command tests";
        properties.queueProperties.push_back({family, {1.0f}, QueueCreateFlags::None});
        if (timeline) properties.enabledFeatures.insert("timelineSemaphore");
        Check(features.get<vk::PhysicalDeviceVulkan13Features>().dynamicRendering, "Pipeline GPU tests require dynamic rendering.");
        properties.enabledFeatures.insert("dynamicRendering");
        auto device = physical.CreateLogicalDevice(properties);
        auto& queue = *device->getQueues().front();
        CommandPoolProperties poolProperties{};
        poolProperties.familyIndex = family;
        auto& pool = device->CreateCommandPool(poolProperties);
        auto& primary = pool.Allocate();
        auto& secondary = pool.Allocate(CommandBufferLevel::Secondary);
        secondary.Begin(); secondary.End();
        primary.Begin(); primary.Execute({&secondary}); primary.End();
        auto& fence = device->CreateFence();
        auto& binary = device->CreateSemaphore();
        QueueSubmitInfo signal{};
        signal.commandBuffers = {&primary};
        signal.signalSemaphores = {{&binary, 0}};
        queue.Submit(signal, &fence);
        Check(fence.Wait(10'000'000'000ull), "GPU submission fence timed out.");
        Check(fence.IsSignaled(), "Completed GPU fence was not signaled.");
        fence.Reset();
        QueueSubmitInfo consume{};
        consume.waitSemaphores = {{&binary, PipelineStage::AllCommands, 0}};
        queue.Submit(consume, &fence);
        Check(fence.Wait(10'000'000'000ull), "Binary semaphore wait timed out.");
        primary.Reset();
        pool.Reset(true);
        primary.Begin(); primary.End();
        if (timeline)
        {
            auto& semaphore = device->CreateSemaphore({SemaphoreType::Timeline, 2});
            Check(!semaphore.Wait(3, 0), "Timeline wait failed to report timeout.");
            semaphore.Signal(3);
            fence.Reset();
            QueueSubmitInfo submit{};
            submit.commandBuffers = {&primary};
            submit.waitSemaphores = {{&semaphore, PipelineStage::AllCommands, 3}};
            submit.signalSemaphores = {{&semaphore, 4}};
            queue.Submit(submit, &fence);
            Check(semaphore.Wait(4, 10'000'000'000ull) && fence.Wait(10'000'000'000ull), "Timeline GPU submission timed out.");
            Check(semaphore.GetValue() >= 4, "Timeline GPU signal did not update the counter.");
        }
        queue.WaitIdle();
        RunVulkanResourceTests(*device, queue);
        RunVulkanDescriptorTests(*device, queue);
        RunVulkanPipelineTests(*device, queue);
        pool.Free(secondary);
        device->DestroyResource(pool);
        device->Release();
    }
    Check(validationErrors == 0, "Vulkan validation reported errors.");
    std::cout << "Vulkan GPU command/synchronization smoke test passed; validation "
        << (validation ? "enabled" : "unavailable") << ", synchronization validation "
        << (synchronizationValidation ? "enabled" : "unavailable") << ".\n";
}
