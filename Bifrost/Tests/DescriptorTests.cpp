#include "Fixtures/TestLogicalDevice.h"
#include <algorithm>
#include <limits>
#include <type_traits>

using namespace bifrost;
void Check(bool condition, const char* message);
template<typename Exception, typename Action> void RejectDescriptor(Action action, const char* message)
{
    try { action(); } catch (const Exception&) { return; }
    throw std::runtime_error(message);
}
static_assert(!std::is_copy_constructible_v<ImageView> && !std::is_move_constructible_v<BufferView>);
static_assert(!std::is_copy_constructible_v<Sampler> && !std::is_move_constructible_v<DescriptorPool>);

void ViewsValidateAndFollowTheirResourceLifetime()
{
    std::vector<std::string> events;
    TestLogicalDevice device(nullptr, "views", events), foreign(nullptr, "other", events);
    ImageProperties p{}; p.extent = {8, 8, 1}; p.mipLevels = 2; p.arrayLayers = 2; p.usage = ImageUsageFlags::Sampled;
    auto& image = device.CreateImage(p);
    ImageViewProperties v{}; v.image = &image; v.type = ImageViewType::Image2DArray; v.subresource.layerCount = 2;
    auto& view = device.CreateImageView(v);
    Check(view.getProperties().format == p.format, "View did not inherit image format.");
    RejectDescriptor<std::invalid_argument>([&] { foreign.CreateImageView(v); }, "Foreign image accepted.");
    v.subresource.levelCount = 3;
    RejectDescriptor<std::out_of_range>([&] { device.CreateImageView(v); }, "View mip overrun accepted.");
    v.subresource.levelCount = 1; v.type = ImageViewType::Image2D;
    RejectDescriptor<std::invalid_argument>([&] { device.CreateImageView(v); }, "Non-array view accepted multiple layers.");
    const auto start = events.size(); device.DestroyResource(image);
    Check(view.getIsReleased() && !view.getImage(), "View retained a destroyed image.");
    Check(events[start] == "image view released" && events[start + 1] == "image released", "Image was released before its view.");
    device.DestroyResource(view);
    BufferProperties bp{}; bp.size = 128; bp.usage = BufferUsage::UniformTexel;
    auto& buffer = device.CreateBuffer(bp);
    BufferViewProperties bv{}; bv.buffer = &buffer; bv.format = Format::R32Sfloat;
    auto& bufferView = device.CreateBufferView(bv);
    bv.offset = 127;
    RejectDescriptor<std::invalid_argument>([&] { device.CreateBufferView(bv); }, "Misaligned texel view accepted.");
    buffer.Release();
    Check(bufferView.getIsReleased() && !bufferView.getBuffer(), "Buffer view survived parent release.");
    p.arrayLayers = 6; p.cubeCompatible = true;
    auto& cube = device.CreateImage(p); v = {}; v.image = &cube; v.type = ImageViewType::Cube; v.subresource.layerCount = 6;
    device.CreateImageView(v);
}

void SamplerValidationCatchesInvalidParameters()
{
    std::vector<std::string> events; TestLogicalDevice device(nullptr, "samplers", events);
    SamplerProperties p{}; device.CreateSampler(p);
    p.minLod = 5; p.maxLod = 1;
    RejectDescriptor<std::invalid_argument>([&] { device.CreateSampler(p); }, "Reversed LOD range accepted.");
    p = {}; p.maxAnisotropy = (std::numeric_limits<float>::quiet_NaN)();
    RejectDescriptor<std::invalid_argument>([&] { device.CreateSampler(p); }, "NaN sampler parameter accepted.");
    p = {}; p.unnormalizedCoordinates = true;
    RejectDescriptor<std::invalid_argument>([&] { device.CreateSampler(p); }, "Invalid unnormalized sampler accepted.");
    p.minLod = p.maxLod = 0; p.mipmapFilter = Filter::Nearest;
    p.addressU = p.addressV = SamplerAddressMode::ClampToEdge; device.CreateSampler(p);
}

void DescriptorPoolsTrackCapacityAndLayoutLifetime()
{
    std::vector<std::string> events; TestLogicalDevice device(nullptr, "descriptors", events);
    DescriptorSetLayoutProperties p{}; p.bindings = {{2, DescriptorType::UniformBuffer, 2, ShaderStageFlags::Vertex}};
    auto& layout = device.CreateDescriptorSetLayout(p);
    auto duplicate = p; duplicate.bindings.push_back(p.bindings.front());
    RejectDescriptor<std::invalid_argument>([&] { device.CreateDescriptorSetLayout(duplicate); }, "Duplicate bindings accepted.");
    DescriptorPoolProperties pp{}; pp.maxSets = 2; pp.sizes = {{DescriptorType::UniformBuffer, 1}, {DescriptorType::UniformBuffer, 1}};
    auto& pool = device.CreateDescriptorPool(pp); auto& set = pool.Allocate(layout);
    RejectDescriptor<std::out_of_range>([&] { pool.Allocate(layout); }, "Descriptor type capacity ignored.");
    pool.Free(set); auto& replacement = pool.Allocate(layout);
    device.DestroyResource(layout);
    Check(replacement.getIsReleased() && !replacement.getLayout(), "Set retained destroyed layout.");
    RejectDescriptor<std::logic_error>([&] { replacement.Update({}); }, "Released set accepted update.");
    auto& newLayout = device.CreateDescriptorSetLayout(p);
    pool.Allocate(newLayout); pool.Reset(); pool.Allocate(newLayout);
    DescriptorPoolProperties emptyPool{}; emptyPool.maxSets = 1;
    auto& empty = device.CreateDescriptorPool(emptyPool);
    auto& emptyLayout = device.CreateDescriptorSetLayout({}); empty.Allocate(emptyLayout);
    RejectDescriptor<std::out_of_range>([&] { empty.Allocate(emptyLayout); }, "Descriptor pool maxSets ignored.");
}

