#pragma once
#include "CommandBufferLevel.h"
#include "CommandBufferState.h"
#include "CommandBufferBeginInfo.h"
#include "BufferCopyRegion.h"
#include "BufferImageCopyRegion.h"
#include "ImageCopyRegion.h"
#include "../Synchronization/PipelineBarrierInfo.h"
#include "../Pipelines/PipelineLayoutSignature.h"
#include "../Pipelines/PipelineBindPoint.h"
#include "../Pipelines/GraphicsPipelineState.h"
#include "../Rendering/RenderingInfo.h"
#include "../Rendering/Viewport.h"
#include "IndexType.h"
#include <set>
#include <vector>

namespace bifrost
{
    class CommandPool;
    class Buffer;
    class Image;
    class Pipeline;
    class PipelineLayout;
    class DescriptorSet;

    /// A pool-owned command buffer. Callers must synchronize GPU use before reset/re-recording.
    class CommandBuffer
    {
        friend class CommandPool;
        CommandPool& _pool;
        CommandBufferLevel _level;
        CommandBufferState _state = CommandBufferState::Initial;
        bool _graphicsBound = false, _computeBound = false, _rendering = false, _viewport = false, _scissor = false, _index = false;
        PipelineLayoutSignature _graphicsSignature, _computeSignature;
        GraphicsPipelineState _graphicsState;
        std::vector<bool> _graphicsSets, _computeSets;
        std::set<uint32_t> _vertexBindings;
        std::vector<Format> _renderColors;
        Format _renderDepth = Format::Undefined, _renderStencil = Format::Undefined;
        uint32_t _renderSamples = 1;
        void ClearBindings();
        void ResetRecordingState();
        void MarkPoolReset() { _state = CommandBufferState::Initial; ResetRecordingState(); }
        void CheckDraw() const;
    protected:
        explicit CommandBuffer(CommandPool& pool, CommandBufferLevel level) : _pool(pool), _level(level) {}
        virtual void BeginInternal(const CommandBufferBeginInfo& info) = 0;
        virtual void EndInternal() = 0;
        virtual void ResetInternal(bool releaseResources) = 0;
        virtual void ExecuteInternal(const std::vector<CommandBuffer*>& buffers) = 0;
        virtual void CopyBufferInternal(Buffer& source, Buffer& destination, const std::vector<BufferCopyRegion>& regions) = 0;
        virtual void CopyBufferToImageInternal(Buffer& source, Image& destination, ImageLayout layout, const std::vector<BufferImageCopyRegion>& regions) = 0;
        virtual void CopyImageToBufferInternal(Image& source, ImageLayout layout, Buffer& destination, const std::vector<BufferImageCopyRegion>& regions) = 0;
        virtual void CopyImageInternal(Image& source, ImageLayout sourceLayout, Image& destination, ImageLayout destinationLayout, const std::vector<ImageCopyRegion>& regions) = 0;
        virtual void PipelineBarrierInternal(const PipelineBarrierInfo& info) = 0;
        virtual void BindPipelineInternal(Pipeline& pipeline) = 0;
        virtual void BindDescriptorSetsInternal(PipelineBindPoint point, PipelineLayout& layout, uint32_t firstSet,
            const std::vector<DescriptorSet*>& sets, const std::vector<uint32_t>& dynamicOffsets) = 0;
        virtual void PushConstantsInternal(PipelineLayout& layout, ShaderStageFlags stages, uint32_t offset, const std::vector<uint8_t>& data) = 0;
        virtual void DispatchInternal(uint32_t x, uint32_t y, uint32_t z) = 0;
        virtual void BeginRenderingInternal(const RenderingInfo& info) = 0;
        virtual void EndRenderingInternal() = 0;
        virtual void SetViewportInternal(const Viewport& viewport) = 0;
        virtual void SetScissorInternal(const RenderArea& area) = 0;
        virtual void BindVertexBuffersInternal(uint32_t firstBinding, const std::vector<Buffer*>& buffers, const std::vector<uint64_t>& offsets) = 0;
        virtual void BindIndexBufferInternal(Buffer& buffer, uint64_t offset, IndexType type) = 0;
        virtual void DrawInternal(uint32_t count, uint32_t instances, uint32_t first, uint32_t firstInstance) = 0;
        virtual void DrawIndexedInternal(uint32_t count, uint32_t instances, uint32_t first, int32_t vertexOffset, uint32_t firstInstance) = 0;
        void EnsureAlive() const;
    public:
        virtual ~CommandBuffer() = default;
        CommandBuffer(const CommandBuffer&) = delete;
        CommandBuffer& operator=(const CommandBuffer&) = delete;
        CommandBuffer(CommandBuffer&&) = delete;
        CommandBuffer& operator=(CommandBuffer&&) = delete;
        CommandPool& getPool() const { return _pool; }
        CommandBufferLevel getLevel() const { return _level; }
        CommandBufferState getState() const { return _state; }
        bool getIsReleased() const { return _state == CommandBufferState::Released; }
        /// Start recording an initial buffer. Secondary buffers record outside render passes.
        void Begin(const CommandBufferBeginInfo& info = {});
        void End();
        /// Requires a pool created with resetCommandBuffer=true and no pending GPU use.
        void Reset(bool releaseResources = false);
        /// Record execution of executable secondary buffers from the same device/family.
        void Execute(const std::vector<CommandBuffer*>& buffers);
        /// Copies require a recording buffer, matching device and transfer usage; layouts are supplied by the caller.
        void CopyBuffer(Buffer& source, Buffer& destination, const std::vector<BufferCopyRegion>& regions);
        void CopyBufferToImage(Buffer& source, Image& destination, ImageLayout layout, const std::vector<BufferImageCopyRegion>& regions);
        void CopyImageToBuffer(Image& source, ImageLayout layout, Buffer& destination, const std::vector<BufferImageCopyRegion>& regions);
        void CopyImage(Image& source, ImageLayout sourceLayout, Image& destination, ImageLayout destinationLayout, const std::vector<ImageCopyRegion>& regions);
        /// Records explicit memory dependencies, layout transitions and optional queue-family ownership transfers.
        void PipelineBarrier(const PipelineBarrierInfo& info);
        void BindPipeline(Pipeline& pipeline);
        void BindDescriptorSets(PipelineBindPoint point, PipelineLayout& layout, uint32_t firstSet,
            const std::vector<DescriptorSet*>& sets, const std::vector<uint32_t>& dynamicOffsets = {});
        void PushConstants(PipelineLayout& layout, ShaderStageFlags stages, uint32_t offset, const std::vector<uint8_t>& data);
        void Dispatch(uint32_t x, uint32_t y = 1, uint32_t z = 1);
        void BeginRendering(const RenderingInfo& info);
        void EndRendering();
        void SetViewport(const Viewport& viewport);
        void SetScissor(const RenderArea& area);
        void BindVertexBuffers(uint32_t firstBinding, const std::vector<Buffer*>& buffers, const std::vector<uint64_t>& offsets);
        void BindIndexBuffer(Buffer& buffer, uint64_t offset, IndexType type);
        void Draw(uint32_t count, uint32_t instances = 1, uint32_t first = 0, uint32_t firstInstance = 0);
        void DrawIndexed(uint32_t count, uint32_t instances = 1, uint32_t first = 0, int32_t vertexOffset = 0, uint32_t firstInstance = 0);
        virtual void Release() { _state = CommandBufferState::Released; }
    };
}
