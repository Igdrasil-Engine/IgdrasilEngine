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
    void DeviceState::EnsureLayouts()
    {
        RequireDevice();
        if (!bindings)
        {
            DescriptorSetLayoutProperties p{};
            p.bindings = {{0, DescriptorType::UniformBuffer, 1, ShaderStageFlags::Vertex},
                {1, DescriptorType::CombinedImageSampler, 1, ShaderStageFlags::Fragment}};
            bindings = &device->CreateDescriptorSetLayout(p);
        }
        if (!layout) { PipelineLayoutProperties p{}; p.setLayouts = {bindings}; layout = &device->CreatePipelineLayout(p); }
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
