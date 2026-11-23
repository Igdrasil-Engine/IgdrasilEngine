#include "LogicalDevice.h"
#include "../Buffers/Buffer.h"
#include "../Buffers/BufferView.h"
#include "../Images/Image.h"
#include "../Images/ImageView.h"
#include "../Images/CopyTexelSize.h"
#include "../Samplers/Sampler.h"
#include "../Descriptors/DescriptorSetLayout.h"
#include "../Descriptors/DescriptorPool.h"
#include "../Resources/EnumFlags.h"
#include <set>
#include <map>
#include <cmath>

namespace bifrost
{
    namespace
    {
        void CheckParent(const LogicalDevice& device, const DeviceResource* resource)
        {
            if (!resource || resource->getIsReleased() || &resource->getDevice() != &device)
                throw std::invalid_argument("View resource must be live and belong to this device.");
        }
        bool ValidType(DescriptorType type) { return static_cast<unsigned>(type) <= static_cast<unsigned>(DescriptorType::InputAttachment); }
    }
    std::unique_ptr<ImageView> LogicalDevice::CreateImageViewInternal(const ImageViewProperties&)
    { throw std::logic_error("This backend does not implement image views."); }
    std::unique_ptr<BufferView> LogicalDevice::CreateBufferViewInternal(const BufferViewProperties&)
    { throw std::logic_error("This backend does not implement buffer views."); }
    std::unique_ptr<Sampler> LogicalDevice::CreateSamplerInternal(const SamplerProperties&)
    { throw std::logic_error("This backend does not implement samplers."); }
    std::unique_ptr<DescriptorSetLayout> LogicalDevice::CreateDescriptorSetLayoutInternal(const DescriptorSetLayoutProperties&)
    { throw std::logic_error("This backend does not implement descriptor layouts."); }
    std::unique_ptr<DescriptorPool> LogicalDevice::CreateDescriptorPoolInternal(const DescriptorPoolProperties&)
    { throw std::logic_error("This backend does not implement descriptor pools."); }

    ImageView& LogicalDevice::CreateImageView(const ImageViewProperties& properties)
    {
        if (_released) throw std::logic_error("Device has been released.");
        CheckParent(*this, properties.image);
        auto p = properties; const auto& image = p.image->getProperties(); const auto& r = p.subresource;
        if (p.format == Format::Undefined) p.format = image.format;
        if (p.format != image.format) throw std::invalid_argument("Mutable image view formats are not enabled.");
        if (r.aspects == ImageAspect::None || !HasFlags(p.image->GetAspects(), r.aspects) ||
            r.levelCount == 0 || r.baseMipLevel >= image.mipLevels || r.levelCount > image.mipLevels - r.baseMipLevel ||
            r.layerCount == 0 || r.baseArrayLayer >= image.arrayLayers || r.layerCount > image.arrayLayers - r.baseArrayLayer)
            throw std::out_of_range("Image view subresource range is invalid.");
        const auto viewUsage = ImageUsageFlags::Sampled | ImageUsageFlags::Storage | ImageUsageFlags::ColorAttachment |
            ImageUsageFlags::DepthStencilAttachment | ImageUsageFlags::InputAttachment;
        if (static_cast<uint32_t>(image.usage & viewUsage) == 0)
            throw std::invalid_argument("Image views require a shader or attachment image usage.");
        const bool oneD = p.type == ImageViewType::Image1D || p.type == ImageViewType::Image1DArray;
        const bool twoD = p.type == ImageViewType::Image2D || p.type == ImageViewType::Image2DArray;
        const bool cube = p.type == ImageViewType::Cube || p.type == ImageViewType::CubeArray;
        if (static_cast<unsigned>(p.type) > static_cast<unsigned>(ImageViewType::CubeArray) ||
            (oneD && image.type != ImageType::Image1D) || ((twoD || cube) && image.type != ImageType::Image2D) ||
            (p.type == ImageViewType::Image3D && image.type != ImageType::Image3D))
            throw std::invalid_argument("Image view type does not match its image.");
        if ((p.type == ImageViewType::Image1D || p.type == ImageViewType::Image2D || p.type == ImageViewType::Image3D) && r.layerCount != 1)
            throw std::invalid_argument("Non-array image view requires one layer.");
        if (cube && (!image.cubeCompatible || r.layerCount % 6 != 0 || (p.type == ImageViewType::Cube && r.layerCount != 6)))
            throw std::invalid_argument("Cube view requires cube-compatible image and complete groups of six layers.");
        for (auto component : {p.components.r, p.components.g, p.components.b, p.components.a})
            if (static_cast<unsigned>(component) > static_cast<unsigned>(ComponentSwizzle::A) ||
                ((r.aspects != ImageAspect::Color || HasFlags(image.usage, ImageUsageFlags::InputAttachment)) && component != ComponentSwizzle::Identity))
                throw std::invalid_argument("Invalid component swizzle for image view.");
        auto resource = CreateImageViewInternal(p);
        if (!resource) throw std::runtime_error("Backend returned an empty image view.");
        auto& result = *resource; _resources.push_back(std::move(resource)); return result;
    }

