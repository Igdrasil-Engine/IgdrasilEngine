---
title: Triangle in a window
order: 1
tags: [Bifrost, rendering, examples]
related-api:
  - bifrost.FrameLoop
  - bifrost.GraphicsPipeline
  - bifrost.Shader
---

The standalone native example is in `Bifrost/Examples/Triangle`. It draws a
triangle with interpolated red, green and blue vertices on a dark background.
The window is resizable and remains open until closed.

## Build and run

Requirements: Windows x64, MSVC v142 with Windows SDK, Vulkan SDK containing
`glslangValidator`, GLFW Win64 `lib-vc2019`, and a Vulkan 1.3 graphics device
supporting dynamic rendering and presentation. The project uses `VULKAN_SDK`
when set and otherwise the repository's installed SDK path. Override
`VulkanSdkDir` and `GlfwSdkDir` through MSBuild when needed.

From the repository root in a Visual Studio developer PowerShell:

```powershell
MSBuild.exe Bifrost/Examples/Triangle/BifrostTriangle.vcxproj /p:Configuration=Debug /p:Platform=x64
& ./artifacts/BifrostTriangle/Debug/bin/BifrostTriangle.exe --validation
```

The `.vcxproj` can also be opened directly in an IDE. Shaders are compiled to
SPIR-V by custom build steps and placed beside the executable. Shader lookup
uses the executable directory, so launching from another working directory works.
GLFW is linked statically; no GLFW DLL copy is needed for this example.

```powershell
# Render a bounded number of frames and exit.
& ./artifacts/BifrostTriangle/Debug/bin/BifrostTriangle.exe --validation --frames 120
# Also exercise resize, minimize, restore and swapchain recreation.
& ./artifacts/BifrostTriangle/Debug/bin/BifrostTriangle.exe --smoke-test
```

`--validation` requests both the Khronos validation layer and synchronization
validation and fails explicitly if they are unavailable. Errors reported through
the existing Bifrost logging callback make the process return a nonzero exit code,
including errors during shutdown. A bounded run times out after 30 seconds rather
than retrying indefinitely. Without `--validation`, the sample does not require
validation layers. Release x64 is also available in the project.

## Code path

`Examples/Common/Bootstrap.cpp` chooses the Vulkan adapter and enables its required capabilities.
Its public helper interface returns Core Bifrost objects. `Triangle.cpp` performs
rendering through Bifrost; it contains no Vulkan types or native Vulkan commands.
The current native C++ classes are not exported by the DLL as a complete public
ABI, so the example compiles the Core and Vulkan sources into its own executable,
following the native test project's approach. It does not change the C# wrapper.

1. Create `Window`, `LogicalDevice`, `SwapChain` and its `FrameLoop`.
2. Load two opaque `ShaderProperties` with `codeFormat = "spirv"`. The selected
   adapter interprets the compiled representation.
3. Create an empty `PipelineLayout` and a `GraphicsPipeline` whose color format
   matches the acquired frame. The vertex shader generates its three vertices
   from `gl_VertexIndex`, so vertex buffers and descriptors are unnecessary.
4. Call `Window::Update`, then `BeginFrame`. A window update may close the window
   and release its swapchain; check `getIsClosed()` before using borrowed handles.
5. Transition the acquired image from `frame.previousLayout` to
   `ColorAttachmentOptimal`, begin rendering, bind the pipeline, set viewport and
   scissor from the frame dimensions, call `Draw(3)`, and end rendering.
6. Transition to `PresentSource` and call `EndFrame`; the frame loop owns command
   recording completion, submission, semaphores/fences and presentation.

Retry/suspended frames briefly sleep while continuing to pump window events.
The frame loop recreates the swapchain after resize. Dynamic viewport and scissor
follow its new size; a changed surface format rebuilds the pipeline after waiting
for the device. Recording exceptions cancel the acquired frame before unwinding.
Normal exit drains the GPU before destroying dependent resources.

The bootstrap enables presentation fences when supported. Otherwise the sample
uses the baseline path described in [frame synchronization](../../frames/index.md).
Its specification-level shutdown limitation still applies.

If RTSS is running, exclude **BifrostTriangle.exe** with **Application detection
level = None**, or close RTSS during validation. Its injected hook can add storage
usage to the sRGB swapchain and cause unrelated validation errors; see the
[RTSS diagnosis](../../frames/index.md#rtss-interference-with-validation).

The implementation and documentation were AI-assisted.

## Verification

Debug x64 was built and visually checked. `--smoke-test` completed 120 frames
including resize/minimize/restore, and `--validation --frames 8` completed with
zero validation or synchronization-validation errors with RTSS closed. Normal
window close was also checked. The Vulkan-enabled native suite passed, including
a regression check that the Vulkan12/Vulkan13 Query API collectors retain their
results in the caller's feature set.
