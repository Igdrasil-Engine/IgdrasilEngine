#include "VulkanQueue.h"

bifrost::vulkan::VulkanQueue::VulkanQueue(const LogicalDevice* logicalDevice, vk::raii::Queue queue, uint32_t familyIndex, uint32_t queueIndex) :
Queue(logicalDevice, familyIndex, queueIndex),
_queue(std::move(queue)),
Internal(this)
{
}

void bifrost::vulkan::VulkanQueue::Release()
{
    if (getIsReleased()) return;
    _queue.clear();
    Queue::Release();
}

#include "../Commands/VulkanCommandBuffer.h"
#include "../Commands/VulkanCommandPool.h"
#include "../Synchronization/VulkanFence.h"
#include "../Synchronization/VulkanSemaphore.h"
#include "../../Core/LogicalDevices/LogicalDevice.h"
#include <stdexcept>

namespace bifrost::vulkan
{
    namespace
    {
        vk::PipelineStageFlags ConvertStages(PipelineStage stages)
        {
            const auto bits = static_cast<uint32_t>(stages);
            vk::PipelineStageFlags result{};
            if ((bits & static_cast<uint32_t>(PipelineStage::TopOfPipe)) != 0) result |= vk::PipelineStageFlagBits::eTopOfPipe;
            if ((bits & static_cast<uint32_t>(PipelineStage::DrawIndirect)) != 0) result |= vk::PipelineStageFlagBits::eDrawIndirect;
            if ((bits & static_cast<uint32_t>(PipelineStage::VertexInput)) != 0) result |= vk::PipelineStageFlagBits::eVertexInput;
            if ((bits & static_cast<uint32_t>(PipelineStage::VertexShader)) != 0) result |= vk::PipelineStageFlagBits::eVertexShader;
            if ((bits & static_cast<uint32_t>(PipelineStage::TessellationControlShader)) != 0) result |= vk::PipelineStageFlagBits::eTessellationControlShader;
            if ((bits & static_cast<uint32_t>(PipelineStage::TessellationEvaluationShader)) != 0) result |= vk::PipelineStageFlagBits::eTessellationEvaluationShader;
            if ((bits & static_cast<uint32_t>(PipelineStage::GeometryShader)) != 0) result |= vk::PipelineStageFlagBits::eGeometryShader;
            if ((bits & static_cast<uint32_t>(PipelineStage::FragmentShader)) != 0) result |= vk::PipelineStageFlagBits::eFragmentShader;
            if ((bits & static_cast<uint32_t>(PipelineStage::EarlyFragmentTests)) != 0) result |= vk::PipelineStageFlagBits::eEarlyFragmentTests;
            if ((bits & static_cast<uint32_t>(PipelineStage::LateFragmentTests)) != 0) result |= vk::PipelineStageFlagBits::eLateFragmentTests;
            if ((bits & static_cast<uint32_t>(PipelineStage::ColorAttachmentOutput)) != 0) result |= vk::PipelineStageFlagBits::eColorAttachmentOutput;
            if ((bits & static_cast<uint32_t>(PipelineStage::ComputeShader)) != 0) result |= vk::PipelineStageFlagBits::eComputeShader;
            if ((bits & static_cast<uint32_t>(PipelineStage::Transfer)) != 0) result |= vk::PipelineStageFlagBits::eTransfer;
            if ((bits & static_cast<uint32_t>(PipelineStage::BottomOfPipe)) != 0) result |= vk::PipelineStageFlagBits::eBottomOfPipe;
            if ((bits & static_cast<uint32_t>(PipelineStage::Host)) != 0) result |= vk::PipelineStageFlagBits::eHost;
            if ((bits & static_cast<uint32_t>(PipelineStage::AllGraphics)) != 0) result |= vk::PipelineStageFlagBits::eAllGraphics;
            if ((bits & static_cast<uint32_t>(PipelineStage::AllCommands)) != 0) result |= vk::PipelineStageFlagBits::eAllCommands;
            return result;
        }
    }

    void VulkanQueue::SubmitInternal(const QueueSubmitInfo& info, Fence* fence)
    {
        std::vector<vk::CommandBuffer> buffers;
        std::vector<vk::Semaphore> waits, signals;
        std::vector<vk::PipelineStageFlags> stages;
        std::vector<uint64_t> waitValues, signalValues;
        bool timeline = false;
        for (const auto* buffer : info.commandBuffers)
        {
            const auto native = *dynamic_cast<const VulkanCommandBuffer&>(*buffer).getInternal();
            if (!native) throw std::logic_error("Cannot submit an empty Vulkan command buffer; rebuild the native backend and check its resource lifetime.");
            buffers.push_back(native);
        }
        for (const auto& wait : info.waitSemaphores)
        {
            const auto& semaphore = dynamic_cast<const VulkanSemaphore&>(*wait.semaphore);
            waits.push_back(*semaphore.getInternal());
            stages.push_back(ConvertStages(wait.stages));
            waitValues.push_back(wait.value);
            timeline |= semaphore.getType() == SemaphoreType::Timeline;
        }
        for (const auto& signal : info.signalSemaphores)
        {
            const auto& semaphore = dynamic_cast<const VulkanSemaphore&>(*signal.semaphore);
            signals.push_back(*semaphore.getInternal());
            signalValues.push_back(signal.value);
            timeline |= semaphore.getType() == SemaphoreType::Timeline;
        }
        vk::TimelineSemaphoreSubmitInfo timelineInfo{};
        timelineInfo.waitSemaphoreValueCount = static_cast<uint32_t>(waitValues.size());
        timelineInfo.pWaitSemaphoreValues = waitValues.data();
        timelineInfo.signalSemaphoreValueCount = static_cast<uint32_t>(signalValues.size());
        timelineInfo.pSignalSemaphoreValues = signalValues.data();

        vk::SubmitInfo submit{};
        if (timeline) submit.pNext = &timelineInfo;
        submit.commandBufferCount = static_cast<uint32_t>(buffers.size());
        submit.pCommandBuffers = buffers.data();
        submit.waitSemaphoreCount = static_cast<uint32_t>(waits.size());
        submit.pWaitSemaphores = waits.data();
        submit.pWaitDstStageMask = stages.data();
        submit.signalSemaphoreCount = static_cast<uint32_t>(signals.size());
        submit.pSignalSemaphores = signals.data();
        const vk::Fence nativeFence = fence != nullptr ? *dynamic_cast<const VulkanFence&>(*fence).getInternal() : vk::Fence{};
        _queue.submit(submit, nativeFence);
    }

    void VulkanQueue::WaitIdle() const
    {
        if (getIsReleased() || getParent() == nullptr || getParent()->getIsReleased())
            throw std::logic_error("Queue or device has been released.");
        _queue.waitIdle();
    }
}
