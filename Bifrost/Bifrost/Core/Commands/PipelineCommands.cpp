#include "CommandBuffer.h"
#include "CommandPool.h"
#include "../Pipelines/Pipeline.h"
#include "../Pipelines/GraphicsPipeline.h"
#include "../Descriptors/DescriptorSet.h"
#include "../Descriptors/DescriptorSetLayout.h"
#include "../Buffers/Buffer.h"
#include "../Images/Image.h"
#include "../Images/ImageView.h"
#include "../Resources/EnumFlags.h"
#include "../Resources/FormatInfo.h"
#include <algorithm>
#include <cmath>
namespace bifrost
{
    namespace
    {
        void Recording(const CommandBuffer& c)
        {
            if (c.getState() != CommandBufferState::Recording || c.getPool().getIsReleased())
                throw std::logic_error("Operation requires a recording command buffer.");
        }
        void Live(const CommandBuffer& c, const DeviceResource* resource)
        {
            if (!resource || resource->getIsReleased() || &resource->getDevice() != &c.getPool().getDevice())
                throw std::invalid_argument("Command resource must be live and belong to this device.");
        }
        void SetsReady(const PipelineLayoutSignature& signature, const std::vector<bool>& sets)
        {
            for (size_t i = 0; i < signature.sets.size(); ++i)
                if (!signature.sets[i].empty() && !sets[i]) throw std::logic_error("Bind all declared nonempty descriptor sets before execution.");
        }
    }
    void CommandBuffer::ClearBindings()
    {
        _graphicsBound = _computeBound = _viewport = _scissor = _index = false;
        _graphicsSignature = {}; _computeSignature = {}; _graphicsSets.clear(); _computeSets.clear(); _vertexBindings.clear();
    }
    void CommandBuffer::ResetRecordingState()
    {
        ClearBindings(); _rendering = false; _renderColors.clear();
        _renderDepth = _renderStencil = Format::Undefined; _renderSamples = 1;
    }
    void CommandBuffer::BindPipeline(Pipeline& pipeline)
    {
        Recording(*this); Live(*this, &pipeline); Live(*this, pipeline.getLayout());
        BindPipelineInternal(pipeline);
        if (pipeline.getBindPoint() == PipelineBindPoint::Graphics)
        {
            _graphicsSignature = pipeline.getLayout()->getSignature();
            _graphicsSets.assign(_graphicsSignature.sets.size(), false);
            _graphicsState = dynamic_cast<GraphicsPipeline&>(pipeline).getState(); _graphicsBound = true;
        }
        else
        {
            _computeSignature = pipeline.getLayout()->getSignature();
            _computeSets.assign(_computeSignature.sets.size(), false); _computeBound = true;
        }
    }
    void CommandBuffer::BindDescriptorSets(PipelineBindPoint point, PipelineLayout& layout, uint32_t firstSet,
        const std::vector<DescriptorSet*>& sets, const std::vector<uint32_t>& offsets)
    {
        Recording(*this); Live(*this, &layout);
        if (point != PipelineBindPoint::Graphics && point != PipelineBindPoint::Compute) throw std::invalid_argument("Unknown bind point.");
        const bool graphics = point == PipelineBindPoint::Graphics;
        if (!(graphics ? _graphicsBound : _computeBound)) throw std::logic_error("Bind a pipeline before binding descriptor sets.");
        const auto& signature = graphics ? _graphicsSignature : _computeSignature;
        const auto& supplied = layout.getSignature();
        if (sets.empty() || firstSet > supplied.sets.size() || sets.size() > supplied.sets.size() - firstSet ||
            !signature.CompatiblePrefix(supplied, firstSet + sets.size()))
            throw std::invalid_argument("Descriptor set range or pipeline layout compatibility is invalid.");
        size_t dynamic = 0;
        for (size_t i = 0; i < sets.size(); ++i)
        {
            Live(*this, sets[i]); Live(*this, sets[i]->getLayout());
            auto bindings = sets[i]->getLayout()->getProperties().bindings;
            std::sort(bindings.begin(), bindings.end(), [](const auto& a, const auto& b) { return a.binding < b.binding; });
            PipelineLayoutSignature expected; expected.sets = {supplied.sets[firstSet + i]};
            PipelineLayoutSignature actual; actual.sets = {bindings};
            if (!expected.CompatiblePrefix(actual, 1)) throw std::invalid_argument("Descriptor set layout does not match the pipeline slot.");
            for (const auto& range : sets[i]->GetDynamicBufferRanges())
            {
                if (!range.initialized || dynamic >= offsets.size() || offsets[dynamic] > range.bufferSize - range.baseOffset - range.range)
                    throw std::invalid_argument("Dynamic descriptor offset exceeds its initialized buffer range.");
                ++dynamic;
            }
        }
        if (dynamic != offsets.size()) throw std::invalid_argument("Dynamic descriptor offset count does not match the sets.");
        BindDescriptorSetsInternal(point, layout, firstSet, sets, offsets);
        auto& bound = graphics ? _graphicsSets : _computeSets;
        for (size_t i = firstSet + sets.size(); i < bound.size(); ++i)
            if (!signature.CompatiblePrefix(supplied, i + 1)) bound[i] = false;
        for (size_t i = 0; i < sets.size(); ++i) bound[firstSet + i] = true;
    }
    void CommandBuffer::PushConstants(PipelineLayout& layout, ShaderStageFlags stages, uint32_t offset, const std::vector<uint8_t>& data)
    {
        Recording(*this); Live(*this, &layout);
        const auto flags = static_cast<uint32_t>(stages);
        if (!flags || (flags & ~0x3fu) || data.empty() || offset % 4 || data.size() % 4 || data.size() > UINT32_MAX - offset)
            throw std::invalid_argument("Push constant data requires valid stages and aligned nonempty bounds.");
        for (uint32_t bit = 1; bit <= 32; bit <<= 1)
        {
            if (!(flags & bit)) continue;
            bool covered = false;
            for (const auto& range : layout.getSignature().pushConstants)
                if ((static_cast<uint32_t>(range.stages) & bit) && offset >= range.offset && uint64_t(offset) + data.size() <= uint64_t(range.offset) + range.size)
                    covered = true;
            if (!covered) throw std::out_of_range("Push constant write is outside its stage range.");
        }
        PushConstantsInternal(layout, stages, offset, data);
    }
    void CommandBuffer::Dispatch(uint32_t x, uint32_t y, uint32_t z)
    {
        Recording(*this);
        if (_rendering || !_computeBound) throw std::logic_error("Dispatch requires a compute pipeline outside rendering.");
        SetsReady(_computeSignature, _computeSets); DispatchInternal(x, y, z);
    }
    void CommandBuffer::BeginRendering(const RenderingInfo& info)
    {
        Recording(*this);
        if (_rendering || getLevel() != CommandBufferLevel::Primary || info.area.x < 0 || info.area.y < 0 ||
            !info.area.width || !info.area.height || !info.layers)
            throw std::invalid_argument("Rendering requires a primary buffer, valid area/layers and no active rendering.");
        std::vector<Format> colors; Format depth = Format::Undefined, stencil = Format::Undefined;
        uint32_t samples = 0;
        auto attachment = [&](const RenderingAttachment& a, ImageAspect aspect, ImageUsageFlags usage)
        {
            if (!a.view)
            {
                if (a.resolveView || a.resolveMode) throw std::invalid_argument("An unused attachment cannot have a resolve target.");
                return Format::Undefined;
            }
            Live(*this, a.view); const auto* image = a.view->getImage(); Live(*this, image);
            const auto& p = image->getProperties(); const auto& range = a.view->getProperties().subresource;
            const auto extent = image->GetMipExtent(range.baseMipLevel);
            if (!HasFlags(p.usage, usage) || !HasFlags(range.aspects, aspect) || range.levelCount != 1 || range.layerCount < info.layers ||
                uint64_t(info.area.x) + info.area.width > extent.width || uint64_t(info.area.y) + info.area.height > extent.height ||
                (samples && p.samples != samples))
                throw std::invalid_argument("Rendering attachment usage, extent, range or samples do not match.");
            samples = p.samples;
            if (static_cast<unsigned>(a.load) > 2 || static_cast<unsigned>(a.store) > 1 || static_cast<unsigned>(a.clearColor.type) > 2)
                throw std::invalid_argument("Invalid rendering attachment operations.");
            const auto expected = aspect == ImageAspect::Color ? ImageLayout::ColorAttachmentOptimal : ImageLayout::DepthStencilAttachmentOptimal;
            if (a.layout != ImageLayout::General && a.layout != expected) throw std::invalid_argument("Invalid rendering attachment layout.");
            if (aspect == ImageAspect::Depth && (!std::isfinite(a.clearDepth) || a.clearDepth < 0 || a.clearDepth > 1))
                throw std::invalid_argument("Depth clear value is outside [0,1].");
            if (a.resolveMode)
            {
                Live(*this, a.resolveView); const auto* resolved = a.resolveView->getImage(); Live(*this, resolved);
                const auto& rp = resolved->getProperties(); const auto& rr = a.resolveView->getProperties().subresource;
                const auto re = resolved->GetMipExtent(rr.baseMipLevel);
                if (p.samples == 1 || rp.samples != 1 || a.resolveView->getProperties().format != a.view->getProperties().format ||
                    !HasFlags(rp.usage, usage) || !HasFlags(rr.aspects, aspect) || rr.levelCount != 1 || rr.layerCount < info.layers ||
                    uint64_t(info.area.x) + info.area.width > re.width || uint64_t(info.area.y) + info.area.height > re.height ||
                    (a.resolveMode != 1 && a.resolveMode != 2) ||
                    (aspect == ImageAspect::Color && a.resolveMode != (IsIntegerColorFormat(a.view->getProperties().format) ? 1u : 2u)))
                    throw std::invalid_argument("Invalid rendering resolve format, samples, usage, range or mode.");
            }
            else if (a.resolveView) throw std::invalid_argument("Resolve view requires a resolve mode.");
            return a.view->getProperties().format;
        };
        for (const auto& a : info.colors) colors.push_back(attachment(a, ImageAspect::Color, ImageUsageFlags::ColorAttachment));
        if (info.depth) depth = attachment(*info.depth, ImageAspect::Depth, ImageUsageFlags::DepthStencilAttachment);
        if (info.stencil) stencil = attachment(*info.stencil, ImageAspect::Stencil, ImageUsageFlags::DepthStencilAttachment);
        if (info.depth && info.stencil && (info.depth->view != info.stencil->view || info.depth->layout != info.stencil->layout))
            throw std::invalid_argument("Depth and stencil rendering attachments must use the same view.");
        BeginRenderingInternal(info);
        _renderColors = std::move(colors); _renderDepth = depth; _renderStencil = stencil; _renderSamples = samples ? samples : 1;
        _rendering = true; _viewport = _scissor = false;
    }
    void CommandBuffer::EndRendering()
    {
        Recording(*this);
        if (!_rendering) throw std::logic_error("Rendering is not active.");
        EndRenderingInternal(); _rendering = false;
    }
    void CommandBuffer::SetViewport(const Viewport& v)
    {
        Recording(*this);
        if (!std::isfinite(v.x) || !std::isfinite(v.y) || !std::isfinite(v.width) || !std::isfinite(v.height) ||
            !std::isfinite(v.minDepth) || !std::isfinite(v.maxDepth) || v.width <= 0 || v.height <= 0 ||
            v.minDepth < 0 || v.minDepth > 1 || v.maxDepth < 0 || v.maxDepth > 1)
            throw std::invalid_argument("Invalid viewport.");
        SetViewportInternal(v); _viewport = true;
    }
    void CommandBuffer::SetScissor(const RenderArea& area)
    {
        Recording(*this);
        if (area.x < 0 || area.y < 0 || !area.width || !area.height ||
            uint64_t(area.x) + area.width > INT32_MAX || uint64_t(area.y) + area.height > INT32_MAX)
            throw std::invalid_argument("Invalid scissor.");
        SetScissorInternal(area); _scissor = true;
    }
    void CommandBuffer::BindVertexBuffers(uint32_t first, const std::vector<Buffer*>& buffers, const std::vector<uint64_t>& offsets)
    {
        Recording(*this);
        if (buffers.empty() || buffers.size() != offsets.size() || buffers.size() > UINT32_MAX - first)
            throw std::invalid_argument("Invalid vertex buffer binding range.");
        for (size_t i = 0; i < buffers.size(); ++i)
        {
            Live(*this, buffers[i]);
            if (!HasFlags(buffers[i]->getProperties().usage, BufferUsage::Vertex) || offsets[i] >= buffers[i]->getProperties().size)
                throw std::invalid_argument("Invalid vertex buffer usage or offset.");
        }
        BindVertexBuffersInternal(first, buffers, offsets);
        for (uint32_t i = 0; i < buffers.size(); ++i) _vertexBindings.insert(first + i);
    }
    void CommandBuffer::BindIndexBuffer(Buffer& buffer, uint64_t offset, IndexType type)
    {
        Recording(*this); Live(*this, &buffer);
        if ((type != IndexType::Uint16 && type != IndexType::Uint32) || !HasFlags(buffer.getProperties().usage, BufferUsage::Index) ||
            offset >= buffer.getProperties().size || offset % (type == IndexType::Uint16 ? 2 : 4))
            throw std::invalid_argument("Invalid index buffer type, usage or offset.");
        BindIndexBufferInternal(buffer, offset, type); _index = true;
    }
    void CommandBuffer::CheckDraw() const
    {
        Recording(*this);
        if (!_rendering || !_graphicsBound) throw std::logic_error("Draw requires rendering and a bound graphics pipeline.");
        if (_graphicsState.colorFormats != _renderColors || _graphicsState.depthFormat != _renderDepth ||
            _graphicsState.stencilFormat != _renderStencil || _graphicsState.samples != _renderSamples)
            throw std::invalid_argument("Graphics pipeline attachment formats/samples do not match rendering.");
        if (!_graphicsState.rasterizerDiscard && (!_viewport || !_scissor)) throw std::logic_error("Set viewport and scissor before drawing.");
        for (const auto& binding : _graphicsState.vertexBindings)
            if (!_vertexBindings.count(binding.binding)) throw std::logic_error("A vertex buffer binding is missing.");
        SetsReady(_graphicsSignature, _graphicsSets);
    }
    void CommandBuffer::Draw(uint32_t count, uint32_t instances, uint32_t first, uint32_t firstInstance)
    { CheckDraw(); DrawInternal(count, instances, first, firstInstance); }
    void CommandBuffer::DrawIndexed(uint32_t count, uint32_t instances, uint32_t first, int32_t vertexOffset, uint32_t firstInstance)
    { CheckDraw(); if (!_index) throw std::logic_error("Bind an index buffer before indexed drawing."); DrawIndexedInternal(count, instances, first, vertexOffset, firstInstance); }
}
