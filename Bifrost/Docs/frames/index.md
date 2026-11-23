---
title: Frame acquisition, presentation and resize
order: 6
---

# Contract and ownership

Core Bifrost exposes `SwapChain`, neutral acquire/present statuses and a
swapchain-owned `FrameLoop`. The Vulkan adapter handles WSI results, native queues,
swapchain images, semaphores and optional presentation fences. Core/Frames does
not include Vulkan or GLFW types.

Create a swapchain through `window.getBackendWindowData()->CreateSwapChain(device,
properties)`. Properties select graphics/present queues, preferred image count and
vertical sync. Null queues let the Vulkan adapter choose compatible enabled queues.
Different graphics/present families use concurrent image sharing in that adapter.
VSync chooses FIFO; otherwise the adapter prefers mailbox/immediate when supported.
This setting is independent of the default GLFW/OpenGL swap-interval setting.

The window owns its swapchains; each swapchain owns its frame loop and borrowed
image/view wrappers. `DestroySwapChain()` explicitly removes one. Device release,
window close and backend shutdown release the frame loop before presentation
resources. Swapchain images report `getIsExternal()==true` and have no independently
owned allocation; `getMemory()` rejects access. Views are destroyed before their
images. Imported image wrappers never call vkDestroyImage for swapchain handles.

# Recording a frame

```cpp
#include "Bifrost/Core/Frames/FrameLoop.h"
#include "Bifrost/Core/Commands/CommandBuffer.h"

auto& swapchain = window.getBackendWindowData()->CreateSwapChain(device);
auto& frames = swapchain.CreateFrameLoop(); // Two frames in flight by default.
auto next = frames.BeginFrame();
if (next.status == bifrost::FrameStatus::Ready)
{
    auto& frame = next.frame;
    // The command buffer is already recording.
    // Transition frame.image, render using frame.view, then transition to PresentSource.
    frames.EndFrame(frame); // Ends recording, submits and presents.
}
```

FrameContext supplies slot/image indices, target dimensions/format, generation,
serial number, command buffer, Image and ImageView. `previousLayout` is Undefined
for a new image and PresentSource after presentation. The renderer supplies explicit
barriers and rendering commands; FrameLoop does not infer image state or create
pipelines. A typical clear/draw frame transitions to ColorAttachmentOptimal, begins
and ends rendering, then transitions to PresentSource before EndFrame.

EndFrame owns the final command-buffer End; callers must finish rendering scopes
but must not end or submit the primary buffer independently. Stale contexts, nested
BeginFrame and recreation while an image is acquired are rejected. Do not mix
manual acquire/present with the frame loop or externally free its internal resources.
FrameContext handles are borrowed only for their current frame. Presentation and
queue recording must be externally serialized.

# Synchronization

Each frame slot owns a pool, primary buffer, binary acquisition semaphore, submit
fence and acquisition fence. BeginFrame waits before reusing a slot and resets its
pool. Fence reset for submission occurs only when commands are ready to submit;
timeouts/out-of-date acquisition do not strand an unsignaled submit fence.

Render-finished semaphores are allocated per swapchain image and indexed by the
acquired image, rather than by the frame slot. Submissions wait for acquisition at
AllCommands before image access. Per-image fences also track prior render work.
The acquisition fence ensures acquisition resources can be safely cleaned up even
if recording or submission fails. A failed submit faults the loop; it is never
silently reused or waited on as a successful submission.

`CancelFrame()` discards recording, consumes acquisition in a submission and
returns the image for presentation. Canceled image contents are unspecified.
It also permits orderly cleanup if the caller abandons an active frame. After a
fatal submit/acquire setup exception, destroy the faulted swapchain and rebuild it;
do not just create another loop while images remain acquired. Device-lost errors
still require device/backend recovery.

# Resize and unavailable targets

BeginFrame compares the native framebuffer size without replacing the application's
GLFW callbacks. Resize requests and suboptimal/out-of-date results trigger recreation
on a subsequent BeginFrame. `RequestRecreation()` also allows an explicit request.
The helper drains render/presentation work before replacing per-image synchronization
and image/view wrappers. Successful recreation advances generation; the result's
`recreated` flag lets the renderer rebuild dependent targets/pipelines as needed.
All old image/view/context handles become invalid at recreation.

