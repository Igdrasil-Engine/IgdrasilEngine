---
title: Bifrost Forge
order: 7
tags: [Bifrost, Forge, rendering]
related-api:
  - bifrost.forge.RenderContext
  - bifrost.forge.RenderWindow
  - bifrost.forge.Frame
  - bifrost.forge.Material
---

Forge is Bifrost's built-in high-level C++ rendering module, in `Bifrost/Forge`.
It owns render-resource uploads, uniforms, descriptors, pipeline reuse, depth
attachments and frame scheduling behind mesh/material/view/draw operations.
Engine objects, ECS extraction, asset loading, editor integration and C# bindings
belong to callers. The module contains no native Vulkan or GLFW calls.

## First working interface

Include `Bifrost/Forge/Forge.h`. Adapter composition supplies an initialized
`RenderBackend` and a factory returning one of that backend's logical devices.
The factory is called when the first window surface is available. The examples
use `Examples/Common/Bootstrap` for this setup.

```cpp
namespace forge = bifrost::forge;
forge::RenderContext context(examples::CreateBackend(validation), examples::CreateDevice);
auto window = context.OpenWindow();
auto mesh = context.CreateMesh(meshData);
auto texture = context.CreateTexture(textureData);
auto material = context.CreateMaterial(shaderDescription);
material.SetTexture(texture);

forge::RenderView camera;
camera.view.values[14] = -5;
while (window.Update())
{
    auto frame = window.BeginFrame();
    if (!frame) continue; // Interactive hosts should yield/wait on retry or minimize.
    frame.SetView(camera);
    frame.Draw(mesh, material, worldTransform);
    frame.Present();
}
```

`OpenWindow` avoids a collision with the Win32 `CreateWindow` macro. Frame methods
collect draw requests; recording into Bifrost command buffers starts at `Present`.
The first pass is opaque, indexed, perspective rendering to a window, with a depth
buffer. Draw order is preserved. A frame with no draws still clears its target.

All operations are single-threaded and externally serialized. Create a window
before resources so the selected presentation device and graphics queue exist.
Additional windows share that device and queue; the adapter validates surface
compatibility. Resource handles from different contexts cannot be mixed.

## Resource and material contract

- `MeshData` contains `Vertex` values (position vec3, UV vec2, normal vec3; stride
  32 bytes) and uint32 triangle-list indices. Creation copies and uploads data.
- `TextureData` contains tightly packed RGBA8 pixels. The initial texture path
  uses one mip, optional sRGB interpretation, linear filtering and repeat
  addressing. Creation performs a synchronous staged upload.
- `MaterialDescription` supplies opaque vertex and fragment `ShaderProperties`.
  The adapter interprets the representation. The example uses compiled SPIR-V.
- `Material` is an instance with a base-color texture and a four-component tint.
  Set its texture before drawing. Copies of a material handle refer to the same
  instance; create another material for independent parameters.
- `RenderView` contains a column-major view matrix and perspective settings.
  Forge derives projection aspect from the acquired image and handles resize.

The initial shader convention is explicit:

| Binding | Payload |
| --- | --- |
| Vertex locations 0, 1, 2 | position, UV, normal |
| Set 0, binding 0, vertex and fragment stages | std140 model/view/projection mat4, then vec4 tint; 208 bytes |
| Set 0, binding 1, fragment stage | combined image/sampler for base color |

Projection uses zero-to-one depth, negative camera Z and downward framebuffer Y.
The current pass uses a D32 float depth attachment, less comparison, depth writes,
no culling and no blending. The selected adapter must support these formats and
operations. Pipelines are cached per material and target color format.

The vertex contract, single texture binding and window target form the first
implementation's scope. Extensible material schemas, offscreen targets, custom
passes, transparency and asynchronous upload can extend the same module later.
The C# binding in `BifrostWrapper/Forge` uses the versioned C ABI in
`Interop/Forge`. See [Bifrost Forge from C#](../../../BifrostWrapper/Docs/forge/index.md).
The native sources remain included in Bifrost alongside Core and the adapters.

## Frames and ownership

Mesh, texture and material objects are copyable handles. A draw snapshots its
transform, material tint and texture reference. Later material changes affect
subsequent draws. Snapshots are held through GPU submission and retained per frame
slot until `BeginFrame` has waited for that slot's preceding work. This permits
dropping application handles after queuing a draw, without destroying resources
still used by the GPU.

Each slot owns reusable uniform buffers and a descriptor pool. Descriptor
dependencies are reset before the preceding frame's retained handles are released.
Pool/uniform capacity grows with the number of draw requests. Each slot also owns
a depth attachment. Resize drains the device and replaces depth attachments;
uniform and descriptor slots remain managed internally.

`Frame` and `RenderWindow` are move-only. An unfinished frame cancels on destruction
without throwing. Explicit `Cancel()` is also available. Empty/stale frames,
double presentation, nested acquisition, invalid cameras and updating a window
with an active frame fail explicitly. Close cancels an active frame, drains the
GPU and releases presentation resources.

Destroying a context closes its associated windows. Surviving resource handles
keep the internal device session alive until their last reference is released;
surviving window/frame handles become inactive. The device backend is shut down
after the remaining resources are destroyed. Backend completion failures during
no-throw cleanup are reported through Bifrost's existing logging callback.

Baseline WSI presentation-lifetime constraints still apply when the adapter lacks
presentation fences; see [frame synchronization](../frames/index.md).

## Example and verification

Build from the repository root in a Visual Studio developer PowerShell:

```powershell
MSBuild.exe Bifrost/Examples/ForgeCube/BifrostForgeCube.vcxproj /p:Configuration=Debug /p:Platform=x64
& ./artifacts/BifrostForgeCube/Debug/bin/BifrostForgeCube.exe --validation
& ./artifacts/BifrostForgeCube/Debug/bin/BifrostForgeCube.exe --smoke-test
```

SDK paths and prerequisites follow the [triangle example](../examples/triangle/index.md).
The procedural cube data and compiled shader loading belong to the example.
`--smoke-test` exercises 120 frames, resize/minimize/restore, empty frames, growing
draw counts, automatic cancellation, frame moves, temporary mesh/material/texture
handles, parameter snapshots, cross-context rejection, invalid calls and context
shutdown while window/frame/resource handles survive. Validation and synchronization
validation remain enabled through resource destruction.

The module and example were built in Debug x64, including Forge in the main
`Bifrost.dll`. The 120-frame smoke run passed with zero validation/synchronization
validation errors. Rotation, texture, depth and normal window close were visually
checked. The existing 27-scenario native Vulkan-enabled suite also passed.

If RTSS is active, exclude `BifrostForgeCube.exe` or close RTSS for validation;
see the [RTSS diagnosis](../frames/index.md#rtss-interference-with-validation).

The implementation and documentation were AI-assisted.
