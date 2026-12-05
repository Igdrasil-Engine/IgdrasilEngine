---
title: Commands and synchronization
order: 2
---

# Ownership and recording

Logical devices own command pools, fences, and semaphores. Pools own their command
buffers. Factories return borrowed references to the concrete backend implementation.
Use `DestroyResource()` for individual device resources and `CommandPool::Free()`
for individual command buffers. Resource `Release()` is idempotent. Releasing a pool
destroys its buffer wrappers; releasing a device destroys all resource wrappers.

`CommandPoolProperties::familyIndex` must identify a queue family enabled on the
logical device. Pools can be transient and optionally permit individual buffer
reset. Pool reset works independently of the individual-reset option.

Buffers transition from Initial to Recording in `Begin()` and to Executable in
`End()`. Reset returns them to Initial. Secondary buffers can be executed from a
recording primary buffer on the same device and queue family. Secondary recording
currently supports commands outside render passes; render-pass/dynamic-rendering
inheritance will be added with rendering commands. The current recording API
provides lifecycle, secondary execution, copies, barriers, pipeline binding,
rendering, draw and dispatch. See [pipelines](../pipelines/index.md) for execution and
[buffers, images and memory](../memory/index.md) for copy/barrier APIs.

# Submit and wait

```cpp
#include "Bifrost/Core/Commands/CommandPool.h"
#include "Bifrost/Core/Synchronization/Fence.h"

auto* queue = device.getQueues().at(0);
bifrost::CommandPoolProperties properties{};
properties.familyIndex = queue->getFamilyIndex();
auto& pool = device.CreateCommandPool(properties);
auto& commands = pool.Allocate();
auto& completed = device.CreateFence();

commands.Begin();
// Record Bifrost copy and barrier commands here.
commands.End();

bifrost::QueueSubmitInfo submit{};
submit.commandBuffers = {&commands};
queue->Submit(submit, &completed);
if (completed.Wait(1'000'000'000ull))
{
    completed.Reset();
    commands.Reset();
}
```

A submit accepts executable primary buffers from its queue family, semaphore waits,
semaphore signals, and an optional unsignaled fence. Empty command-buffer lists
permit synchronization-only submissions. Wait stages use Bifrost `PipelineStage`
flags and are translated explicitly by the Vulkan backend. Choose stages supported
by the queue and enabled features; Host cannot be used as a submission wait stage.

Fences support status, reset, and waits with nanosecond timeouts. Wait returns false
on timeout; other native errors throw. Only reset a fence after its submission
has completed.

# Binary and timeline semaphores

Binary semaphores are the default and use zero in submission value fields. They do
not support host counter, wait, or signal operations. Signals must be matched with
waits before the semaphore is signaled again.

To create a Vulkan timeline semaphore, include `"timelineSemaphore"` in
`LogicalDeviceProperties::enabledFeatures` before device creation. Unsupported
features fail during device creation; timeline semaphore creation fails if the
feature was not enabled.

```cpp
#include "Bifrost/Core/Synchronization/Semaphore.h"

auto& progress = device.CreateSemaphore({bifrost::SemaphoreType::Timeline, 0});
bifrost::QueueSubmitInfo submit{};
submit.commandBuffers = {&commands};
submit.signalSemaphores = {{&progress, 1}};
queue->Submit(submit);
if (progress.Wait(1, 1'000'000'000ull))
    commands.Reset();
```

Timeline semaphores also expose `GetValue()` and host `Signal()`. Signal values must
increase, and a submit that both waits and signals the same timeline semaphore
must signal a greater value. Vulkan submission carries one value per wait/signal,
including zero placeholders for binary semaphores in mixed submissions.

# Synchronization contract

CPU recording state does not track pending GPU execution. Before resetting,
re-recording or re-submitting a buffer, the caller must use a fence, timeline wait,
or queue/device idle to meet Vulkan's pending-use rules. One-time-submit buffers
must be reset after their completed submission. Simultaneous use must be enabled
at Begin() when needed. Resetting/freeing secondary buffers invalidates primary
recordings that reference them; those primaries must be reset and recorded again.

The caller serializes access to a queue, its command pools, fences and timeline
signals. A pool must not be reset while any of its buffers is pending. Recording
and submission validation catches invalid local states, released resources,
different devices/families, and malformed semaphore values; it does not model
cross-queue scheduling or replace native validation.

Vulkan resource release waits for device idle before destroying native objects.
This conservative policy ensures safe destruction but may stall; frame loops
should recycle pools and synchronization objects after completion rather than
create and destroy them each frame. Device-lost errors during cleanup are logged.
No idle wait can complete if the application leaves GPU work waiting on a semaphore
that will never be signaled.

# Tests

The native test target covers recording/reset state, secondary execution, submission
validation, binary/timeline operations, ownership, and cleanup order without a GPU.
See [the resource guide](../resources/index.md) for the default test command.

For the optional GPU test, set `EnableVulkanTests=true`, `VulkanSdkDir` and
`GlfwSdkDir` when building `Bifrost/Tests/BifrostResourceTests.vcxproj` for Debug x64.
Use separate `IntDir`/`OutDir` when switching test modes. The GPU test requires a
Vulkan 1.3 graphics device. It exercises primary/secondary recording, fence completion,
binary signal/wait, pool reset, and timeline operations when supported. It enables
the Khronos validation layer when installed and fails on validation errors.

The command and synchronization implementation and tests were AI-assisted.