    BufferView& LogicalDevice::CreateBufferView(const BufferViewProperties& properties)
    {
        if (_released) throw std::logic_error("Device has been released.");
        CheckParent(*this, properties.buffer);
        auto p = properties; const auto& buffer = p.buffer->getProperties();
        const auto texelUsage = BufferUsage::UniformTexel | BufferUsage::StorageTexel;
        if (static_cast<uint32_t>(buffer.usage & texelUsage) == 0) throw std::invalid_argument("Buffer view requires texel buffer usage.");
        if (p.offset >= buffer.size) throw std::out_of_range("Buffer view offset exceeds the buffer.");
        if (p.range == DeviceMemory::WholeSize) p.range = buffer.size - p.offset;
        if (p.range == 0 || p.range > buffer.size - p.offset) throw std::out_of_range("Buffer view range exceeds the buffer.");
        const auto bytes = GetCopyTexelSize(p.format, ImageAspect::Color);
        if (p.range % bytes != 0 || p.offset % bytes != 0) throw std::invalid_argument("Texel view range/offset must be texel aligned.");
        auto resource = CreateBufferViewInternal(p);
        if (!resource) throw std::runtime_error("Backend returned an empty buffer view.");
        auto& result = *resource; _resources.push_back(std::move(resource)); return result;
    }

    Sampler& LogicalDevice::CreateSampler(const SamplerProperties& p)
    {
        if (_released) throw std::logic_error("Device has been released.");
        if (static_cast<unsigned>(p.minFilter) > 1 || static_cast<unsigned>(p.magFilter) > 1 || static_cast<unsigned>(p.mipmapFilter) > 1 ||
            static_cast<unsigned>(p.addressU) > 4 || static_cast<unsigned>(p.addressV) > 4 || static_cast<unsigned>(p.addressW) > 4 ||
            static_cast<unsigned>(p.compareOperation) > 7 || static_cast<unsigned>(p.borderColor) > 5)
            throw std::invalid_argument("Unknown sampler enum value.");
        if (!std::isfinite(p.mipLodBias) || !std::isfinite(p.minLod) || !std::isfinite(p.maxLod) || !std::isfinite(p.maxAnisotropy) ||
            p.minLod > p.maxLod || (p.anisotropyEnable && p.maxAnisotropy < 1))
            throw std::invalid_argument("Invalid sampler LOD or anisotropy parameters.");
        auto clamp = [](SamplerAddressMode mode) { return mode == SamplerAddressMode::ClampToEdge || mode == SamplerAddressMode::ClampToBorder; };
        if (p.unnormalizedCoordinates && (p.minFilter != p.magFilter || p.mipmapFilter != Filter::Nearest ||
            p.minLod != 0 || p.maxLod != 0 || p.anisotropyEnable || p.compareEnable || !clamp(p.addressU) || !clamp(p.addressV)))
            throw std::invalid_argument("Unnormalized sampler parameters violate filtering/addressing constraints.");
        auto resource = CreateSamplerInternal(p);
        if (!resource) throw std::runtime_error("Backend returned an empty sampler.");
        auto& result = *resource; _resources.push_back(std::move(resource)); return result;
    }

    DescriptorSetLayout& LogicalDevice::CreateDescriptorSetLayout(const DescriptorSetLayoutProperties& p)
    {
        if (_released) throw std::logic_error("Device has been released.");
        std::set<uint32_t> bindings;
        for (const auto& binding : p.bindings)
        {
            const auto stages = static_cast<uint32_t>(binding.stages);
            if (!ValidType(binding.type) || binding.count == 0 || stages == 0 || (stages & ~0x3fu) != 0 || !bindings.insert(binding.binding).second)
                throw std::invalid_argument("Descriptor bindings require valid type/count/stages and unique binding numbers.");
            if (binding.type == DescriptorType::InputAttachment && binding.stages != ShaderStageFlags::Fragment)
                throw std::invalid_argument("Input attachment bindings are visible only to the fragment stage.");
        }
        auto resource = CreateDescriptorSetLayoutInternal(p);
        if (!resource) throw std::runtime_error("Backend returned an empty descriptor layout.");
        auto& result = *resource; _resources.push_back(std::move(resource)); return result;
    }

    DescriptorPool& LogicalDevice::CreateDescriptorPool(const DescriptorPoolProperties& p)
    {
        if (_released) throw std::logic_error("Device has been released.");
        if (p.maxSets == 0) throw std::invalid_argument("Descriptor pool maxSets must be positive.");
        std::map<DescriptorType, uint64_t> counts;
        for (const auto& size : p.sizes)
            if (!ValidType(size.type) || size.count == 0 || (counts[size.type] += size.count) > UINT32_MAX)
                throw std::invalid_argument("Invalid descriptor pool type capacity.");
        auto resource = CreateDescriptorPoolInternal(p);
        if (!resource) throw std::runtime_error("Backend returned an empty descriptor pool.");
        auto& result = *resource; _resources.push_back(std::move(resource)); return result;
    }
}
