#include "DeviceState.h"
#include "FrameUniforms.h"
#include "../../Core/Buffers/Buffer.h"
#include "../../Core/Commands/CommandPool.h"
#include "../../Core/Synchronization/Fence.h"
#include "../../Core/Descriptors/DescriptorSetLayout.h"
#include "../../Utils/BifrostLogging.h"
#include <cstring>
namespace bifrost::forge::detail
{
    DeviceState::~DeviceState() { try { if (backend) backend->Shutdown(); } catch (const std::exception& e) { BF_LOG_ERROR(e.what()); } }
    void DeviceState::RequireDevice() const
    { if (!device || !graphics) throw std::logic_error("Create a Forge window before creating render resources."); }
    void DeviceState::EnsureParameterDefaults()
    {
        if (defaultParameters) return;
        BufferProperties p{}; p.size = 16; p.usage = BufferUsage::Uniform;
        p.requiredMemory = MemoryProperty::HostVisible; p.preferredMemory = MemoryProperty::HostCoherent;
        auto& buffer = device->CreateBuffer(p);
        try { auto& memory = buffer.getMemory(); std::memset(memory.Map(),0,16); memory.Flush(0,16); memory.Unmap(); }
        catch (...) { device->DestroyResource(buffer); throw; }
        defaultParameters = &buffer;
    }
    void DeviceState::EnsureLayouts()
    {
        RequireDevice(); EnsureParameterDefaults();
        if (!bindings)
        {
            DescriptorSetLayoutProperties p{};
            p.bindings = {{0, DescriptorType::UniformBuffer, 1, ShaderStageFlags::Vertex | ShaderStageFlags::Fragment},
                {1, DescriptorType::CombinedImageSampler, 1, ShaderStageFlags::Fragment},
                {2, DescriptorType::CombinedImageSampler, 1, ShaderStageFlags::Fragment}};
            p.bindings.push_back({3,DescriptorType::UniformBuffer,1,ShaderStageFlags::Vertex | ShaderStageFlags::Fragment});
            for (uint32_t i = 4; i < 12; ++i) p.bindings.push_back({i,DescriptorType::CombinedImageSampler,1,ShaderStageFlags::Vertex | ShaderStageFlags::Fragment});
            p.bindings.push_back({12,DescriptorType::UniformBuffer,1,ShaderStageFlags::Vertex | ShaderStageFlags::Fragment});
            p.bindings.push_back({13,DescriptorType::CombinedImageSampler,1,ShaderStageFlags::Vertex | ShaderStageFlags::Fragment});
            p.bindings.push_back({14,DescriptorType::UniformBuffer,1,ShaderStageFlags::Vertex | ShaderStageFlags::Fragment});
            bindings = &device->CreateDescriptorSetLayout(p);
        }
        if (!layout) { PipelineLayoutProperties p{}; p.setLayouts = {bindings}; layout = &device->CreatePipelineLayout(p); }
    }
    void DeviceState::EnsureComputeLayouts()
    {
        RequireDevice(); EnsureParameterDefaults();
        if (!computeBindings)
        {
            DescriptorSetLayoutProperties p{};
            p.bindings = {{0,DescriptorType::StorageImage,1,ShaderStageFlags::Compute},
                {1,DescriptorType::CombinedImageSampler,1,ShaderStageFlags::Compute},
                {2,DescriptorType::CombinedImageSampler,1,ShaderStageFlags::Compute}};
            p.bindings.push_back({3,DescriptorType::UniformBuffer,1,ShaderStageFlags::Compute});
            for (uint32_t i = 4; i < 12; ++i) p.bindings.push_back({i,DescriptorType::CombinedImageSampler,1,ShaderStageFlags::Compute});
            p.bindings.push_back({13,DescriptorType::CombinedImageSampler,1,ShaderStageFlags::Compute});
            p.bindings.push_back({14,DescriptorType::UniformBuffer,1,ShaderStageFlags::Compute});
            computeBindings = &device->CreateDescriptorSetLayout(p);
        }
        if (!computeLayout) { PipelineLayoutProperties p{}; p.setLayouts = {computeBindings}; computeLayout = &device->CreatePipelineLayout(p); }
    }
    Buffer& DeviceState::AcquireMeshBuffer(size_t bytes)
    {
        size_t capacity = 256; while (capacity < bytes) capacity *= 2;
        for (auto it = meshBuffers.begin(); it != meshBuffers.end(); ++it)
            if ((*it)->getProperties().size == capacity)
            {
                auto* buffer = *it; meshBuffers.erase(it); return *buffer;
            }
        BufferProperties p{}; p.size = capacity; p.usage = BufferUsage::Vertex | BufferUsage::Index | BufferUsage::TransferDestination;
        p.requiredMemory = MemoryProperty::HostVisible; p.preferredMemory = MemoryProperty::DeviceLocal | MemoryProperty::HostCoherent;
        return device->CreateBuffer(p);
    }
    void DeviceState::RecycleMeshBuffer(Buffer& buffer)
    {
        // MeshState is retained by every submitted frame until its slot fence has
        // completed. Its last release therefore makes this allocation reusable.
        if (meshBuffers.size() < 512) meshBuffers.push_back(&buffer);
        else device->DestroyResource(buffer);
    }
    void DeviceState::Upload(const void* bytes, size_t size, const std::function<void(CommandBuffer&, Buffer&)>& record)
    {
        RequireDevice();
        Buffer* staging = nullptr; CommandPool* pool = nullptr; Fence* fence = nullptr;
        auto cleanup = [&]
        {
            if (pool) { device->DestroyResource(*pool); pool = nullptr; }
            if (fence) { device->DestroyResource(*fence); fence = nullptr; }
            if (staging) { device->DestroyResource(*staging); staging = nullptr; }
        };
        try
        {
            BufferProperties p{}; p.size = size; p.usage = BufferUsage::TransferSource;
            p.requiredMemory = MemoryProperty::HostVisible; p.preferredMemory = MemoryProperty::HostCoherent;
            staging = &device->CreateBuffer(p);
            auto& memory = staging->getMemory(); std::memcpy(memory.Map(), bytes, size); memory.Flush(0, size); memory.Unmap();
            CommandPoolProperties cp{}; cp.familyIndex = graphics->getFamilyIndex(); pool = &device->CreateCommandPool(cp);
            fence = &device->CreateFence(); auto& commands = pool->Allocate(); commands.Begin();
            PipelineBarrierInfo host{}; host.sourceStages = PipelineStage::Host; host.destinationStages = PipelineStage::Transfer;
            host.memoryBarriers = {{AccessFlags::HostWrite, AccessFlags::TransferRead}}; commands.PipelineBarrier(host);
            record(commands, *staging); commands.End();
            QueueSubmitInfo submit{}; submit.commandBuffers = {&commands}; graphics->Submit(submit, fence);
            if (!fence->Wait(10'000'000'000ull)) throw std::runtime_error("Forge resource upload timed out.");
            cleanup();
        }
        catch (...)
        {
            try { device->WaitIdle(); cleanup(); } catch (...) { /* Device owns any resources remaining after failure. */ }
            throw;
        }
    }
}
