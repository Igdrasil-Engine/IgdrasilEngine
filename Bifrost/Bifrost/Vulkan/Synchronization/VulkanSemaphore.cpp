#include "VulkanSemaphore.h"
#include "../LogicalDevices/VulkanLogicalDevice.h"
#include "../Resources/WaitForResourceIdle.h"

namespace bifrost::vulkan
{
    VulkanSemaphore::VulkanSemaphore(VulkanLogicalDevice& device, const SemaphoreProperties& properties)
        : Semaphore(device, properties.type)
    {
        vk::SemaphoreTypeCreateInfo type{};
        type.semaphoreType = properties.type == SemaphoreType::Timeline ? vk::SemaphoreType::eTimeline : vk::SemaphoreType::eBinary;
        type.initialValue = properties.initialValue;
        vk::SemaphoreCreateInfo info{};
        if (properties.type == SemaphoreType::Timeline) info.pNext = &type;
        _semaphore = vk::raii::Semaphore(device.getInternal(), info);
    }
    VulkanSemaphore::~VulkanSemaphore() { Release(); }
    uint64_t VulkanSemaphore::GetValueInternal() const { return _semaphore.getCounterValue(); }
    bool VulkanSemaphore::WaitInternal(uint64_t value, uint64_t timeoutNanoseconds) const
    {
        vk::SemaphoreWaitInfo info{};
        info.semaphoreCount = 1;
        const auto native = *_semaphore;
        info.pSemaphores = &native;
        info.pValues = &value;
        return dynamic_cast<const VulkanLogicalDevice&>(getDevice()).getInternal()
            .waitSemaphores(info, timeoutNanoseconds) == vk::Result::eSuccess;
    }
    void VulkanSemaphore::SignalInternal(uint64_t value)
    {
        vk::SemaphoreSignalInfo info{};
        info.semaphore = *_semaphore;
        info.value = value;
        dynamic_cast<const VulkanLogicalDevice&>(getDevice()).getInternal().signalSemaphore(info);
    }
    void VulkanSemaphore::Release()
    {
        if (getIsReleased()) return;
        WaitForResourceIdle(getDevice());
        _semaphore.clear();
        DeviceResource::Release();
    }
}