Zero framebuffer size or an iconified window returns Suspended without acquisition.
Retry means acquisition timed out/not-ready; RecreateRequired means retry after
target recreation; SurfaceLost is terminal for this loop and requires rebuilding
the native surface/window. Applications should wait for events or schedule a later
frame on Retry/Suspended rather than spin. Poll/update the window first and stop
using frame references immediately if that update closes the window.

# Presentation completion in Vulkan

`VK_KHR_swapchain` must be explicitly enabled at logical-device creation. For
explicit presentation completion also enable the KHR or EXT swapchain-maintenance1
device extension and request the adapter feature name `swapchainMaintenance1`.
The Vulkan render backend enables available surface-maintenance dependencies.
The device checks feature support and adds its native feature structure internally.

With that feature enabled, the adapter attaches one reusable presentation fence
per image, and waits for pending presentation fences before recreation/destruction.
`SupportsPresentCompletion()` reports this capability. Set
`FrameLoopProperties::requirePresentCompletion=true` to reject adapters without it.

Without maintenance1 the baseline uses device/queue idle for recreation/shutdown.
This is the conventional unextended WSI fallback, but it has a specification-level
presentation-lifetime limitation: idle fences do not prove presentation-engine
completion. It is not advertised as equivalent to presentation fences. Khronos
documents both [per-image semaphore reuse](https://docs.vulkan.org/guide/latest/swapchain_semaphore_reuse.html)
and the [presentation fence guarantees](https://docs.vulkan.org/refpages/latest/refpages/source/VkSwapchainPresentFenceInfoKHR.html).

`RenderBackendInitProperties::enableSynchronizationValidation` enables the layer's
optional synchronization validation when normal validation is enabled. The Vulkan
backend checks availability; unsupported requested validation fails explicitly.

# Validation

Twenty-seven native scenarios cover slots versus image indices, semaphore identity,
acquire timeout/out-of-date, resize/minimize, stale tokens, cancellation, surface
loss and submit failure cleanup, alongside earlier resource/pipeline tests.

The optional Vulkan test target creates a small real window and exercises frame
presentation, cancellation, automatic resize, minimize/restore, and shutdown. It
runs a baseline variant and a strict presentation-fence variant when supported,
with validation/synchronization validation. See [commands](../commands/index.md)
for SDK paths and test-mode switches. Native sources are still built into one DLL;
this change preserves the Core/adapter source boundary without splitting projects.

Pass `--vulkan-frames-only` to the Vulkan-enabled test executable to run just the
window test. The test checks validation errors through shutdown before reporting
success. The local baseline completes 25 frames including cancellation and
resize/minimize/restore with validation and synchronization validation enabled.
The local device does not expose the presentation-fence extension, so the strict
GPU variant is skipped; its capability gate is covered by native tests.

## RTSS interference with validation

RTSS can modify the const input to `vkCreateSwapchainKHR`. An x64 hardware write
watchpoint identified `RTSSHooks64.dll` adding `TransferSrc` and `Storage` to
`imageUsage`: the adapter passed 16 (`ColorAttachment`), but the native call
returned with 25 (`ColorAttachment | Storage | TransferSrc`). The captured native
instructions were `or dword ptr [rcx+38h],1` and `or dword ptr [rax+38h],8`.
Storage usage is unsupported for the selected sRGB swapchain format, causing
swapchain and image-view validation errors. Disabling Vulkan implicit layers
alone did not prevent this injected hook.

Close RTSS for the test, or add `BifrostResourceTests.exe` to RTSS and set
**Application detection level = None**. After RTSS was closed, both the isolated
window test and the complete Vulkan-enabled suite passed with zero validation
errors. Validation remains enabled; no format substitution or error filtering is
needed in the adapter. If RTSS is restarted without a test-specific exclusion,
the errors can return.

The implementation, tests and documentation were AI-assisted.
