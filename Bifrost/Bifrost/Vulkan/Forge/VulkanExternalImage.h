#pragma once
#include "../Images/VulkanImage.h"
#include <memory>
#include <vector>
namespace bifrost::vulkan
{
    class VulkanLogicalDevice; class VulkanQueue;
    /// One-shot compute-written image. Exported consumers must finish before destruction.
    class VulkanExternalImage
    {
        VulkanLogicalDevice& _device;
        VulkanQueue& _queue;
        vk::raii::DeviceMemory _memory = nullptr;
        vk::raii::Image _image = nullptr;
        std::unique_ptr<VulkanImage> _borrowed;
        vk::raii::Semaphore _toCompute = nullptr, _toGraphics = nullptr;
        vk::raii::CommandPool _pool = nullptr;
        std::vector<vk::raii::CommandBuffer> _commands;
        vk::raii::Fence _releaseFence = nullptr, _acquireFence = nullptr;
        bool _released = false, _exported = false, _published = false;
    public:
        VulkanExternalImage(VulkanLogicalDevice& device, VulkanQueue& queue, uint32_t width, uint32_t height);
        ~VulkanExternalImage();
        VulkanExternalImage(const VulkanExternalImage&) = delete;
        VulkanExternalImage& operator=(const VulkanExternalImage&) = delete;
        Image& GetImage() const { return *_borrowed; }
        void Export(void*& memory, void*& toCompute, void*& toGraphics);
        void Publish();
    };
}
