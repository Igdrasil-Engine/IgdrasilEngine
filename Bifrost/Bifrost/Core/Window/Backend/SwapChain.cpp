#include "SwapChain.h"

#include "../../LogicalDevices/LogicalDevice.h"
#include "../../Frames/FrameLoop.h"
#include "../../Images/Image.h"
#include "../../Images/ImageView.h"
#include "../../Synchronization/Fence.h"
#include "../../Synchronization/Semaphore.h"
#include <algorithm>

namespace bifrost
{
    SwapChain::SwapChain(LogicalDevice& device, const SwapChainProperties& properties) :
    _device(&device),
    _properties(properties),
    Device(this),
    IsReleased(this)
    {
        _device->RegisterSwapChain(this);
    }

    SwapChain::~SwapChain()
    {
        SwapChain::Release();
    }

    void SwapChain::Recreate()
    {
        if (_released) throw std::logic_error("Swapchain has been released.");
        if (std::any_of(_acquired.begin(), _acquired.end(), [](bool acquired) { return acquired; }))
            throw std::logic_error("Present or cancel acquired images before swapchain recreation.");
        if (_frameLoop) _frameLoop->PrepareRecreation();
        RecreateInternal();
        _acquired.assign(_images.size(), false);
        ++_info.generation; _recreateRequested = false;
        if (_frameLoop) _frameLoop->CompleteRecreation();
    }

    void SwapChain::RecreateInternal() { throw std::logic_error("Adapter does not implement swapchain recreation."); }
    SwapChainAcquireResult SwapChain::AcquireInternal(Semaphore&, Fence*, uint64_t) { throw std::logic_error("Adapter does not implement acquisition."); }
    SwapChainStatus SwapChain::PresentInternal(Queue&, uint32_t, Semaphore&) { throw std::logic_error("Adapter does not implement presentation."); }
    void SwapChain::WaitForPresentation() { if (_device) _device->WaitIdle(); }
    Image& SwapChain::GetImage(uint32_t index) const
    { if (_released) throw std::logic_error("Swapchain has been released."); return *_images.at(index); }
    ImageView& SwapChain::GetImageView(uint32_t index) const
    { if (_released) throw std::logic_error("Swapchain has been released."); return *_views.at(index); }
    FrameLoop& SwapChain::CreateFrameLoop(const FrameLoopProperties& properties)
    {
        if (_released || (_frameLoop && !_frameLoop->getIsReleased())) throw std::logic_error("Swapchain is released or already owns a frame loop.");
        if (std::any_of(_acquired.begin(), _acquired.end(), [](bool acquired) { return acquired; }))
            throw std::logic_error("Swapchain still has acquired images; destroy/rebuild a faulted swapchain before creating a frame loop.");
        _frameLoop = std::make_unique<FrameLoop>(*this, properties); return *_frameLoop;
    }
    void SwapChain::ReleaseFrameLoop() { if (_frameLoop) _frameLoop->Release(); _frameLoop.reset(); }
    SwapChainAcquireResult SwapChain::AcquireNextImage(Semaphore& available, Fence* acquired, uint64_t timeout)
    {
        if (_released) throw std::logic_error("Swapchain has been released.");
        if (available.getIsReleased() || &available.getDevice() != _device || available.getType() != SemaphoreType::Binary ||
            (acquired && (acquired->getIsReleased() || &acquired->getDevice() != _device || acquired->IsSignaled())))
            throw std::invalid_argument("Acquisition requires a live binary semaphore and optional unsignaled fence from the same device.");
        if (IsSuspended() || _images.empty()) return {SwapChainStatus::Suspended};
        auto result = AcquireInternal(available, acquired, timeout);
        if (result.status == SwapChainStatus::Success || result.status == SwapChainStatus::Suboptimal)
        {
            if (_acquired.size() != _images.size()) _acquired.assign(_images.size(), false);
            if (result.imageIndex >= _images.size() || _acquired[result.imageIndex]) throw std::runtime_error("Adapter returned an invalid/already acquired image.");
            _acquired[result.imageIndex] = true;
        }
        if (result.status == SwapChainStatus::OutOfDate || result.status == SwapChainStatus::Suboptimal) RequestRecreation();
        return result;
    }
    SwapChainStatus SwapChain::Present(Queue& queue, uint32_t index, Semaphore& finished)
    {
        if (_released) throw std::logic_error("Swapchain has been released.");
        if (queue.getIsReleased() || queue.getParent() != _device || finished.getIsReleased() || &finished.getDevice() != _device || finished.getType() != SemaphoreType::Binary)
            throw std::invalid_argument("Presentation requires a queue and binary semaphore from this device.");
        if (_properties.presentQueue && &queue != _properties.presentQueue) throw std::invalid_argument("Use the swapchain's configured presentation queue.");
        if (index >= _acquired.size() || !_acquired[index]) throw std::logic_error("Image has not been acquired.");
        auto status = PresentInternal(queue, index, finished); _acquired[index] = false;
        if (status == SwapChainStatus::OutOfDate || status == SwapChainStatus::Suboptimal) RequestRecreation();
        return status;
    }

    void SwapChain::Release()
    {
        if (_released) return;
        ReleaseFrameLoop();
        _views.clear(); _images.clear(); _acquired.clear();
        _device->UnregisterSwapChain(this);
        _device = nullptr;
        _released = true;
    }
}
