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
    
        void CreateInstance(const RenderBackendInitProperties& properties);
        void SetupDebugMessenger(const RenderBackendInitProperties& properties);

    public:
        VulkanRenderBackend();
        ~VulkanRenderBackend() override;
        void Initialize(const RenderBackendInitProperties& properties) override;
        void Shutdown() override;
        BackendWindowData* InitializeWindow(Window* window) const override;

        GET(VulkanRenderBackend, const vk::raii::Context&, Context,{
            return _context;
        })
        GET(VulkanRenderBackend, const vk::raii::Instance&, Instance, {
            return _instance;
        })
    };
}
