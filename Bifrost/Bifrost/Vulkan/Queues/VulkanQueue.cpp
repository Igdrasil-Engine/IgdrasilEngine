#include "VulkanQueue.h"

bifrost::vulkan::VulkanQueue::VulkanQueue(const LogicalDevice* logicalDevice, vk::raii::Queue queue, uint32_t familyIndex, uint32_t queueIndex) :
Queue(logicalDevice, familyIndex, queueIndex),
_queue(queue),
Internal(this)
{
}

void bifrost::vulkan::VulkanQueue::Release()
{
    Queue::Release();
    _queue.waitIdle();
    _queue.release();
}
