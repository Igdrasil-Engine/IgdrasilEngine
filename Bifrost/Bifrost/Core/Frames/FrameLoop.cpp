#include "FrameLoop.h"
#include "../Window/Backend/SwapChain.h"
#include "../LogicalDevices/LogicalDevice.h"
#include "../Commands/CommandPool.h"
#include "../Synchronization/Fence.h"
#include "../Synchronization/Semaphore.h"
#include "../Images/Image.h"
#include "../Images/ImageView.h"
#include "../../Utils/BifrostLogging.h"
#include <algorithm>
namespace bifrost
{
    FrameLoop::FrameLoop(SwapChain& swapChain, const FrameLoopProperties& properties) : _swapChain(swapChain), _properties(properties)
    {
        auto* device = swapChain.getDevice(); const auto& p = swapChain.getProperties();
        if (!device || !properties.framesInFlight || properties.framesInFlight > 8 || !p.graphicsQueue || !p.presentQueue ||
            p.graphicsQueue->getParent() != device || p.presentQueue->getParent() != device ||
            p.graphicsQueue->getIsReleased() || p.presentQueue->getIsReleased())
            throw std::invalid_argument("Frame loop requires 1..8 slots and valid graphics/present queues.");
        if (properties.requirePresentCompletion && !swapChain.SupportsPresentCompletion())
            throw std::logic_error("Adapter does not support explicit presentation completion.");
        try
        {
            _slots.resize(properties.framesInFlight);
            for (auto& slot : _slots)
            {
                CommandPoolProperties pool{}; pool.familyIndex = p.graphicsQueue->getFamilyIndex();
                slot.pool = &device->CreateCommandPool(pool); slot.commands = &slot.pool->Allocate();
                slot.completed = &device->CreateFence(true); slot.acquired = &device->CreateFence();
                slot.available = &device->CreateSemaphore();
            }
            CompleteRecreation();
        }
        catch (...) { Release(); throw; }
    }
    FrameLoop::~FrameLoop() { Release(); }
    void FrameLoop::CheckFrame(const FrameContext& frame) const
    {
        if (_released || _faulted || !_hasActive || frame.serial != _active.serial || frame.generation != _active.generation ||
            frame.slot != _active.slot || frame.imageIndex != _active.imageIndex || frame.commands != _active.commands)
            throw std::logic_error("Frame context is stale or no frame is active.");
    }
    void FrameLoop::WaitIdle()
    {
        if (_released) return;
        auto* device = _swapChain.getDevice();
        if (device) device->WaitIdle();
        for (auto& slot : _slots)
        {
            if (slot.submitted && slot.completed) { slot.completed->Wait(); slot.submitted = false; }
            if (slot.acquisitionPending && slot.acquired) { slot.acquired->Wait(); slot.acquisitionPending = false; }
        }
        _swapChain.WaitForPresentation();
        // WaitIdle also marks slots unsubmitted; no image may keep a fence that
        // will next be reset without passing through the submitted-slot wait.
        std::fill(_imageFences.begin(), _imageFences.end(), nullptr);
    }
    void FrameLoop::PrepareRecreation()
    {
        if (_released) return;
        if (_hasActive) throw std::logic_error("End/cancel the active frame before recreating.");
        WaitIdle();
        auto* device = _swapChain.getDevice();
        for (auto* semaphore : _finished) device->DestroyResource(*semaphore);
        _finished.clear(); _imageFences.clear(); _presented.clear();
    }
    void FrameLoop::CompleteRecreation()
    {
        if (_released) return;
        auto* device = _swapChain.getDevice();
        _finished.reserve(_swapChain.getInfo().imageCount);
        try
        {
            for (uint32_t i = 0; i < _swapChain.getInfo().imageCount; ++i) _finished.push_back(&device->CreateSemaphore());
            _imageFences.assign(_finished.size(), nullptr);
            _presented.assign(_finished.size(), false);
        }
        catch (...)
        {
            for (auto* semaphore : _finished) device->DestroyResource(*semaphore);
            _finished.clear(); throw;
        }
    }
    FrameBeginResult FrameLoop::BeginFrame()
    {
        if (_released || _faulted || _hasActive) throw std::logic_error("Frame loop is released/faulted or a frame is already active.");
        if (_surfaceLost) return {FrameStatus::SurfaceLost};
        if (_swapChain.IsSuspended()) return {FrameStatus::Suspended};
        bool recreated = false;
        if (_swapChain.NeedsRecreation()) { _swapChain.Recreate(); recreated = true; }
        if (_swapChain.IsSuspended() || !_swapChain.getInfo().imageCount) return {FrameStatus::Suspended};
        auto& slot = _slots[_slot];
        if (slot.submitted)
        {
            slot.completed->Wait();
            // This fence is about to be reused for a different submission. Completed
            // images must not retain it and accidentally wait for that future work.
            for (auto& fence : _imageFences)
                if (fence == slot.completed) fence = nullptr;
            slot.submitted = false;
        }
        if (slot.acquisitionPending) { slot.acquired->Wait(); slot.acquisitionPending = false; }
        slot.acquired->Reset();
        const auto acquisition = _swapChain.AcquireNextImage(*slot.available, slot.acquired, _properties.acquireTimeout);
        switch(acquisition.status)
        {
        case SwapChainStatus::NotReady: return {FrameStatus::Retry, {}, recreated};
        case SwapChainStatus::Suspended: return {FrameStatus::Suspended, {}, recreated};
        case SwapChainStatus::OutOfDate: return {FrameStatus::RecreateRequired, {}, recreated};
        case SwapChainStatus::SurfaceLost: _surfaceLost = true; return {FrameStatus::SurfaceLost, {}, recreated};
        default: break;
        }
        slot.acquisitionPending = true;
        try
        {
            if (acquisition.imageIndex >= _finished.size()) throw std::runtime_error("Swapchain image count changed without recreation.");
            if (auto* previous = _imageFences[acquisition.imageIndex]) previous->Wait();
            slot.pool->Reset();
            slot.commands->Begin();
            const auto& info = _swapChain.getInfo();
            _active = {_slot, acquisition.imageIndex, info.width, info.height, info.generation, ++_serial, info.format,
                slot.commands, &_swapChain.GetImage(acquisition.imageIndex), &_swapChain.GetImageView(acquisition.imageIndex)};
            _active.previousLayout = _presented[acquisition.imageIndex] ? ImageLayout::PresentSource : ImageLayout::Undefined;
            _hasActive = true;
            return {FrameStatus::Ready, _active, recreated};
        }
        catch (...) { _faulted = true; throw; }
    }
    FrameStatus FrameLoop::SubmitAndPresent()
    {
        auto& slot = _slots[_slot]; const auto image = _active.imageIndex;
        QueueSubmitInfo submit{};
        submit.commandBuffers = {slot.commands}; submit.waitSemaphores = {{slot.available, PipelineStage::AllCommands, 0}};
        submit.signalSemaphores = {{_finished.at(image), 0}};
        try
        {
            // Reset only once work is ready to submit: timeout/out-of-date must leave a reusable frame fence.
            slot.completed->Reset();
            _swapChain.getProperties().graphicsQueue->Submit(submit, slot.completed);
            slot.submitted = true; _imageFences[image] = slot.completed;
            const auto status = _swapChain.Present(*_swapChain.getProperties().presentQueue, image, *_finished[image]);
            _presented[image] = true;
            _hasActive = false; _slot = (_slot + 1) % static_cast<uint32_t>(_slots.size());
            if (status == SwapChainStatus::SurfaceLost) { _surfaceLost = true; return FrameStatus::SurfaceLost; }
            if (status == SwapChainStatus::OutOfDate || status == SwapChainStatus::Suboptimal) return FrameStatus::RecreateRequired;
            return _swapChain.NeedsRecreation() ? FrameStatus::RecreateRequired : FrameStatus::Ready;
        }
        catch (...) { _hasActive = false; _faulted = true; throw; }
    }
    FrameStatus FrameLoop::EndFrame(const FrameContext& frame)
    {
        CheckFrame(frame);
        auto& commands = *_active.commands;
        commands.End();
        return SubmitAndPresent();
    }
    FrameStatus FrameLoop::CancelFrame(const FrameContext& frame)
    {
        CheckFrame(frame);
        auto& slot = _slots[_slot];
        slot.pool->Reset(); slot.commands->Begin();
        ImageMemoryBarrier discard{}; discard.image = _active.image; discard.newLayout = ImageLayout::PresentSource;
        PipelineBarrierInfo transition{}; transition.sourceStages = PipelineStage::TopOfPipe; transition.destinationStages = PipelineStage::BottomOfPipe;
        transition.imageBarriers = {discard}; slot.commands->PipelineBarrier(transition); slot.commands->End();
        return SubmitAndPresent();
    }
    void FrameLoop::Release()
    {
        if (_released) return;
        if (_hasActive && !_faulted)
            try { CancelFrame(_active); } catch (const std::exception& e) { BF_LOG_ERROR(e.what()); }
        try { WaitIdle(); } catch (const std::exception& e) { BF_LOG_ERROR(e.what()); }
        auto* device = _swapChain.getDevice();
        if (device)
        {
            for (auto* semaphore : _finished) device->DestroyResource(*semaphore);
            for (auto& slot : _slots)
            {
                if (slot.pool) device->DestroyResource(*slot.pool);
                if (slot.available) device->DestroyResource(*slot.available);
                if (slot.acquired) device->DestroyResource(*slot.acquired);
                if (slot.completed) device->DestroyResource(*slot.completed);
            }
        }
        _finished.clear(); _slots.clear(); _imageFences.clear(); _hasActive = false; _released = true;
    }
}
