#include "VulkanCommandBuffer.h"
#include "VulkanCommandPool.h"
#include "../LogicalDevices/VulkanLogicalDevice.h"
#include "../Pipelines/VulkanPipelineLayout.h"
#include "../Pipelines/VulkanComputePipeline.h"
#include "../Pipelines/VulkanGraphicsPipeline.h"
#include "../Descriptors/VulkanDescriptorSet.h"
#include "../Images/VulkanImageView.h"
#include "../Buffers/VulkanBuffer.h"
#include "../Converters/DescriptorConverters.h"
#include <cstring>
namespace bifrost::vulkan
{
    namespace
    {
        const VulkanLogicalDevice& Device(const CommandBuffer& c) { return dynamic_cast<const VulkanLogicalDevice&>(c.getPool().getDevice()); }
        vk::PhysicalDeviceLimits Limits(const CommandBuffer& c)
        { return dynamic_cast<const VulkanPhysicalDevice&>(*Device(c).getParent()).getInternal().getProperties().limits; }
        void QueueSupports(const CommandBuffer& c, vk::QueueFlagBits flag)
        {
            const auto queues = dynamic_cast<const VulkanPhysicalDevice&>(*Device(c).getParent()).getInternal().getQueueFamilyProperties();
            if (!(queues.at(c.getPool().getProperties().familyIndex).queueFlags & flag)) throw std::logic_error("Queue family does not support the requested pipeline operation.");
        }
        vk::PipelineBindPoint Point(PipelineBindPoint p) { return p == PipelineBindPoint::Graphics ? vk::PipelineBindPoint::eGraphics : vk::PipelineBindPoint::eCompute; }
        vk::RenderingAttachmentInfo Attachment(const RenderingAttachment& a)
        {
            if (!a.view) return {};
            vk::RenderingAttachmentInfo result{}; result.imageView = *dynamic_cast<VulkanImageView&>(*a.view).getInternal();
            switch(a.layout) {
            case ImageLayout::General: result.imageLayout = vk::ImageLayout::eGeneral; break;
            case ImageLayout::ColorAttachmentOptimal: result.imageLayout = vk::ImageLayout::eColorAttachmentOptimal; break;
            default: result.imageLayout = vk::ImageLayout::eDepthStencilAttachmentOptimal; break;
            }
            result.loadOp = a.load == AttachmentLoadOperation::Load ? vk::AttachmentLoadOp::eLoad : a.load == AttachmentLoadOperation::Clear ? vk::AttachmentLoadOp::eClear : vk::AttachmentLoadOp::eDontCare;
            result.storeOp = a.store == AttachmentStoreOperation::Store ? vk::AttachmentStoreOp::eStore : vk::AttachmentStoreOp::eDontCare;
            if (a.resolveMode)
            {
                result.resolveMode = static_cast<vk::ResolveModeFlagBits>(a.resolveMode);
                result.resolveImageView = *dynamic_cast<VulkanImageView&>(*a.resolveView).getInternal();
                result.resolveImageLayout = result.imageLayout;
            }
            if (a.clearColor.type == ClearColorType::Float) std::memcpy(result.clearValue.color.float32.data(), a.clearColor.float32.data(), 16);
            else if (a.clearColor.type == ClearColorType::Int) std::memcpy(result.clearValue.color.int32.data(), a.clearColor.int32.data(), 16);
            else std::memcpy(result.clearValue.color.uint32.data(), a.clearColor.uint32.data(), 16);
            return result;
        }
    }
    void VulkanCommandBuffer::BindPipelineInternal(Pipeline& pipeline)
    {
        QueueSupports(*this, pipeline.getBindPoint() == PipelineBindPoint::Graphics ? vk::QueueFlagBits::eGraphics : vk::QueueFlagBits::eCompute);
        const auto native = pipeline.getBindPoint() == PipelineBindPoint::Graphics ?
            *dynamic_cast<VulkanGraphicsPipeline&>(pipeline).getInternal() : *dynamic_cast<VulkanComputePipeline&>(pipeline).getInternal();
        _buffer.bindPipeline(Point(pipeline.getBindPoint()), native);
    }
    void VulkanCommandBuffer::BindDescriptorSetsInternal(PipelineBindPoint point, PipelineLayout& layout, uint32_t first,
        const std::vector<DescriptorSet*>& sets, const std::vector<uint32_t>& offsets)
    {
        const auto limits = Limits(*this); size_t i = 0;
        std::vector<vk::DescriptorSet> native;
        for (auto* set : sets)
        {
            native.push_back(*dynamic_cast<VulkanDescriptorSet&>(*set).getInternal());
            for (const auto& range : set->GetDynamicBufferRanges())
            {
                const auto alignment = range.type == DescriptorType::UniformBufferDynamic ? limits.minUniformBufferOffsetAlignment : limits.minStorageBufferOffsetAlignment;
                if (offsets.at(i++) % alignment) throw std::invalid_argument("Dynamic descriptor offset violates device alignment.");
            }
        }
        _buffer.bindDescriptorSets(Point(point), *dynamic_cast<VulkanPipelineLayout&>(layout).getInternal(), first, native, offsets);
    }
    void VulkanCommandBuffer::PushConstantsInternal(PipelineLayout& layout, ShaderStageFlags stages, uint32_t offset, const std::vector<uint8_t>& data)
    {
        std::vector<uint32_t> words(data.size() / 4); std::memcpy(words.data(), data.data(), data.size());
        _buffer.pushConstants<uint32_t>(*dynamic_cast<VulkanPipelineLayout&>(layout).getInternal(), DescriptorNative(stages), offset, words);
    }
    void VulkanCommandBuffer::DispatchInternal(uint32_t x, uint32_t y, uint32_t z)
    {
        const auto limits = Limits(*this);
        if (x > limits.maxComputeWorkGroupCount[0] || y > limits.maxComputeWorkGroupCount[1] || z > limits.maxComputeWorkGroupCount[2])
            throw std::invalid_argument("Dispatch workgroup count exceeds device limits.");
        _buffer.dispatch(x, y, z);
    }
    void VulkanCommandBuffer::BeginRenderingInternal(const RenderingInfo& info)
    {
        QueueSupports(*this, vk::QueueFlagBits::eGraphics);
        if (!Device(*this).IsFeatureEnabled("dynamicRendering")) throw std::logic_error("Enable dynamicRendering on the Vulkan device.");
        const auto limits = Limits(*this);
        if (info.colors.size() > limits.maxColorAttachments || uint64_t(info.area.x) + info.area.width > limits.maxFramebufferWidth ||
            uint64_t(info.area.y) + info.area.height > limits.maxFramebufferHeight || info.layers > limits.maxFramebufferLayers)
            throw std::invalid_argument("Rendering extent/layers exceed device limits.");
        std::vector<vk::RenderingAttachmentInfo> colors;
        for (const auto& a : info.colors) colors.push_back(Attachment(a));
        vk::RenderingAttachmentInfo depth{}, stencil{};
        if (info.depth) { depth = Attachment(*info.depth); depth.clearValue.depthStencil.depth = info.depth->clearDepth; depth.clearValue.depthStencil.stencil = info.depth->clearStencil; }
        if (info.stencil) { stencil = Attachment(*info.stencil); stencil.clearValue.depthStencil.depth = info.stencil->clearDepth; stencil.clearValue.depthStencil.stencil = info.stencil->clearStencil; }
        if (depth.resolveMode != vk::ResolveModeFlagBits::eNone || stencil.resolveMode != vk::ResolveModeFlagBits::eNone)
        {
            const auto properties = dynamic_cast<const VulkanPhysicalDevice&>(*Device(*this).getParent()).getInternal()
                .getProperties2<vk::PhysicalDeviceProperties2,vk::PhysicalDeviceDepthStencilResolveProperties>();
            const auto& resolve = properties.get<vk::PhysicalDeviceDepthStencilResolveProperties>();
            if ((depth.resolveMode != vk::ResolveModeFlagBits::eNone && !(resolve.supportedDepthResolveModes & depth.resolveMode)) ||
                (stencil.resolveMode != vk::ResolveModeFlagBits::eNone && !(resolve.supportedStencilResolveModes & stencil.resolveMode)) ||
                (info.depth && info.stencil && !resolve.independentResolveNone && ((depth.resolveMode == vk::ResolveModeFlagBits::eNone) != (stencil.resolveMode == vk::ResolveModeFlagBits::eNone))) ||
                (info.depth && info.stencil && !resolve.independentResolve && depth.resolveMode != vk::ResolveModeFlagBits::eNone && stencil.resolveMode != vk::ResolveModeFlagBits::eNone && depth.resolveMode != stencil.resolveMode))
                throw std::invalid_argument("Unsupported depth/stencil resolve mode combination.");
        }
        vk::RenderingInfo native{}; native.renderArea.offset.x = info.area.x; native.renderArea.offset.y = info.area.y;
        native.renderArea.extent.width = info.area.width; native.renderArea.extent.height = info.area.height; native.layerCount = info.layers;
        native.colorAttachmentCount = static_cast<uint32_t>(colors.size()); native.pColorAttachments = colors.data();
        native.pDepthAttachment = info.depth ? &depth : nullptr; native.pStencilAttachment = info.stencil ? &stencil : nullptr;
        _buffer.beginRendering(native);
    }
    void VulkanCommandBuffer::EndRenderingInternal() { _buffer.endRendering(); }
    void VulkanCommandBuffer::SetViewportInternal(const Viewport& v)
    {
        const auto limits = Limits(*this);
        if (v.width > limits.maxViewportDimensions[0] || v.height > limits.maxViewportDimensions[1] ||
            v.x < limits.viewportBoundsRange[0] || v.y < limits.viewportBoundsRange[0] ||
            v.x + v.width > limits.viewportBoundsRange[1] || v.y + v.height > limits.viewportBoundsRange[1])
            throw std::invalid_argument("Viewport exceeds device limits.");
        vk::Viewport native{}; native.x = v.x; native.y = v.y; native.width = v.width; native.height = v.height; native.minDepth = v.minDepth; native.maxDepth = v.maxDepth;
        _buffer.setViewport(0, native);
    }
    void VulkanCommandBuffer::SetScissorInternal(const RenderArea& a)
    {
        vk::Rect2D native{}; native.offset.x = a.x; native.offset.y = a.y; native.extent.width = a.width; native.extent.height = a.height;
        _buffer.setScissor(0, native);
    }
    void VulkanCommandBuffer::BindVertexBuffersInternal(uint32_t first, const std::vector<Buffer*>& buffers, const std::vector<uint64_t>& offsets)
    {
        if (uint64_t(first) + buffers.size() > Limits(*this).maxVertexInputBindings) throw std::out_of_range("Vertex binding count exceeds device limits.");
        std::vector<vk::Buffer> native; for (auto* buffer : buffers) native.push_back(*dynamic_cast<VulkanBuffer&>(*buffer).getInternal());
        _buffer.bindVertexBuffers(first, native, offsets);
    }
    void VulkanCommandBuffer::BindIndexBufferInternal(Buffer& buffer, uint64_t offset, IndexType type)
    { _buffer.bindIndexBuffer(*dynamic_cast<VulkanBuffer&>(buffer).getInternal(), offset, type == IndexType::Uint16 ? vk::IndexType::eUint16 : vk::IndexType::eUint32); }
    void VulkanCommandBuffer::DrawInternal(uint32_t count, uint32_t instances, uint32_t first, uint32_t firstInstance) { _buffer.draw(count, instances, first, firstInstance); }
    void VulkanCommandBuffer::DrawIndexedInternal(uint32_t count, uint32_t instances, uint32_t first, int32_t vertexOffset, uint32_t firstInstance)
    { _buffer.drawIndexed(count, instances, first, vertexOffset, firstInstance); }
}
