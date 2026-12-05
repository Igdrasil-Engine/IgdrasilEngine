#pragma once
#include <vulkan/vulkan_raii.hpp>

#include "../../Core/Queues/Queue.h"

namespace bifrost::vulkan
{
    class VulkanQueue : public Queue
    {
    private:
        vk::raii::Queue _queue = nullptr;
    protected:
        void SubmitInternal(const QueueSubmitInfo& info, Fence* fence) override;
    public:
        VulkanQueue(const LogicalDevice* logicalDevice, vk::raii::Queue queue, uint32_t familyIndex, uint32_t queueIndex);
        void Release() override;
        void WaitIdle() const override;
        GET(VulkanQueue, const vk::raii::Queue&, Internal, {
            return _queue;
        })
    };
}
