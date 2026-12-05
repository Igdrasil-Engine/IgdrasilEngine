#pragma once
#include "../../Core/Commands/CommandBuffer.h"
#include <vulkan/vulkan_raii.hpp>

namespace bifrost::vulkan
{
    class VulkanCommandPool;
    class VulkanCommandBuffer final : public CommandBuffer
    {
        vk::raii::CommandBuffer _buffer = nullptr;
    protected:
        void BeginInternal(const CommandBufferBeginInfo& info) override;
        void EndInternal() override;
        void ResetInternal(bool releaseResources) override;
        void ExecuteInternal(const std::vector<CommandBuffer*>& buffers) override;
        void CopyBufferInternal(Buffer& source, Buffer& destination, const std::vector<BufferCopyRegion>& regions) override;
        void CopyBufferToImageInternal(Buffer& source, Image& destination, ImageLayout layout, const std::vector<BufferImageCopyRegion>& regions) override;
        void CopyImageToBufferInternal(Image& source, ImageLayout layout, Buffer& destination, const std::vector<BufferImageCopyRegion>& regions) override;
        void CopyImageInternal(Image& source, ImageLayout sourceLayout, Image& destination, ImageLayout destinationLayout, const std::vector<ImageCopyRegion>& regions) override;
        void PipelineBarrierInternal(const PipelineBarrierInfo& info) override;
        void BindPipelineInternal(Pipeline& pipeline) override;
        void BindDescriptorSetsInternal(PipelineBindPoint point, PipelineLayout& layout, uint32_t firstSet, const std::vector<DescriptorSet*>& sets, const std::vector<uint32_t>& dynamicOffsets) override;
        void PushConstantsInternal(PipelineLayout& layout, ShaderStageFlags stages, uint32_t offset, const std::vector<uint8_t>& data) override;
        void DispatchInternal(uint32_t x, uint32_t y, uint32_t z) override;
        void BeginRenderingInternal(const RenderingInfo& info) override;
        void EndRenderingInternal() override;
        void SetViewportInternal(const Viewport& viewport) override;
        void SetScissorInternal(const RenderArea& area) override;
        void BindVertexBuffersInternal(uint32_t firstBinding, const std::vector<Buffer*>& buffers, const std::vector<uint64_t>& offsets) override;
        void BindIndexBufferInternal(Buffer& buffer, uint64_t offset, IndexType type) override;
        void DrawInternal(uint32_t count, uint32_t instances, uint32_t first, uint32_t firstInstance) override;
        void DrawIndexedInternal(uint32_t count, uint32_t instances, uint32_t first, int32_t vertexOffset, uint32_t firstInstance) override;
    public:
        VulkanCommandBuffer(VulkanCommandPool& pool, CommandBufferLevel level, vk::raii::CommandBuffer buffer);
        ~VulkanCommandBuffer() override;
        void Release() override;
        const vk::raii::CommandBuffer& getInternal() const { return _buffer; }
    };
}
