#include "Fixtures/TestBackend.h"
#include <algorithm>
#include <stdexcept>
#include <type_traits>

using namespace bifrost;

void Check(bool condition, const char* message);

template<typename Exception, typename Action>
void Reject(Action action, const char* message)
{
    try { action(); }
    catch (const Exception&) { return; }
    throw std::runtime_error(message);
}

static_assert(!std::is_copy_constructible_v<CommandPool>);
static_assert(!std::is_move_constructible_v<CommandBuffer>);
static_assert(!std::is_copy_constructible_v<Fence>);
static_assert(!std::is_move_constructible_v<Semaphore>);

void RecordingAndPoolResetRespectBufferState()
{
    std::vector<std::string> events;
    TestLogicalDevice device(nullptr, "test", events);
    auto& pool = device.CreateCommandPool({});
    auto& primary = pool.Allocate();
    auto& secondary = pool.Allocate(CommandBufferLevel::Secondary);
    Reject<std::logic_error>([&] { primary.End(); }, "End accepted an initial buffer.");
    primary.Begin();
    Reject<std::logic_error>([&] { primary.Begin(); }, "Begin accepted a recording buffer.");
    Reject<std::invalid_argument>([&] { primary.Execute({&secondary}); }, "Initial secondary buffer accepted.");
    secondary.Begin(); secondary.End();
    primary.Execute({&secondary});
    primary.End();
    Check(primary.getState() == CommandBufferState::Executable, "End did not make the buffer executable.");
    Reject<std::logic_error>([&] { primary.Begin(); }, "Executable buffer was recorded without reset.");
    pool.Reset();
    Check(primary.getState() == CommandBufferState::Initial && secondary.getState() == CommandBufferState::Initial,
        "Pool reset did not reset all live buffers.");
    primary.Reset();
    CommandPoolProperties noReset{};
    noReset.resetCommandBuffer = false;
    auto& otherPool = device.CreateCommandPool(noReset);
    auto& otherBuffer = otherPool.Allocate();
    Reject<std::logic_error>([&] { otherBuffer.Reset(); }, "Individual reset ignored pool options.");
    otherPool.Reset();
    Reject<std::invalid_argument>([&] { pool.Free(otherBuffer); }, "Pool freed a foreign buffer.");
    primary.Release();
    pool.Reset();
    Reject<std::logic_error>([&] { primary.Begin(); }, "Pool reset revived a released buffer.");
    pool.Free(primary);
    secondary.Release();
    Reject<std::logic_error>([&] { secondary.Begin(); }, "Released buffer accepted recording.");
}

void SubmissionRejectsWrongDevicesFamiliesAndStates()
{
    std::vector<std::string> events;
    TestLogicalDevice device(nullptr, "test", events), foreign(nullptr, "foreign", events);
    auto& queue = dynamic_cast<TestQueue&>(*device.getQueues().front());
    auto& pool = device.CreateCommandPool({});
    auto& buffer = pool.Allocate();
    QueueSubmitInfo submit{};
    submit.commandBuffers = {&buffer};
    Reject<std::invalid_argument>([&] { queue.Submit(submit); }, "Queue accepted an initial buffer.");
    buffer.Begin(); buffer.End();
    auto& fence = device.CreateFence();
    queue.Submit(submit, &fence);
    Check(queue.getSubmissionCount() == 1 && fence.Wait(0), "Submission did not reach the backend.");
    Reject<std::invalid_argument>([&] { queue.Submit(submit, &fence); }, "Queue accepted a signaled fence.");
    fence.Reset();
    Check(!fence.Wait(0), "Fence timeout was not reported.");
    auto& foreignFence = foreign.CreateFence();
    Reject<std::invalid_argument>([&] { queue.Submit(submit, &foreignFence); }, "Queue accepted a foreign fence.");
    auto& secondary = pool.Allocate(CommandBufferLevel::Secondary);
    secondary.Begin(); secondary.End();
    submit.commandBuffers = {&secondary};
    Reject<std::invalid_argument>([&] { queue.Submit(submit); }, "Queue directly submitted a secondary buffer.");
    auto& foreignBuffer = foreign.CreateCommandPool({}).Allocate();
    foreignBuffer.Begin(); foreignBuffer.End();
    submit.commandBuffers = {&foreignBuffer};
    Reject<std::invalid_argument>([&] { queue.Submit(submit); }, "Queue accepted a foreign buffer.");
    CommandPoolProperties wrongFamily{}; wrongFamily.familyIndex = 7;
    Reject<std::invalid_argument>([&] { device.CreateCommandPool(wrongFamily); }, "Pool accepted an unavailable family.");
    TestQueue differentFamily(&device, events, 1);
    submit.commandBuffers = {&buffer};
    Reject<std::invalid_argument>([&] { differentFamily.Submit(submit); }, "Queue accepted a buffer from another family.");
    queue.Release();
    Reject<std::logic_error>([&] { queue.Submit(submit); }, "Released queue accepted a submission.");
}

