#include "WindowState.h"
#include "FrameUniforms.h"
#include "../../Core/Buffers/Buffer.h"
#include "RenderTargetState.h"
#include "ComputeProgramState.h"
#include "../../Core/Commands/CommandBuffer.h"
#include "../../Core/Descriptors/DescriptorPool.h"
#include "../../Core/Descriptors/DescriptorSet.h"
#include "../../Core/Images/Image.h"
#include "../../Core/Pipelines/ComputePipeline.h"
namespace bifrost::forge::detail
{
    void WindowState::PrepareComputeDescriptors(SlotResources& slot, size_t count)
    {
        if (!count) return;
        auto& device = *owner->device;
        if (!slot.computePool || slot.computeCapacity < count)
        {
            if (slot.computePool) device.DestroyResource(*slot.computePool);
            slot.computePool = nullptr; slot.computeSets.clear(); slot.computeCapacity = 1;
            while (slot.computeCapacity < count) slot.computeCapacity *= 2;
            DescriptorPoolProperties p{}; p.maxSets = slot.computeCapacity;
            p.sizes = {{DescriptorType::StorageImage,slot.computeCapacity},{DescriptorType::CombinedImageSampler,11 * slot.computeCapacity},{DescriptorType::UniformBuffer,2 * slot.computeCapacity}};
            slot.computePool = &device.CreateDescriptorPool(p);
        }
        while (slot.computeSets.size() < count) slot.computeSets.push_back(&slot.computePool->Allocate(*owner->computeBindings));
    }
    void WindowState::RecordCompute(const PassRequest& pass, SlotResources& slot, size_t index, std::map<TextureState*,bool>& initialized)
    {
        auto& commands = *current.commands;
        auto output = pass.target->colors.at(pass.outputIndex);
        const auto found = initialized.find(output.get());
        const bool ready = found == initialized.end() ? output->initialized : found->second;
        ImageMemoryBarrier image{}; image.image = output->image;
        image.oldLayout = ready ? ImageLayout::ShaderReadOnlyOptimal : ImageLayout::Undefined; image.newLayout = ImageLayout::General;
        image.sourceAccess = ready ? AccessFlags::ShaderRead | AccessFlags::ShaderWrite | AccessFlags::ColorAttachmentWrite : AccessFlags::None;
        image.destinationAccess = AccessFlags::ShaderRead | AccessFlags::ShaderWrite;
        PipelineBarrierInfo begin{}; begin.sourceStages = PipelineStage::AllCommands; begin.destinationStages = PipelineStage::ComputeShader; begin.imageBarriers = {image};
        begin.memoryBarriers = {{AccessFlags::MemoryWrite,AccessFlags::ShaderRead}};
        auto& parameters = PrepareParameters(slot.computeParameters,index,pass.parameters);
        FrameUniforms cameraData{}; cameraData.camera = CameraUniforms::From(pass.view,pass.target->description.width,pass.target->description.height);
        auto& cameraBuffer = WriteUniform(slot.computeCameras,index,&cameraData,sizeof(cameraData));
        BufferMemoryBarrier uniformBarrier{}; uniformBarrier.buffer = &parameters; uniformBarrier.size = parameters.getProperties().size;
        uniformBarrier.sourceAccess = AccessFlags::HostWrite; uniformBarrier.destinationAccess = AccessFlags::UniformRead;
        begin.sourceStages = begin.sourceStages | PipelineStage::Host; begin.bufferBarriers = {uniformBarrier};
        uniformBarrier.buffer = &cameraBuffer; uniformBarrier.size = sizeof(cameraData); begin.bufferBarriers.push_back(uniformBarrier);
        commands.PipelineBarrier(begin);
        DescriptorWrite destination{}; destination.binding = 0; destination.images = {{nullptr,output->view,ImageLayout::General}};
        const auto input = [&](uint32_t binding, const std::shared_ptr<TextureState>& texture)
        {
            auto source = texture ? texture : pass.compute->fallback;
            DescriptorWrite write{}; write.binding = binding;
            const auto layout = source->aspect == ImageAspect::Depth ? ImageLayout::DepthStencilReadOnlyOptimal : ImageLayout::ShaderReadOnlyOptimal;
            write.images = {{source->sampler,source->view,layout}}; return write;
        };
        DescriptorWrite values{}; values.binding = 3; values.buffers = {{&parameters,0,parameters.getProperties().size}};
        DescriptorWrite cameraBinding{}; cameraBinding.binding = 14; cameraBinding.buffers = {{&cameraBuffer,0,sizeof(cameraData)}};
        std::vector<DescriptorWrite> writes{destination,input(1,pass.inputColor),input(2,pass.inputDepth),values,input(13,pass.inputIds),cameraBinding};
        for (uint32_t t = 0; t < 8; ++t) writes.push_back(input(4+t,pass.textureParameters[t]));
        auto& set = *slot.computeSets.at(index); set.Update(writes);
        commands.BindPipeline(*pass.compute->pipeline);
        commands.BindDescriptorSets(PipelineBindPoint::Compute,*owner->computeLayout,0,{&set});
        commands.Dispatch(pass.groupsX,pass.groupsY,pass.groupsZ);
        image.oldLayout = ImageLayout::General; image.newLayout = ImageLayout::ShaderReadOnlyOptimal;
        image.sourceAccess = AccessFlags::ShaderWrite; image.destinationAccess = AccessFlags::ShaderRead;
        PipelineBarrierInfo end{}; end.sourceStages = PipelineStage::ComputeShader; end.destinationStages = PipelineStage::VertexShader | PipelineStage::FragmentShader | PipelineStage::ComputeShader;
        end.imageBarriers = {image}; commands.PipelineBarrier(end); initialized[output.get()] = true;
    }
}
