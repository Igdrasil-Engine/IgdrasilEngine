#include "VulkanFence.h"
#include "../LogicalDevices/VulkanLogicalDevice.h"
#include "../Resources/WaitForResourceIdle.h"

namespace bifrost::vulkan
{
    VulkanFence::VulkanFence(VulkanLogicalDevice& device, bool signaled) : Fence(device)
    {
        vk::FenceCreateInfo info{};
        if (signaled) info.flags |= vk::FenceCreateFlagBits::eSignaled;
        _fence = vk::raii::Fence(device.getInternal(), info);
    }
    VulkanFence::~VulkanFence() { Release(); }
    bool VulkanFence::IsSignaledInternal() const { return _fence.getStatus() == vk::Result::eSuccess; }
    bool VulkanFence::WaitInternal(uint64_t timeoutNanoseconds) const
    {
        return dynamic_cast<const VulkanLogicalDevice&>(getDevice()).getInternal()
            .waitForFences(*_fence, VK_TRUE, timeoutNanoseconds) == vk::Result::eSuccess;
    }
    void VulkanFence::ResetInternal()
    { dynamic_cast<const VulkanLogicalDevice&>(getDevice()).getInternal().resetFences(*_fence); }
    void VulkanFence::Release()
    {
        if (getIsReleased()) return;
        WaitForResourceIdle(getDevice());
        _fence.clear();
        DeviceResource::Release();
    }
}
