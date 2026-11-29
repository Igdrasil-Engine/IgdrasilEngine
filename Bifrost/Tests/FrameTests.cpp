#include "../Bifrost/Core/Frames/PresentModeSelection.h"
#include "Fixtures/TestLogicalDevice.h"
#include "Fixtures/TestFrameSwapChain.h"
#include "../Bifrost/Core/Frames/FrameLoop.h"
using namespace bifrost;
void Check(bool condition, const char* message);
template<typename Exception, typename Action> void RejectFrame(Action action, const char* message)
{ try { action(); } catch (const Exception&) { return; } throw std::runtime_error(message); }

void FrameSlotsAndPresentationSemaphoresHaveDifferentIndices()
{
    std::vector<std::string> events; TestLogicalDevice device(nullptr, "frames", events); TestFrameSwapChain swap(device, events);
    auto& frames = swap.CreateFrameLoop(); auto& queue = dynamic_cast<TestQueue&>(*device.getQueues()[0]);
    swap.acquisitions = {{SwapChainStatus::Success,0},{SwapChainStatus::Success,1},{SwapChainStatus::Success,2},{SwapChainStatus::Success,0}};
    FrameContext first;
    for (uint32_t i = 0; i < 4; ++i)
    {
        auto next = frames.BeginFrame(); Check(next.status == FrameStatus::Ready, "Frame acquisition failed.");
        if (!i) first = next.frame;
        Check(next.frame.slot == i % 2 && next.frame.imageIndex == i % 3, "Frame slot and image index were conflated.");
        if (i == 3) Check(next.frame.previousLayout == ImageLayout::PresentSource, "Reacquired image layout was not reported.");
        frames.EndFrame(next.frame);
    }
    const auto& signals = queue.getSignals();
    Check(signals.size() == 4 && signals[0] == signals[3] && signals[0] != signals[2], "Present semaphores were indexed by frame slot instead of image.");
    RejectFrame<std::logic_error>([&] { frames.EndFrame(first); }, "Stale frame context accepted.");
}

void AcquisitionFailuresDoNotResetTheSubmitFence()
{
    std::vector<std::string> events; TestLogicalDevice device(nullptr, "frames", events); TestFrameSwapChain swap(device, events);
    auto& frames = swap.CreateFrameLoop();
    swap.acquisitions = {{SwapChainStatus::NotReady},{SwapChainStatus::OutOfDate},{SwapChainStatus::Success,0}};
    Check(frames.BeginFrame().status == FrameStatus::Retry, "Acquisition timeout was not retryable.");
    Check(frames.BeginFrame().status == FrameStatus::RecreateRequired, "Out-of-date acquisition was not reported.");
    auto next = frames.BeginFrame(); Check(next.status == FrameStatus::Ready && next.recreated, "Frame did not recover after recreation.");
    frames.EndFrame(next.frame); Check(!frames.getIsFaulted(), "Failure path left an unsignaled frame fence.");
}

void ResizeMinimizeAndSuboptimalResultsAreRecoverable()
{
    std::vector<std::string> events; TestLogicalDevice device(nullptr, "frames", events); TestFrameSwapChain swap(device, events);
    FrameLoopProperties strict{}; strict.requirePresentCompletion = true; swap.presentCompletion = false;
    RejectFrame<std::logic_error>([&] { swap.CreateFrameLoop(strict); }, "Strict presentation completion accepted an unsupported adapter.");
    swap.presentCompletion = true;
    auto& frames = swap.CreateFrameLoop(strict); swap.suspended = true;
    Check(frames.BeginFrame().status == FrameStatus::Suspended, "Minimized target attempted acquisition.");
    swap.suspended = false; swap.RequestRecreation(); auto next = frames.BeginFrame();
    Check(next.recreated && next.frame.generation == 1, "Resize did not advance swapchain generation.");
    RejectFrame<std::logic_error>([&] { swap.Recreate(); }, "Recreation discarded an acquired active frame.");
    swap.presentResults = {SwapChainStatus::Suboptimal};
    Check(frames.EndFrame(next.frame) == FrameStatus::RecreateRequired, "Suboptimal present was not propagated.");
    next = frames.BeginFrame(); Check(next.recreated, "Suboptimal presentation did not trigger recreation."); frames.CancelFrame(next.frame);
}

