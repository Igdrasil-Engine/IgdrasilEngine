#include "VulkanExternalImage.h"
#include "../LogicalDevices/VulkanLogicalDevice.h"
#include "../Queues/VulkanQueue.h"
#include "../../Utils/BifrostLogging.h"
#include <stdexcept>
#ifdef _WIN32
#ifndef NOMINMAX
#define NOMINMAX
#endif
#include <windows.h>
// Keep the RAII dispatch layout identical across translation units: do not change VK_USE_PLATFORM macros here.
#include <vulkan/vulkan_win32.h>
#endif
namespace bifrost::vulkan
{
    VulkanExternalImage::VulkanExternalImage(VulkanLogicalDevice& device, VulkanQueue& queue, uint32_t width, uint32_t height)
        : _device(device), _queue(queue)
    {
#ifndef _WIN32
        throw std::runtime_error("External image sharing currently requires Windows.");
#else
        if (!width || !height) throw std::invalid_argument("External image dimensions must be positive.");
        if (!device.IsExtensionEnabled("VK_KHR_external_memory_win32") || !device.IsExtensionEnabled("VK_KHR_external_semaphore_win32"))
            throw std::runtime_error("Vulkan Win32 external memory/semaphore extensions are not enabled.");
        const auto& physical = dynamic_cast<const VulkanPhysicalDevice&>(*device.getParent()).getInternal();
        vk::PhysicalDeviceExternalImageFormatInfo externalFormat{};
        externalFormat.handleType = vk::ExternalMemoryHandleTypeFlagBits::eOpaqueWin32;
        vk::PhysicalDeviceImageFormatInfo2 format{};
        format.pNext = &externalFormat; format.format = vk::Format::eR8G8B8A8Unorm;
        format.type = vk::ImageType::e2D; format.tiling = vk::ImageTiling::eOptimal;
        format.usage = vk::ImageUsageFlagBits::eSampled | vk::ImageUsageFlagBits::eStorage;
        const auto supported = physical.getImageFormatProperties2<vk::ImageFormatProperties2, vk::ExternalImageFormatProperties>(format);
        const auto& external = supported.get<vk::ExternalImageFormatProperties>().externalMemoryProperties;
        const auto& limits = supported.get<vk::ImageFormatProperties2>().imageFormatProperties;
        if (!(external.externalMemoryFeatures & vk::ExternalMemoryFeatureFlagBits::eExportable) ||
            !(external.compatibleHandleTypes & vk::ExternalMemoryHandleTypeFlagBits::eOpaqueWin32) ||
            width > limits.maxExtent.width || height > limits.maxExtent.height)
            throw std::runtime_error("Requested external RGBA8 image configuration is not exportable.");
        vk::PhysicalDeviceExternalSemaphoreInfo semaphoreQuery{};
        semaphoreQuery.handleType = vk::ExternalSemaphoreHandleTypeFlagBits::eOpaqueWin32;
        const auto semaphoreSupport = physical.getExternalSemaphoreProperties(semaphoreQuery);
        if (!(semaphoreSupport.externalSemaphoreFeatures & vk::ExternalSemaphoreFeatureFlagBits::eExportable))
            throw std::runtime_error("Opaque Win32 binary semaphore export is unavailable.");

        vk::ExternalMemoryImageCreateInfo exportedImage{};
        exportedImage.handleTypes = vk::ExternalMemoryHandleTypeFlagBits::eOpaqueWin32;
        vk::ImageCreateInfo image{};
        image.pNext = &exportedImage; image.imageType = vk::ImageType::e2D; image.format = format.format;
        image.extent = vk::Extent3D(width, height, 1); image.mipLevels = image.arrayLayers = 1;
        image.samples = vk::SampleCountFlagBits::e1; image.tiling = format.tiling; image.usage = format.usage;
        image.sharingMode = vk::SharingMode::eExclusive;
        _image = vk::raii::Image(device.getInternal(), image);
        const auto requirements = _image.getMemoryRequirements();
        const auto memoryTypes = physical.getMemoryProperties();
        uint32_t selected = UINT32_MAX;
        for (uint32_t index = 0; index < memoryTypes.memoryTypeCount; ++index)
            if ((requirements.memoryTypeBits & (1u << index)) && (memoryTypes.memoryTypes[index].propertyFlags & vk::MemoryPropertyFlagBits::eDeviceLocal))
            { selected = index; break; }
        if (selected == UINT32_MAX) throw std::runtime_error("No device-local external image memory type.");
        vk::ExportMemoryAllocateInfo exportedMemory{};
        exportedMemory.handleTypes = vk::ExternalMemoryHandleTypeFlagBits::eOpaqueWin32;
        vk::MemoryDedicatedAllocateInfo dedicated{};
        dedicated.image = *_image; dedicated.pNext = &exportedMemory;
        vk::MemoryAllocateInfo allocation{};
        allocation.pNext = &dedicated; allocation.allocationSize = requirements.size; allocation.memoryTypeIndex = selected;
        _memory = vk::raii::DeviceMemory(device.getInternal(), allocation);
        _image.bindMemory(*_memory, 0);
        ImageProperties borrowed{}; borrowed.extent = {width, height, 1};
        borrowed.usage = ImageUsageFlags::Storage | ImageUsageFlags::Sampled;
        _borrowed = std::make_unique<VulkanImage>(device, borrowed, *_image);

        vk::ExportSemaphoreCreateInfo exportedSemaphore{};
        exportedSemaphore.handleTypes = vk::ExternalSemaphoreHandleTypeFlagBits::eOpaqueWin32;
        vk::SemaphoreCreateInfo semaphore{}; semaphore.pNext = &exportedSemaphore;
        _toCompute = vk::raii::Semaphore(device.getInternal(), semaphore);
        _toGraphics = vk::raii::Semaphore(device.getInternal(), semaphore);
        _releaseFence = vk::raii::Fence(device.getInternal(), vk::FenceCreateInfo{});
        _acquireFence = vk::raii::Fence(device.getInternal(), vk::FenceCreateInfo{});
        vk::CommandPoolCreateInfo pool{}; pool.queueFamilyIndex = queue.getFamilyIndex();
        _pool = vk::raii::CommandPool(device.getInternal(), pool);
        vk::CommandBufferAllocateInfo commands{}; commands.commandPool = *_pool;
        commands.level = vk::CommandBufferLevel::ePrimary; commands.commandBufferCount = 2;
        _commands = device.getInternal().allocateCommandBuffers(commands);

        vk::ImageMemoryBarrier release{};
        release.image = *_image; release.oldLayout = vk::ImageLayout::eUndefined; release.newLayout = vk::ImageLayout::eGeneral;
        release.srcQueueFamilyIndex = queue.getFamilyIndex(); release.dstQueueFamilyIndex = VK_QUEUE_FAMILY_EXTERNAL;
        release.subresourceRange = vk::ImageSubresourceRange(vk::ImageAspectFlagBits::eColor, 0, 1, 0, 1);
        _commands[0].begin(vk::CommandBufferBeginInfo{});
        _commands[0].pipelineBarrier(vk::PipelineStageFlagBits::eTopOfPipe, vk::PipelineStageFlagBits::eBottomOfPipe, {}, {}, {}, release);
        _commands[0].end();
        vk::ImageMemoryBarrier acquire = release;
        acquire.oldLayout = vk::ImageLayout::eGeneral; acquire.newLayout = vk::ImageLayout::eShaderReadOnlyOptimal;
        acquire.srcQueueFamilyIndex = VK_QUEUE_FAMILY_EXTERNAL; acquire.dstQueueFamilyIndex = queue.getFamilyIndex();
        acquire.dstAccessMask = vk::AccessFlagBits::eShaderRead;
        _commands[1].begin(vk::CommandBufferBeginInfo{});
        _commands[1].pipelineBarrier(vk::PipelineStageFlagBits::eTopOfPipe, vk::PipelineStageFlagBits::eFragmentShader, {}, {}, {}, acquire);
        _commands[1].end();
        const auto command = *_commands[0]; const auto signal = *_toCompute;
        vk::SubmitInfo submit{}; submit.commandBufferCount = 1; submit.pCommandBuffers = &command;
        submit.signalSemaphoreCount = 1; submit.pSignalSemaphores = &signal;
        queue.getInternal().submit(submit, *_releaseFence);
        _released = true;
#endif
    }
    VulkanExternalImage::~VulkanExternalImage()
    {
        try
        {
            if (_released) static_cast<void>(_device.getInternal().waitForFences(*_releaseFence, true, UINT64_MAX));
            if (_published) static_cast<void>(_device.getInternal().waitForFences(*_acquireFence, true, UINT64_MAX));
        }
        catch (const std::exception& error) { BF_LOG_ERROR(error.what()); }
        // Views are removed by TextureState before this borrowed wrapper and its allocation.
        _borrowed.reset();
    }
    void VulkanExternalImage::Export(void*& memory, void*& toCompute, void*& toGraphics)
    {
        if (_exported || _published) throw std::logic_error("An external texture can be exported only once, before publication.");
#ifndef _WIN32
        throw std::runtime_error("Win32 external handles are unavailable.");
#else
        const auto device = static_cast<VkDevice>(*_device.getInternal());
        const auto getMemory = reinterpret_cast<PFN_vkGetMemoryWin32HandleKHR>(vkGetDeviceProcAddr(device, "vkGetMemoryWin32HandleKHR"));
        const auto getSemaphore = reinterpret_cast<PFN_vkGetSemaphoreWin32HandleKHR>(vkGetDeviceProcAddr(device, "vkGetSemaphoreWin32HandleKHR"));
        if (!getMemory || !getSemaphore) throw std::runtime_error("External Win32 export entry points are unavailable.");
        HANDLE m = nullptr, a = nullptr, b = nullptr;
        try
        {
            VkMemoryGetWin32HandleInfoKHR info{VK_STRUCTURE_TYPE_MEMORY_GET_WIN32_HANDLE_INFO_KHR};
            info.memory = static_cast<VkDeviceMemory>(*_memory); info.handleType = VK_EXTERNAL_MEMORY_HANDLE_TYPE_OPAQUE_WIN32_BIT;
            if (getMemory(device, &info, &m) != VK_SUCCESS) throw std::runtime_error("Cannot export image allocation.");
            VkSemaphoreGetWin32HandleInfoKHR sem{VK_STRUCTURE_TYPE_SEMAPHORE_GET_WIN32_HANDLE_INFO_KHR};
            sem.handleType = VK_EXTERNAL_SEMAPHORE_HANDLE_TYPE_OPAQUE_WIN32_BIT;
            sem.semaphore = static_cast<VkSemaphore>(*_toCompute);
            if (getSemaphore(device, &sem, &a) != VK_SUCCESS) throw std::runtime_error("Cannot export graphics-complete semaphore.");
            sem.semaphore = static_cast<VkSemaphore>(*_toGraphics);
            if (getSemaphore(device, &sem, &b) != VK_SUCCESS) throw std::runtime_error("Cannot export compute-complete semaphore.");
        }
        catch (...) { if (m) CloseHandle(m); if (a) CloseHandle(a); if (b) CloseHandle(b); throw; }
        memory = m; toCompute = a; toGraphics = b; _exported = true;
#endif
    }
    void VulkanExternalImage::Publish()
    {
        if (!_exported || _published) throw std::logic_error("External texture must be exported once and published once.");
        const auto command = *_commands[1]; const auto wait = *_toGraphics;
        const vk::PipelineStageFlags stage = vk::PipelineStageFlagBits::eAllCommands;
        vk::SubmitInfo submit{}; submit.commandBufferCount = 1; submit.pCommandBuffers = &command;
        submit.waitSemaphoreCount = 1; submit.pWaitSemaphores = &wait; submit.pWaitDstStageMask = &stage;
        _queue.getInternal().submit(submit, *_acquireFence);
        _published = true;
    }
}
