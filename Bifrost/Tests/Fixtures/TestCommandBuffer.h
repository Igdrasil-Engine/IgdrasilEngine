#pragma once
#include "../../Bifrost/Core/Commands/CommandBuffer.h"
#include "../../Bifrost/Core/Commands/CommandPool.h"
#include <string>
using namespace bifrost;

class TestCommandBuffer final : public bifrost::CommandBuffer
{
    std::vector<std::string>& _events;
protected:
    void BeginInternal(const bifrost::CommandBufferBeginInfo&) override {}
    void EndInternal() override {}
    void ResetInternal(bool) override {}
    void ExecuteInternal(const std::vector<bifrost::CommandBuffer*>&) override {}
    void CopyBufferInternal(bifrost::Buffer&, bifrost::Buffer&, const std::vector<bifrost::BufferCopyRegion>&) override {}
    void CopyBufferToImageInternal(bifrost::Buffer&, bifrost::Image&, bifrost::ImageLayout, const std::vector<bifrost::BufferImageCopyRegion>&) override {}
    void CopyImageToBufferInternal(bifrost::Image&, bifrost::ImageLayout, bifrost::Buffer&, const std::vector<bifrost::BufferImageCopyRegion>&) override {}
    void CopyImageInternal(bifrost::Image&, bifrost::ImageLayout, bifrost::Image&, bifrost::ImageLayout, const std::vector<bifrost::ImageCopyRegion>&) override {}
    void PipelineBarrierInternal(const bifrost::PipelineBarrierInfo&) override {}
    void BindPipelineInternal(Pipeline& pipeline) override {}
    void BindDescriptorSetsInternal(PipelineBindPoint point, PipelineLayout& layout, uint32_t firstSet, const std::vector<DescriptorSet*>& sets, const std::vector<uint32_t>& dynamicOffsets) override {}
    void PushConstantsInternal(PipelineLayout& layout, ShaderStageFlags stages, uint32_t offset, const std::vector<uint8_t>& data) override {}
    void DispatchInternal(uint32_t x, uint32_t y, uint32_t z) override {}
    void BeginRenderingInternal(const RenderingInfo& info) override {}
    void EndRenderingInternal() override {}
    void SetViewportInternal(const Viewport& viewport) override {}
    void SetScissorInternal(const RenderArea& area) override {}
    void BindVertexBuffersInternal(uint32_t firstBinding, const std::vector<Buffer*>& buffers, const std::vector<uint64_t>& offsets) override {}
    void BindIndexBufferInternal(Buffer& buffer, uint64_t offset, IndexType type) override {}
    void DrawInternal(uint32_t count, uint32_t instances, uint32_t first, uint32_t firstInstance) override {}
    void DrawIndexedInternal(uint32_t count, uint32_t instances, uint32_t first, int32_t vertexOffset, uint32_t firstInstance) override {}
public:
    TestCommandBuffer(bifrost::CommandPool& pool, bifrost::CommandBufferLevel level, std::vector<std::string>& events)
        : CommandBuffer(pool, level), _events(events) {}
    ~TestCommandBuffer() override { Release(); }
    void Release() override
    {
        if (getIsReleased()) return;
        _events.push_back("command buffer released");
        CommandBuffer::Release();
    }
};
