---
title: Shaders, pipeline layouts and execution
order: 5
---

# Core descriptions and adapters

Core Bifrost describes shader representations, resource layouts, pipeline state
and rendering/compute operations without native graphics API types. The adapter
interprets those descriptions, checks API features/limits, creates native objects
and records the actual work. The current Vulkan adapter implements graphics with
dynamic rendering; Core has no Vulkan version checks or SPIR-V parser.

The current vcxproj builds Core and adapters together. This is an interface/source
boundary, not yet a split into separately linked Core/Vulkan/OpenCL libraries.

# Preparing and creating shaders

`ShaderProperties` contains opaque bytes and a codeFormat identifier. Core only
requires nonempty data. The adapter declares preferred representations through
`GetShaderCodeFormats()`; Vulkan currently declares `spirv`. An empty codeFormat
means adapter-native data. Vulkan alone validates SPIR-V header/instruction bounds
and checks entry-point names/execution models. This is not full SPIR-V validation.

`ShaderPreparer` is a device/pipeline-independent hook for your custom shader
format, preprocessing, translation or recompilation. A request carries the input,
output format, stage, entry point and definitions. Format identifiers are opaque
to Core: a preparer may produce SPIR-V, HLSL, GLSL or another representation.

```cpp
// Your implementation decides how to translate its input representation.
bifrost::ShaderPreparationRequest request{};
request.input = customShader;
request.outputFormat = "glsl";
auto prepared = preparer.Prepare(request); // No device or pipeline required.

request.outputFormat.clear();
auto& shader = device.CreateShader(preparer, request);
// Empty outputFormat requests the selected adapter's preferred representation.
```

No translator for the engine's custom format is implemented by this change; its
syntax and semantics remain the responsibility of the connected preparer. The
GPU test uses the installed SDK's glslang tool to prepare GLSL fixtures separately.

`ShaderStage` selects a shader, stage, owned entry-point string and specialization
constant byte values. Duplicate constant ids and empty values are rejected.
Graphics currently accepts vertex and fragment stages; compute requires compute.
Native shader modules may be destroyed after successful pipeline creation; they
are not retained as pipeline lifetime dependencies.

# Pipeline layout and lifetime

`PipelineLayoutProperties` supplies descriptor set layouts in set-index order and
push constant ranges. Layouts retain dependencies on descriptor layouts; pipelines
depend on their pipeline layout. Releasing a parent releases dependent native
objects first. The device owns all returned wrappers.

Push ranges require nonzero sizes, four-byte alignment and unique stage masks.
The initial implementation rejects overlapping byte ranges, even for different
stages. The adapter checks bound-set and push-constant device limits. Layouts keep
value snapshots of their binding/push-range signatures for compatibility checks.

```cpp
bifrost::PipelineLayoutProperties layoutProperties{};
layoutProperties.setLayouts = {&descriptorLayout};
layoutProperties.pushConstants = {{bifrost::ShaderStageFlags::Compute, 0, 4}};
auto& layout = device.CreatePipelineLayout(layoutProperties);
bifrost::ComputePipelineProperties compute{};
compute.layout = &layout;
compute.stage.shader = &shader;
auto& pipeline = device.CreateComputePipeline(compute);
```

# Binding and dispatch

```cpp
commands.Begin();
commands.BindPipeline(pipeline);
commands.BindDescriptorSets(bifrost::PipelineBindPoint::Compute, layout, 0, {&set}, dynamicOffsets);
commands.PushConstants(layout, bifrost::ShaderStageFlags::Compute, 0, pushBytes);
commands.Dispatch(groupCountX, groupCountY, groupCountZ);
commands.End();
```

Bind a pipeline before descriptor sets. All declared nonempty set slots must be
bound before draw/dispatch; the current wrapper conservatively requires them even
when a shader does not use a slot. Pipeline binds reset this wrapper's descriptor
binding tracking. Compatible set layouts match binding numbers, types, counts and
stage flags. Prefix compatibility includes push ranges. Rebinding through a layout
with incompatible higher slots invalidates the affected tracked bindings.

Dynamic offsets follow set, increasing binding number and array element order.
Dynamic descriptors must be initialized before binding. Their range metadata is
copied at Update; Core checks effective bounds and the adapter checks device
alignment. Offsets do not retain payload resources. Push-constant bytes must be
aligned and covered by the supplied stage range. The caller ensures that all
shader-read constants/descriptors are initialized and keeps referenced resources
alive through execution. Releasing resources invalidates recordings as before.

# Graphics and rendering

`GraphicsPipelineProperties` supplies shader stages, layout and value state:
vertex bindings/attributes, topology/restart, rasterization/culling, depth testing,
sample count/shading, attachment formats and color blending. Viewport and scissor
are dynamic, with one of each. Optional rasterization/multisample features must be
enabled on the device. Vulkan graphics creation requires `dynamicRendering`.

```cpp
commands.BeginRendering(renderingInfo);
commands.BindPipeline(graphicsPipeline);
commands.SetViewport(viewport);
commands.SetScissor(scissor);
commands.BindVertexBuffers(0, {&vertices}, {0});
commands.BindIndexBuffer(indices, 0, bifrost::IndexType::Uint16);
commands.BindDescriptorSets(bifrost::PipelineBindPoint::Graphics, graphicsLayout, 0, {&graphicsSet});
commands.DrawIndexed(indexCount);
commands.EndRendering();
```

Rendering attachments describe views, expected layouts, load/store operations and
typed clears. Barriers and layout transitions remain explicit. Primary buffers
can begin/end rendering; secondary rendering inheritance is not implemented.
Pipeline formats and samples must match the rendering attachments. Set viewport
and scissor after BeginRendering. Draw/DrawIndexed validate required bindings;
vertex/index fetch bounds and shader interfaces still require caller correctness
and native validation. Dispatch, copies, barriers and secondary execution remain
outside rendering scopes in this version.

Tessellation/geometry/mesh stages, stencil tests, render passes/subpasses, multiview,
attachment resolves, pipeline caches/libraries, indirect execution, shader
reflection and automatic state/layout scheduling are not implemented.

# OpenCL extension point

`ExternalComputePipeline` is a separate interface for contexts that do not share
render-device command buffers and descriptor sets. `opencl::OpenCLComputePipeline`
is an explicit placeholder implementing that interface: IsAvailable returns false;
Build/SetArgument/Dispatch throw instead of simulating success.

The existing IgdrasilCompute C# library uses Silk.NET.OpenCL. A future bridge can
implement the external interface through that library, or replace the placeholder
with native C++ OpenCL while preserving the contract. No C# bridge, OpenCL runtime
activation, kernel argument marshalling or Vulkan/OpenCL memory sharing is wired
up by this change. These require an explicit context/lifetime design.

# Verification

The native target runs 22 scenarios including opaque shader preparation, pipeline
dependencies, layout compatibility, dynamic offsets, push ranges, rendering state
and explicit OpenCL unavailability. Optional Vulkan tests compile GLSL fixtures,
dispatch a specialized compute shader with dynamic storage offset and push data,
read 64 results, then perform an indexed draw using a uniform descriptor and
compare all 64 image pixels. Validation and synchronization validation are enabled
when available. See [commands](../commands/index.md) for the test build switches.

The implementation, tests and documentation were AI-assisted.
