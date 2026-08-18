#pragma once

#include <vulkan/vulkan_raii.hpp>

#include "../../Core/PhysicalDevices/PhysicalDevice.h"

class VulkanPhysicalDevice : public PhysicalDevice
{
private:
    vk::raii::PhysicalDevice _physicalDevice;
    void ExtractDefaultFeatures(std::set<const char*> features) const;
protected:
    std::set<const char*> GetFeatures() const override;
    PhysicalDeviceProperties GetProperties() const override;
    std::vector<QueueFamiliyProperties> GetQueueFamilies() const override;
    std::vector<PhysicalDeviceExtensions> GetExtensions() const override;
public:
    explicit VulkanPhysicalDevice(const vk::raii::PhysicalDevice& physicalDevice);
    ~VulkanPhysicalDevice() override;
    LogicalDevice CreateLogicalDevice(const char* name) const override;
    bool HasExtension(const char* extensionName) const override;
    bool HasFeature(const char* featureName) const override;
};
