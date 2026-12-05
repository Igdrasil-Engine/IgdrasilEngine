#include "VulkanDescriptorSetLayout.h"
#include "../LogicalDevices/VulkanLogicalDevice.h"
#include "../Converters/DescriptorConverters.h"
#include "../Resources/WaitForResourceIdle.h"
namespace bifrost::vulkan
{
    VulkanDescriptorSetLayout::VulkanDescriptorSetLayout(VulkanLogicalDevice& device, const DescriptorSetLayoutProperties& p)
        : DescriptorSetLayout(device, p)
    {
        std::vector<vk::DescriptorSetLayoutBinding> bindings;
        for (const auto& binding : p.bindings)
        {
            vk::DescriptorSetLayoutBinding item{};
            item.binding = binding.binding; item.descriptorCount = binding.count;
            item.descriptorType = DescriptorNative(binding.type); item.stageFlags = DescriptorNative(binding.stages);
            bindings.push_back(item);
        }
        vk::DescriptorSetLayoutCreateInfo info{};
        info.bindingCount = static_cast<uint32_t>(bindings.size()); info.pBindings = bindings.data();
        if (!device.getInternal().getDescriptorSetLayoutSupport(info).supported)
            throw std::invalid_argument("Descriptor layout exceeds device support.");
        _layout = vk::raii::DescriptorSetLayout(device.getInternal(), info);
    }
    VulkanDescriptorSetLayout::~VulkanDescriptorSetLayout() { Release(); }
    void VulkanDescriptorSetLayout::Release()
    {
        if (getIsReleased()) return;
        WaitForResourceIdle(getDevice()); ReleaseDependents(); _layout.clear(); DeviceResource::Release();
    }
}
