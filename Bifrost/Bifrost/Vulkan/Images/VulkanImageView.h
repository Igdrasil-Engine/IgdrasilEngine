#pragma once
#include "../../Core/Images/ImageView.h"
#include <vulkan/vulkan_raii.hpp>
namespace bifrost::vulkan
{
    class VulkanLogicalDevice;
    class VulkanImageView final : public ImageView
    {
        vk::raii::ImageView _view = nullptr;
    public:
        VulkanImageView(VulkanLogicalDevice& device, const ImageViewProperties& properties);
        ~VulkanImageView() override;
        void Release() override;
        const vk::raii::ImageView& getInternal() const { return _view; }
    };
}
