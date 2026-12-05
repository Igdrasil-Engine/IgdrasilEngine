#include "LogicalDevice.h"

#include "../Window/Backend/SwapChain.h"
#include "../Commands/CommandPool.h"
#include "../Synchronization/Fence.h"
#include "../Synchronization/Semaphore.h"
#include "../Buffers/Buffer.h"
#include "../Images/Image.h"
#include <algorithm>
#include <stdexcept>

using namespace bifrost;
LogicalDevice::LogicalDevice(const PhysicalDevice* parent, const char* name) :
_name(name != nullptr ? name : ""),
_parent(parent),
IsReleased(this),
Name(this),
Queues(this),
Parent(this)
{
}

LogicalDevice::~LogicalDevice()
{
    LogicalDevice::Release();   
}

void LogicalDevice::Release()
{
    if (_released) return;
    while (!_swapChains.empty())
        _swapChains.back()->Release();
    for (auto& resource : _resources)
        resource->Release();
    _resources.clear();
    for (auto& queue : _queues)
        queue->Release();
    _queues.clear();
    _released = true;
}

void LogicalDevice::RegisterSwapChain(SwapChain* swapChain)
{
    if (_released)
        throw std::logic_error("Cannot create a swap chain for a released device.");
    _swapChains.push_back(swapChain);
}

void LogicalDevice::UnregisterSwapChain(SwapChain* swapChain)
{
    _swapChains.erase(std::remove(_swapChains.begin(), _swapChains.end(), swapChain), _swapChains.end());
}

void LogicalDevice::WaitIdle() const
{
    
}

std::unique_ptr<CommandPool> LogicalDevice::CreateCommandPoolInternal(const CommandPoolProperties&)
{ throw std::logic_error("This backend does not implement command pools."); }

std::unique_ptr<Fence> LogicalDevice::CreateFenceInternal(bool)
{ throw std::logic_error("This backend does not implement fences."); }

std::unique_ptr<Semaphore> LogicalDevice::CreateSemaphoreInternal(const SemaphoreProperties&)
{ throw std::logic_error("This backend does not implement semaphores."); }

CommandPool& LogicalDevice::CreateCommandPool(const CommandPoolProperties& properties)
{
    if (_released) throw std::logic_error("Device has been released.");
    if (std::none_of(_queues.begin(), _queues.end(), [&properties](const auto& queue)
        { return !queue->getIsReleased() && queue->getFamilyIndex() == properties.familyIndex; }))
        throw std::invalid_argument("Command pool requires a queue family enabled on this device.");
    auto resource = CreateCommandPoolInternal(properties);
    if (!resource) throw std::runtime_error("Backend returned an empty command pool.");
    auto& result = *resource;
    _resources.push_back(std::move(resource));
    return result;
}

Fence& LogicalDevice::CreateFence(bool signaled)
{
    if (_released) throw std::logic_error("Device has been released.");
    auto resource = CreateFenceInternal(signaled);
    if (!resource) throw std::runtime_error("Backend returned an empty fence.");
    auto& result = *resource;
    _resources.push_back(std::move(resource));
    return result;
}

Semaphore& LogicalDevice::CreateSemaphore(const SemaphoreProperties& properties)
{
    if (_released) throw std::logic_error("Device has been released.");
    if (properties.type != SemaphoreType::Binary && properties.type != SemaphoreType::Timeline)
        throw std::invalid_argument("Unknown semaphore type.");
    if (properties.type == SemaphoreType::Binary && properties.initialValue != 0)
        throw std::invalid_argument("Binary semaphore cannot have an initial counter value.");
    auto resource = CreateSemaphoreInternal(properties);
    if (!resource) throw std::runtime_error("Backend returned an empty semaphore.");
    auto& result = *resource;
    _resources.push_back(std::move(resource));
    return result;
}

