#include "VulkanComputePipeline.h"
#include "VulkanPipelineLayout.h"
#include "../Shaders/VulkanShaderStage.h"
#include "../LogicalDevices/VulkanLogicalDevice.h"
#include "../Resources/WaitForResourceIdle.h"
namespace bifrost::vulkan
{
    VulkanComputePipeline::VulkanComputePipeline(VulkanLogicalDevice& device, const ComputePipelineProperties& p)
        : ComputePipeline(device, *p.layout)
    {
        VulkanShaderStage stage(p.stage); vk::ComputePipelineCreateInfo info{};
        info.stage = stage.getInfo(); info.layout = *dynamic_cast<VulkanPipelineLayout&>(*p.layout).getInternal();
        _pipeline = vk::raii::Pipeline(device.getInternal(), nullptr, info);
    }
    VulkanComputePipeline::~VulkanComputePipeline() { Release(); }
    void VulkanComputePipeline::Release()
    {
        if (getIsReleased()) return;
        WaitForResourceIdle(getDevice()); ReleaseDependents(); _pipeline.clear(); DeviceResource::Release();
    }
}
