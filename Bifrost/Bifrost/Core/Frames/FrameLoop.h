#pragma once
#include "FrameLoopProperties.h"
#include "FrameBeginResult.h"
#include "FrameSlot.h"
#include "../Synchronization/PipelineStage.h"
#include <vector>
namespace bifrost
{
    class SwapChain; class Semaphore;
    /// Swapchain-owned frame scheduler; queue access and recording are externally serialized.
    class FrameLoop
    {
        friend class SwapChain;
        SwapChain& _swapChain;
        FrameLoopProperties _properties;
        std::vector<FrameSlot> _slots;
        std::vector<Semaphore*> _finished;
        std::vector<Fence*> _imageFences;
        std::vector<bool> _presented;
        FrameContext _active;
        uint32_t _slot = 0;
        uint64_t _serial = 0;
        bool _hasActive = false, _released = false, _faulted = false, _surfaceLost = false;
        void PrepareRecreation();
        void CompleteRecreation();
        void CheckFrame(const FrameContext& frame) const;
        FrameStatus SubmitAndPresent();
    public:
        FrameLoop(SwapChain& swapChain, const FrameLoopProperties& properties);
        ~FrameLoop();
        FrameLoop(const FrameLoop&) = delete;
        FrameLoop& operator=(const FrameLoop&) = delete;
        FrameBeginResult BeginFrame();
        /// Ends recording and submits; recording must have ended all rendering scopes.
        FrameStatus EndFrame(const FrameContext& frame);
        /// Discards recording, consumes acquisition and returns the image to presentation.
        FrameStatus CancelFrame(const FrameContext& frame);
        bool getHasActiveFrame() const { return _hasActive; }
        bool getIsReleased() const { return _released; }
        bool getIsFaulted() const { return _faulted; }
        void WaitIdle();
        void Release();
    };
}
