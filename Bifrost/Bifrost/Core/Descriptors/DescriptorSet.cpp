#include "DescriptorSet.h"
#include "DescriptorPool.h"
#include "DescriptorSetLayout.h"
#include "../Buffers/Buffer.h"
#include "../Buffers/BufferView.h"
#include "../Images/Image.h"
#include "../Images/ImageView.h"
#include "../Samplers/Sampler.h"
#include "../Resources/EnumFlags.h"
#include <algorithm>
namespace bifrost
{
    DescriptorSet::DescriptorSet(DescriptorPool& pool, DescriptorSetLayout& layout)
        : DeviceResource(pool.getDevice()), _pool(pool), _layout(&layout)
    { AddDependency(layout); }

    void DescriptorSet::Update(const std::vector<DescriptorWrite>& writes)
    {
        EnsureAlive();
        auto check = [this](const DeviceResource* resource)
        {
            if (!resource || resource->getIsReleased() || &resource->getDevice() != &getDevice())
                throw std::invalid_argument("Descriptor payload must be a live resource of this device.");
        };
        for (const auto& write : writes)
        {
            const auto& binding = _layout->GetBinding(write.binding);
            const bool bufferType = binding.type == DescriptorType::UniformBuffer || binding.type == DescriptorType::StorageBuffer ||
                binding.type == DescriptorType::UniformBufferDynamic || binding.type == DescriptorType::StorageBufferDynamic;
            const bool texelType = binding.type == DescriptorType::UniformTexelBuffer || binding.type == DescriptorType::StorageTexelBuffer;
            const auto count = bufferType ? write.buffers.size() : texelType ? write.texelBuffers.size() : write.images.size();
            if (count == 0 || write.arrayElement >= binding.count || count > binding.count - write.arrayElement ||
                (bufferType && (!write.images.empty() || !write.texelBuffers.empty())) ||
                (texelType && (!write.buffers.empty() || !write.images.empty())) ||
                (!bufferType && !texelType && (!write.buffers.empty() || !write.texelBuffers.empty())))
                throw std::invalid_argument("Descriptor write category/count does not match its binding.");
            for (const auto& info : write.buffers)
            {
                check(info.buffer); const auto& p = info.buffer->getProperties();
                if (info.offset >= p.size || (info.range != DeviceMemory::WholeSize && (info.range == 0 || info.range > p.size - info.offset)))
                    throw std::out_of_range("Descriptor buffer range exceeds the buffer.");
                const bool uniform = binding.type == DescriptorType::UniformBuffer || binding.type == DescriptorType::UniformBufferDynamic;
                if (!HasFlags(p.usage, uniform ? BufferUsage::Uniform : BufferUsage::Storage))
                    throw std::invalid_argument("Descriptor buffer usage does not match its binding.");
            }
            for (auto* view : write.texelBuffers)
            {
                check(view);
                const auto usage = binding.type == DescriptorType::UniformTexelBuffer ? BufferUsage::UniformTexel : BufferUsage::StorageTexel;
                if (!HasFlags(view->getBuffer()->getProperties().usage, usage))
                    throw std::invalid_argument("Texel buffer view usage does not match its binding.");
            }
            for (const auto& info : write.images)
            {
                const bool sampler = binding.type == DescriptorType::Sampler || binding.type == DescriptorType::CombinedImageSampler;
                const bool image = binding.type != DescriptorType::Sampler;
                if (sampler) check(info.sampler);
                else if (info.sampler) throw std::invalid_argument("This descriptor type does not use a sampler.");
                if (!image)
                {
                    if (info.imageView) throw std::invalid_argument("Sampler descriptor must not specify an image view.");
                    continue;
                }
                check(info.imageView);
                const auto& view = info.imageView->getProperties();
                const auto usage = binding.type == DescriptorType::StorageImage ? ImageUsageFlags::Storage :
                    binding.type == DescriptorType::InputAttachment ? ImageUsageFlags::InputAttachment : ImageUsageFlags::Sampled;
                if (!HasFlags(info.imageView->getImage()->getProperties().usage, usage))
                    throw std::invalid_argument("Descriptor image usage does not match its binding.");
                const auto aspect = view.subresource.aspects;
                if (aspect != ImageAspect::Color && aspect != ImageAspect::Depth && aspect != ImageAspect::Stencil)
                    throw std::invalid_argument("Image descriptors must select one image aspect.");
                if (binding.type == DescriptorType::StorageImage)
                {
                    if (info.layout != ImageLayout::General) throw std::invalid_argument("Storage image descriptors require General layout.");
                    for (auto component : {view.components.r, view.components.g, view.components.b, view.components.a})
                        if (component != ComponentSwizzle::Identity)
                            throw std::invalid_argument("Storage image descriptors require identity swizzles.");
                }
                else if (info.layout != ImageLayout::General && info.layout != ImageLayout::ShaderReadOnlyOptimal &&
                    !(aspect != ImageAspect::Color && info.layout == ImageLayout::DepthStencilReadOnlyOptimal))
                    throw std::invalid_argument("Invalid read-only descriptor image layout.");
            }
        }
        auto dynamicRanges = _dynamicRanges;
        for (const auto& write : writes)
        {
            const auto type = _layout->GetBinding(write.binding).type;
            if (type != DescriptorType::UniformBufferDynamic && type != DescriptorType::StorageBufferDynamic) continue;
            for (uint32_t i = 0; i < write.buffers.size(); ++i)
            {
                const auto& buffer = write.buffers[i]; const auto size = buffer.buffer->getProperties().size;
                dynamicRanges[{write.binding, write.arrayElement + i}] = {type, true, buffer.offset,
                    buffer.range == DeviceMemory::WholeSize ? size - buffer.offset : buffer.range, size};
            }
        }
        UpdateInternal(writes);
        _dynamicRanges = std::move(dynamicRanges);
    }

    std::vector<DynamicBufferRange> DescriptorSet::GetDynamicBufferRanges() const
    {
        EnsureAlive();
        auto bindings = _layout->getProperties().bindings;
        std::sort(bindings.begin(), bindings.end(), [](const auto& a, const auto& b) { return a.binding < b.binding; });
        std::vector<DynamicBufferRange> result;
        for (const auto& binding : bindings)
        {
            if (binding.type != DescriptorType::UniformBufferDynamic && binding.type != DescriptorType::StorageBufferDynamic) continue;
            for (uint32_t i = 0; i < binding.count; ++i)
            {
                const auto it = _dynamicRanges.find({binding.binding, i});
                result.push_back(it == _dynamicRanges.end() ? DynamicBufferRange{binding.type} : it->second);
            }
        }
        return result;
    }
}