void CancellationConsumesAcquisitionAndSurfaceLossStopsTheLoop()
{
    std::vector<std::string> events; TestLogicalDevice device(nullptr, "frames", events); TestFrameSwapChain swap(device, events);
    auto& frames = swap.CreateFrameLoop(); auto next = frames.BeginFrame(); frames.CancelFrame(next.frame);
    Check(swap.presentations == 1, "Cancel failed to return an acquired image.");
    next = frames.BeginFrame(); frames.EndFrame(next.frame);
    swap.acquisitions = {{SwapChainStatus::SurfaceLost}};
    Check(frames.BeginFrame().status == FrameStatus::SurfaceLost && frames.BeginFrame().status == FrameStatus::SurfaceLost,
        "Lost surface was retried as a valid swapchain.");
}

void SubmissionFailurePoisonsTheLoopWithoutDeadlockingCleanup()
{
    std::vector<std::string> events; TestLogicalDevice device(nullptr, "frames", events); TestFrameSwapChain swap(device, events);
    auto& frames = swap.CreateFrameLoop(); auto frame = frames.BeginFrame();
    dynamic_cast<TestQueue&>(*device.getQueues()[0]).FailNextSubmit();
    RejectFrame<std::runtime_error>([&] { frames.EndFrame(frame.frame); }, "Submission failure was swallowed.");
    Check(frames.getIsFaulted(), "Failed submit left a reusable frame loop.");
    RejectFrame<std::logic_error>([&] { frames.BeginFrame(); }, "Faulted frame loop accepted acquisition.");
    frames.Release(); Check(frames.getIsReleased(), "Cleanup waited on a fence from a failed submit.");
}

void CompletedImagesDoNotWaitForReusedFrameFences(bool waitIdle)
{
    std::vector<std::string> events; TestLogicalDevice device(nullptr,"fence reuse",events); TestFrameSwapChain swap(device,events);
    auto& queue = dynamic_cast<TestQueue&>(*device.getQueues()[0]); queue.DeferCompletion();
    auto& frames = swap.CreateFrameLoop();
    auto frame = frames.BeginFrame(); frames.EndFrame(frame.frame); // slot 0 / image 0
    frame = frames.BeginFrame(); frames.EndFrame(frame.frame);     // slot 1 / image 1
    queue.CompleteSubmission(0);
    if (waitIdle) { queue.CompleteSubmission(1); frames.WaitIdle(); }
    frame = frames.BeginFrame(); frames.EndFrame(frame.frame);     // slot 0 / image 2, reuses fence 0
    queue.CompleteSubmission(1);
    Check(!queue.IsSubmissionComplete(2),"Test must leave image 2 in flight.");
    frame = frames.BeginFrame();                                  // image 0 is free; image 2 is unrelated
    Check(frame.status == FrameStatus::Ready && frame.frame.imageIndex == 0,"Completed image inherited an unrelated in-flight fence.");
    frames.EndFrame(frame.frame);
    queue.CompleteSubmission(2); queue.CompleteSubmission(3);
    frames.WaitIdle();
}

void PresentModePreferencesFallBackToAvailableModes()
{
    const std::vector<PresentMode> modes{PresentMode::Fifo, PresentMode::Mailbox};
    Check(SelectPresentMode(modes, PresentMode::Immediate, false) == PresentMode::Mailbox, "Unavailable preference did not fall back to Mailbox.");
    Check(SelectPresentMode(modes, PresentMode::Immediate, true) == PresentMode::Fifo, "VSync fallback did not prefer FIFO.");
    Check(SelectPresentMode(modes, PresentMode::Mailbox, true) == PresentMode::Mailbox, "Supported preference was ignored.");
    Check(SelectPresentMode({PresentMode::Immediate}, PresentMode::Fifo, false) == PresentMode::Immediate, "Immediate fallback failed.");
    Check(SelectPresentMode({PresentMode::FifoRelaxed}, std::nullopt, false) == PresentMode::FifoRelaxed, "Relaxed fallback failed.");
    RejectFrame<std::runtime_error>([] { SelectPresentMode({}, PresentMode::Immediate, false); }, "Empty supported list was accepted.");
}

void RunFrameTests()
{
    PresentModePreferencesFallBackToAvailableModes();
    CompletedImagesDoNotWaitForReusedFrameFences(false);
    CompletedImagesDoNotWaitForReusedFrameFences(true);
    FrameSlotsAndPresentationSemaphoresHaveDifferentIndices(); AcquisitionFailuresDoNotResetTheSubmitFence();
    ResizeMinimizeAndSuboptimalResultsAreRecoverable(); CancellationConsumesAcquisitionAndSurfaceLossStopsTheLoop();
    SubmissionFailurePoisonsTheLoopWithoutDeadlockingCleanup();
}