void LogicalDevice::DestroyResource(DeviceResource& resource)
{
    const auto it = std::find_if(_resources.begin(), _resources.end(),
        [&resource](const auto& item) { return item.get() == &resource; });
    if (it == _resources.end()) throw std::invalid_argument("Resource is not owned by this device.");
    resource.Release();
    _resources.erase(it);
}

std::unique_ptr<Buffer> LogicalDevice::CreateBufferInternal(const BufferProperties&)
{ throw std::logic_error("This backend does not implement buffers."); }
std::unique_ptr<Image> LogicalDevice::CreateImageInternal(const ImageProperties&)
{ throw std::logic_error("This backend does not implement images."); }

Buffer& LogicalDevice::CreateBuffer(const BufferProperties& properties)
{
    if (_released) throw std::logic_error("Device has been released.");
    if (properties.size == 0 || properties.usage == BufferUsage::None ||
        (static_cast<uint32_t>(properties.usage) & ~0x1ffu) != 0)
        throw std::invalid_argument("Buffer size and valid usage flags are required.");
    if (((static_cast<uint32_t>(properties.requiredMemory) | static_cast<uint32_t>(properties.preferredMemory)) & ~0x1fu) != 0)
        throw std::invalid_argument("Unknown memory property flags.");
    auto resource = CreateBufferInternal(properties);
    if (!resource) throw std::runtime_error("Backend returned an empty buffer.");
    auto& result = *resource;
    _resources.push_back(std::move(resource));
    return result;
}

Image& LogicalDevice::CreateImage(const ImageProperties& p)
{
    if (_released) throw std::logic_error("Device has been released.");
    if (p.extent.width == 0 || p.extent.height == 0 || p.extent.depth == 0 || p.arrayLayers == 0 || p.mipLevels == 0 ||
        p.usage == ImageUsageFlags::None || p.samples == 0 || p.samples > 64 || (p.samples & (p.samples - 1)) != 0)
        throw std::invalid_argument("Image dimensions, usage, mip levels, layers and samples must be valid.");
    if (p.format == Format::Undefined ||
        (static_cast<uint32_t>(p.usage) & ~0x1ffffffu) != 0 ||
        ((static_cast<uint32_t>(p.requiredMemory) | static_cast<uint32_t>(p.preferredMemory)) & ~0x1fu) != 0)
        throw std::invalid_argument("Image format and memory properties must be valid.");
    if ((p.type != ImageType::Image1D && p.type != ImageType::Image2D && p.type != ImageType::Image3D) ||
        (p.tiling != ImageTiling::Optimal && p.tiling != ImageTiling::Linear))
        throw std::invalid_argument("Unknown image type or tiling.");
    if ((p.type == ImageType::Image1D && (p.extent.height != 1 || p.extent.depth != 1)) ||
        (p.type == ImageType::Image2D && p.extent.depth != 1) || (p.type == ImageType::Image3D && p.arrayLayers != 1))
        throw std::invalid_argument("Image dimensions do not match its type.");
    uint32_t largest = (std::max)({p.extent.width, p.extent.height, p.extent.depth}), maxMips = 1;
    if (p.cubeCompatible && (p.type != ImageType::Image2D || p.extent.width != p.extent.height || p.arrayLayers < 6 || p.samples != 1))
        throw std::invalid_argument("Cube-compatible images require square, single-sampled 2D layers with at least six layers.");
    while (largest >>= 1) ++maxMips;
    if (p.mipLevels > maxMips || (p.samples != 1 && (p.mipLevels != 1 || p.type != ImageType::Image2D || p.tiling != ImageTiling::Optimal)))
        throw std::invalid_argument("Image mip/sample configuration is invalid.");
    if (p.initialLayout != ImageLayout::Undefined && !(p.initialLayout == ImageLayout::Preinitialized && p.tiling == ImageTiling::Linear))
        throw std::invalid_argument("Initial image layout must be Undefined, or Preinitialized for linear images.");
    auto resource = CreateImageInternal(p);
    if (!resource) throw std::runtime_error("Backend returned an empty image.");
    auto& result = *resource;
    _resources.push_back(std::move(resource));
    return result;
}
