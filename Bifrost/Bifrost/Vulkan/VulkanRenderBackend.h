#pragma once

#define VULKAN_HPP_NO_STRUCT_CONSTRUCTORS
// #include <vulkan/vulkan.hpp>
#include <vulkan/vulkan_raii.hpp>
#include "../Core/RenderBackend.h"

#include <map>

namespace bifrost::vulkan
{
    class VulkanRenderBackend : public RenderBackend
    {
    
    private:
        vk::raii::Context _context;
        vk::raii::Instance _instance = nullptr;
        vk::raii::DebugUtilsMessengerEXT _debugMessenger = nullptr;
        PhysicalDevice _preferredPhysicalDevice = nullptr;
        std::map<const char*, LogicalDevice> _logicalDevices;
    
        void CreateInstance(const RenderBackendInitProperties& properties);
        void SetupDebugMessenger(const RenderBackendInitProperties& properties);

    protected:
        std::vector<PhysicalDevice> GetPhysicalDevices() const override;

    public:
        VulkanRenderBackend();
        void Initialize(const RenderBackendInitProperties& properties) override;
        void Shutdown() override;
        BackendWindowData* InitializeWindow(Window* window) const override;
        LogicalDevice CreateLogicalDevice(const LogicalDeviceProperties& properties) override;
        LogicalDevice GetLogicalDevice(const char* name) override;
        void DestroyLogicalDevice(const char* name) override;
        void DestroyLogicalDevice(LogicalDevice device) override;

        GET(VulkanRenderBackend, const vk::raii::Context&, Context,{
            return _context;
        })
        GET(VulkanRenderBackend, const vk::raii::Instance&, Instance, {
            return _instance;
        })
    };
}
