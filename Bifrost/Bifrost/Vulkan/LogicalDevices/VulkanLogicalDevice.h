#pragma once

#include <vulkan/vulkan_raii.hpp>

#include "../../Core/LogicalDevices/LogicalDevice.h"
#include "../PhysicalDevices/VulkanPhysicalDevice.h"

namespace bifrost::vulkan
{
    class VulkanLogicalDevice : public LogicalDevice
    {
    private:
        vk::raii::Device _device = nullptr;
    public:
        explicit VulkanLogicalDevice(
        const VulkanPhysicalDevice* parent,
        const LogicalDeviceProperties& properties);
        void Release() override;
        ~VulkanLogicalDevice() override;
        void WaitIdle() const override;
        GET(VulkanLogicalDevice, const vk::raii::Device&, Internal, {
            return _device;
        })
    };
}
