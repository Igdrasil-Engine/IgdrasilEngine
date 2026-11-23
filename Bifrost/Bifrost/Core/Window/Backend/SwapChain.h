#pragma once
#include "../../../Utils/properties.h"
#include "../../Frames/SwapChainProperties.h"
#include "../../Frames/SwapChainInfo.h"
#include "../../Frames/SwapChainAcquireResult.h"
#include "../../Frames/FrameLoopProperties.h"
#include <memory>
#include <vector>

namespace bifrost
{
    class LogicalDevice;
    class Image;
    class ImageView;
    class Semaphore;
    class Fence;
    class FrameLoop;
    class SwapChain
    {
    private:
        bool _released = false;
        LogicalDevice* _device;
        std::unique_ptr<FrameLoop> _frameLoop;
        std::vector<bool> _acquired;
    protected:
        SwapChainProperties _properties;
        SwapChainInfo _info;
        bool _recreateRequested = false;
        std::vector<std::unique_ptr<Image>> _images;
        std::vector<std::unique_ptr<ImageView>> _views;
        virtual void RecreateInternal();
        virtual SwapChainAcquireResult AcquireInternal(Semaphore& available, Fence* acquired, uint64_t timeout);
        virtual SwapChainStatus PresentInternal(Queue& queue, uint32_t imageIndex, Semaphore& finished);
        void ReleaseFrameLoop();
    public:
        explicit SwapChain(LogicalDevice& device, const SwapChainProperties& properties = {});
        SwapChain(const SwapChain&) = delete;
        SwapChain& operator=(const SwapChain&) = delete;
        SwapChain(SwapChain&&) = delete;
        SwapChain& operator=(SwapChain&&) = delete;
        virtual ~SwapChain();
        void Recreate();
        const SwapChainInfo& getInfo() const { return _info; }
        const SwapChainProperties& getProperties() const { return _properties; }
        virtual bool IsSuspended() const { return false; }
        virtual bool NeedsRecreation() const { return _recreateRequested || _images.empty(); }
        virtual bool SupportsPresentCompletion() const { return false; }
        virtual void WaitForPresentation();
        void RequestRecreation() { _recreateRequested = true; }
        Image& GetImage(uint32_t index) const;
        ImageView& GetImageView(uint32_t index) const;
        SwapChainAcquireResult AcquireNextImage(Semaphore& available, Fence* acquired = nullptr, uint64_t timeout = 1'000'000'000ull);
        SwapChainStatus Present(Queue& queue, uint32_t imageIndex, Semaphore& finished);
        FrameLoop& CreateFrameLoop(const FrameLoopProperties& properties = {});
        virtual void Release();
        // Null after Release(); ownership remains with the backend.
        GET(SwapChain, LogicalDevice*, Device, {
            return _device;
        })
        GET(SwapChain, bool, IsReleased, {
            return _released;
        })
    };
}
