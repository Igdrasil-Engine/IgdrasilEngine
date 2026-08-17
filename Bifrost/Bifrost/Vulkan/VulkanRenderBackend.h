#pragma once

// #include <vulkan/vulkan.hpp>
#define VULKAN_HPP_NO_STRUCT_CONSTRUCTORS
#include <vulkan/vulkan_raii.hpp>
#include "../Core/RenderBackend.h"

class VulkanRenderBackend : public RenderBackend
{
    
private:
    vk::raii::Context _context;
    vk::raii::Instance _instance = nullptr;

protected:
    std::vector<PhysicalDevice*> GetPhysicalDevices() const override;

public:
    VulkanRenderBackend();
    ~VulkanRenderBackend() override;
    void Initialize(const RenderBackendInitProperties& properties) override;
    void Shutdown() override;
    BackendWindowData* InitializeWindow(Window* window) const override;
    void SetPreferredPhysicalDevice(PhysicalDevice* device) override;
    LogicalDevice* CreateLogicalDevice(const char* name) override;
    LogicalDevice* GetLogicalDevice(const char* name) override;
    void DestroyLogicalDevice(const char* name) override;
    void DestroyLogicalDevice(LogicalDevice* device) override;
};