void SemaphoreOperationsAndSubmissionValuesAreValidated()
{
    std::vector<std::string> events;
    TestLogicalDevice device(nullptr, "test", events), foreign(nullptr, "foreign", events);
    auto& binary = device.CreateSemaphore();
    Reject<std::logic_error>([&] { binary.Signal(1); }, "Host signal accepted a binary semaphore.");
    Reject<std::logic_error>([&] { binary.Wait(1, 0); }, "Host wait accepted a binary semaphore.");
    Reject<std::invalid_argument>([&] { device.CreateSemaphore({SemaphoreType::Binary, 1}); }, "Binary initial value accepted.");
    auto& timeline = device.CreateSemaphore({SemaphoreType::Timeline, 2});
    Check(timeline.GetValue() == 2 && timeline.Wait(2, 0) && !timeline.Wait(3, 0), "Timeline counter/wait is incorrect.");
    timeline.Signal(3);
    Reject<std::invalid_argument>([&] { timeline.Signal(3); }, "Timeline counter did not increase.");
    auto& queue = *device.getQueues().front();
    QueueSubmitInfo submit{};
    submit.waitSemaphores = {{&timeline, PipelineStage::AllCommands, 3}};
    submit.signalSemaphores = {{&timeline, 4}};
    queue.Submit(submit);
    submit.signalSemaphores.front().value = 3;
    Reject<std::invalid_argument>([&] { queue.Submit(submit); }, "Invalid timeline signal accepted.");
    submit.signalSemaphores.clear();
    submit.waitSemaphores = {{&binary, PipelineStage::None, 0}};
    Reject<std::invalid_argument>([&] { queue.Submit(submit); }, "Wait without stages accepted.");
    submit.waitSemaphores.front().stages = PipelineStage::Host;
    Reject<std::invalid_argument>([&] { queue.Submit(submit); }, "Host stage accepted for a submission wait.");
    submit.waitSemaphores = {{&binary, PipelineStage::Transfer, 1}};
    Reject<std::invalid_argument>([&] { queue.Submit(submit); }, "Binary counter value accepted.");
    auto& foreignSemaphore = foreign.CreateSemaphore();
    submit.waitSemaphores = {{&foreignSemaphore, PipelineStage::AllCommands, 0}};
    Reject<std::invalid_argument>([&] { queue.Submit(submit); }, "Foreign semaphore accepted.");
    timeline.Release();
    Reject<std::logic_error>([&] { timeline.GetValue(); }, "Released semaphore counter remained accessible.");
}

void DeviceOwnsAndReleasesCommandAndSynchronizationResources()
{
    std::vector<std::string> events;
    TestLogicalDevice device(nullptr, "test", events), foreign(nullptr, "foreign", events);
    auto& pool = device.CreateCommandPool({});
    pool.Allocate();
    auto& fence = device.CreateFence(true);
    device.CreateSemaphore();
    Reject<std::invalid_argument>([&] { foreign.DestroyResource(fence); }, "Foreign resource destruction accepted.");
    device.Release();
    Check(events == std::vector<std::string>{"command buffer released", "command pool released", "fence released",
        "semaphore released", "queue released", "device released"}, "Device released resources in the wrong order.");
    device.Release();
    Reject<std::logic_error>([&] { device.CreateFence(); }, "Released device created a resource.");
    auto& independentFence = foreign.CreateFence();
    foreign.DestroyResource(independentFence);
    Check(events.back() == "fence released", "Explicit resource destruction did not release the resource.");
}

void RunCommandTests()
{
    RecordingAndPoolResetRespectBufferState();
    SubmissionRejectsWrongDevicesFamiliesAndStates();
    SemaphoreOperationsAndSubmissionValuesAreValidated();
    DeviceOwnsAndReleasesCommandAndSynchronizationResources();
}
