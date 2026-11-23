#pragma once
#include "../../Core/Images/Image.h"
#include <vulkan/vulkan_raii.hpp>
namespace bifrost::vulkan
{
    class VulkanLogicalDevice;
    class VulkanImage final : public Image
    {
        vk::raii::Image _image = nullptr;
        vk::Image _borrowed = nullptr;
    public:
        VulkanImage(VulkanLogicalDevice& device, const ImageProperties& properties);
        VulkanImage(VulkanLogicalDevice& device, const ImageProperties& properties, vk::Image borrowed);
        ~VulkanImage() override;
        void Release() override;
        const vk::raii::Image& getInternal() const { return _image; }
        vk::Image getHandle() const { return getIsExternal() ? _borrowed : *_image; }
    };
}
