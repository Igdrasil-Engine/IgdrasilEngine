#pragma once

#include <vulkan/vulkan_raii.hpp>

#include "../../Core/LogicalDevices/LogicalDevice.h"
#include "../PhysicalDevices/VulkanPhysicalDevice.h"

namespace bifrost::vulkan
{
    class VulkanLogicalDevice : public LogicalDevice
    {
        vk::Device _device;
    public:
        explicit VulkanLogicalDevice(
        const VulkanPhysicalDevice* parent,
        const vk::raii::PhysicalDevice& physicalDevice,
        const LogicalDeviceProperties& properties);
        void Release() override;
    };
}