void DescriptorWritesCheckTypesArraysUsageAndDevice()
{
    std::vector<std::string> events; TestLogicalDevice device(nullptr, "descriptors", events), foreign(nullptr, "foreign", events);
    DescriptorSetLayoutProperties lp{};
    lp.bindings = {{0, DescriptorType::UniformBuffer, 2, ShaderStageFlags::Vertex},
        {1, DescriptorType::CombinedImageSampler, 1, ShaderStageFlags::Fragment},
        {2, DescriptorType::UniformTexelBuffer, 1, ShaderStageFlags::Fragment},
        {3, DescriptorType::StorageImage, 1, ShaderStageFlags::Compute}};
    auto& layout = device.CreateDescriptorSetLayout(lp);
    DescriptorPoolProperties pp{}; pp.sizes = {{DescriptorType::UniformBuffer, 2}, {DescriptorType::CombinedImageSampler, 1},
        {DescriptorType::UniformTexelBuffer, 1}, {DescriptorType::StorageImage, 1}};
    auto& pool = device.CreateDescriptorPool(pp); auto& set = dynamic_cast<TestDescriptorSet&>(pool.Allocate(layout));
    BufferProperties bp{}; bp.size = 64; bp.usage = BufferUsage::Uniform;
    auto& buffer = device.CreateBuffer(bp); auto& other = foreign.CreateBuffer(bp);
    DescriptorWrite w{}; w.buffers = {{&buffer, 0, 64}, {&buffer, 0, 64}}; set.Update({w});
    w.arrayElement = 1;
    RejectDescriptor<std::invalid_argument>([&] { set.Update({w}); }, "Descriptor array overrun accepted.");
    w.arrayElement = 0; w.buffers = {{&other, 0, 64}};
    RejectDescriptor<std::invalid_argument>([&] { set.Update({w}); }, "Foreign descriptor buffer accepted.");
    w.buffers = {{&buffer, 60, 8}};
    RejectDescriptor<std::out_of_range>([&] { set.Update({w}); }, "Descriptor range overrun accepted.");
    w.buffers = {{&buffer, 0, 64}}; w.images = {{}};
    RejectDescriptor<std::invalid_argument>([&] { set.Update({w}); }, "Mixed descriptor payload categories accepted.");
    ImageProperties ip{}; ip.extent = {4, 4, 1}; ip.usage = ImageUsageFlags::Sampled | ImageUsageFlags::Storage;
    auto& image = device.CreateImage(ip); ImageViewProperties vp{}; vp.image = &image;
    auto& view = device.CreateImageView(vp); auto& sampler = device.CreateSampler();
    w = {}; w.binding = 1; w.images = {{&sampler, &view, ImageLayout::ShaderReadOnlyOptimal}}; set.Update({w});
    w.binding = 3; w.images = {{nullptr, &view, ImageLayout::ShaderReadOnlyOptimal}};
    RejectDescriptor<std::invalid_argument>([&] { set.Update({w}); }, "Storage image read-only layout accepted.");
    w.images[0].layout = ImageLayout::General; set.Update({w});
    bp.usage = BufferUsage::UniformTexel; auto& texels = device.CreateBuffer(bp);
    BufferViewProperties bvp{}; bvp.buffer = &texels; bvp.format = Format::R32Sfloat;
    auto& texelView = device.CreateBufferView(bvp); w = {}; w.binding = 2; w.texelBuffers = {&texelView}; set.Update({w});
    Check(set.getUpdateCount() == 4, "Invalid descriptor updates reached the backend.");
    texels.Release();
    RejectDescriptor<std::invalid_argument>([&] { set.Update({w}); }, "Released descriptor view accepted.");
}

void DeviceShutdownOrdersViewsSetsAndParents()
{
    std::vector<std::string> events; TestLogicalDevice device(nullptr, "dependencies", events);
    ImageProperties ip{}; ip.usage = ImageUsageFlags::Sampled; auto& image = device.CreateImage(ip);
    ImageViewProperties vp{}; vp.image = &image; device.CreateImageView(vp);
    auto& layout = device.CreateDescriptorSetLayout({}); auto& pool = device.CreateDescriptorPool({}); pool.Allocate(layout);
    device.Release();
    auto position = [&events](const char* name) { return std::find(events.begin(), events.end(), name); };
    Check(position("image view released") < position("image released"), "View released after image.");
    Check(position("descriptor set released") < position("descriptor layout released"), "Set released after layout.");
    Check(position("descriptor set released") < position("descriptor pool released"), "Set released after pool.");
}

void RunDescriptorTests()
{
    ViewsValidateAndFollowTheirResourceLifetime(); SamplerValidationCatchesInvalidParameters();
    DescriptorPoolsTrackCapacityAndLayoutLifetime(); DescriptorWritesCheckTypesArraysUsageAndDevice();
    DeviceShutdownOrdersViewsSetsAndParents();
}
