#pragma once

#include <vulkan/vulkan_raii.hpp>

#include "../../Core/PhysicalDevices/PhysicalDevice.h"

namespace bifrost::vulkan
{
    class VulkanPhysicalDevice : public PhysicalDevice
    {
    private:
        vk::raii::PhysicalDevice _physicalDevice;
        void ExtractDefaultFeatures(std::set<const char*>& features, const PhysicalDeviceFeatureQuery& query) const;
        std::set<const char*> QueryFeaturesInternal(const PhysicalDeviceFeatureQuery& query) const override;
    protected:
        std::set<const char*> GetFeatures() const override;
        PhysicalDeviceProperties GetProperties() const override;
        std::vector<QueueFamiliyProperties> GetQueueFamilies() const override;
        std::vector<PhysicalDeviceExtensions> GetExtensions() const override;
    public:
        explicit VulkanPhysicalDevice(const RenderBackend* backend, const vk::raii::PhysicalDevice& physicalDevice);
        ~VulkanPhysicalDevice() override;
        LogicalDevice CreateLogicalDevice(const LogicalDeviceProperties& properties) const override;
        bool HasExtension(const char* extensionName) const override;
        bool HasFeature(const char* featureName) const override;
    };
}
