---
title: Rotating textured cube
order: 2
tags: [Bifrost, rendering, examples, descriptors]
related-api:
  - bifrost.Buffer
  - bifrost.Image
  - bifrost.DescriptorSet
  - bifrost.FrameLoop
---

`Bifrost/Examples/Cube` draws a rotating cube with a checkerboard texture,
perspective, directional lighting and a depth buffer. It uses Bifrost buffers,
images, barriers, descriptors and commands. Native adapter selection is shared
with the triangle in `Examples/Common/Bootstrap.cpp`.

## Build and run

Requirements and SDK overrides are the same as the [triangle example](../triangle/index.md).
The selected device also needs D32 float depth attachments and RGBA8 sRGB sampling.
From the repository root in a Visual Studio developer PowerShell:

```powershell
MSBuild.exe Bifrost/Examples/Cube/BifrostCube.vcxproj /p:Configuration=Debug /p:Platform=x64
& ./artifacts/BifrostCube/Debug/bin/BifrostCube.exe --validation
```

The window keeps rendering until closed. `--frames 120` limits the run, while
`--smoke-test` enables validation and synchronization validation and checks 120
frames with resize/minimize/restore. A bounded run has a 30-second deadline.
Error logs, including shutdown errors, produce a nonzero exit status.

Shader custom build steps produce `cube.vert.spv` and `cube.frag.spv` beside the
executable. The loader resolves that directory independently of the working
directory. The checkerboard is generated on the CPU; external texture files and
image-loading libraries are unnecessary. GLFW is linked statically.

If RTSS is running, set **Application detection level = None** for
**BifrostCube.exe**, or close RTSS for validation. Each example is a separate
executable and needs its own exclusion. See the [RTSS diagnosis](../../frames/index.md#rtss-interference-with-validation).

## Resources and shader bindings

`CubeResources.cpp` contains the resource creation and draw commands;
`Cube.cpp` drives the window and frame loop.

| Resource | Content / binding |
| --- | --- |
| Vertex buffer | 24 vertices: position (`vec3`), UV (`vec2`), normal (`vec3`), stride 32 bytes |
| Index buffer | 36 `uint16` indices; two triangles per face |
| Uniform buffer per frame slot | Set 0, binding 0, vertex stage: model, view and projection matrices |
| Texture, view and sampler | 64×64 RGBA8 sRGB checkerboard, one mip, linear filtering |
| Combined image/sampler descriptor | Set 0, binding 1, fragment stage |
| Depth image/view per frame slot | D32 float, clear depth 1, less comparison with depth writes enabled |

The six faces have independent UVs and normals. Geometry and texture bytes share
a temporary host-visible staging buffer. Bifrost copy commands upload the vertex
and index buffers and the texture into device-local memory. Transfer barriers
make geometry available for vertex/index input and transition the texture to
`ShaderReadOnlyOptimal`. The upload fence is waited before staging resources and
the temporary command pool are destroyed.

`CubeMatrices` stores three column-major `mat4` values using the shader's std140
layout (192 bytes). The model rotates about two axes using elapsed real time.
The camera looks along negative Z; the perspective matrix uses zero-to-one depth
and the current Vulkan target's framebuffer Y convention. Model rotation has no
nonuniform scaling, so transforming normals with `mat3(model)` is sufficient.

## Frames and lifetime

Two frame slots each own a uniform buffer, descriptor set and depth attachment.
After `BeginFrame` has waited for a slot's preceding submission, that slot's
matrices are mapped, copied, flushed and unmapped. A host-to-vertex-shader barrier
precedes the draw. Another slot's GPU submission can keep reading its own uniform
buffer. Descriptor sets are written once and reused; they are not updated while
in flight.

The frame's color image and the slot's depth image transition to attachment
layouts, then commands bind the pipeline, vertex/index buffers and descriptor
set, and call `DrawIndexed(36)`. The color image transitions to `PresentSource`
before `EndFrame` submits and presents it. Depth contents are cleared every frame.

Resize updates the projection aspect ratio and viewport/scissor. A changed
swapchain generation or extent drains the device and rebuilds both depth targets.
A color-format change also rebuilds the graphics pipeline. Resources are released
after GPU completion in dependency order; the descriptor pool releases its sets
before buffers, image views and samplers are destroyed. Window-close handling
does not access released swapchain/frame-loop references.

The shared bootstrap enables presentation fences when available. The baseline
presentation-lifetime limitation documented in [frames](../../frames/index.md)
still applies when that extension is unavailable. The example compiles Core and
the Vulkan adapter into its own executable, as the triangle and native tests do.

## Verification

Debug x64 was built and the textured cube was visually checked in different
orientations. Normal window close completed successfully. Both cube and triangle
completed their 120-frame smoke runs with resize/minimize/restore and zero errors
from validation and synchronization validation.

The implementation and documentation were AI-assisted.
