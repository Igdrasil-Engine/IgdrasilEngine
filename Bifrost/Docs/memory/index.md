---
title: Buffers, images and memory
order: 3
---

# Resources and allocation

`LogicalDevice::CreateBuffer` and `CreateImage` return borrowed references to
device-owned objects. Each resource owns one dedicated `DeviceMemory` allocation.
Native buffers/images are destroyed before their memory. `Release()` is idempotent;
`DestroyResource()` removes the wrapper. Memory references and mapped pointers
become invalid when their resource or device is released/destroyed.

Allocation chooses a compatible memory type satisfying `requiredMemory`, then
prefers types matching the most `preferredMemory` flags. Required flags are never
silently dropped. Vulkan allocations are dedicated to their resource and bound
at offset zero. `getMemoryRequirements()` reports size, alignment and memory-type
compatibility. Allocation size may exceed the logical buffer size.

Individual allocations are the current policy. Suballocation, aliasing, sparse
resources, external memory and budget management are not implemented. Reuse
resources rather than allocate per frame; Vulkan limits live memory allocations.

```cpp
#include "Bifrost/Core/Buffers/Buffer.h"

bifrost::BufferProperties properties{};
properties.size = 256;
properties.usage = bifrost::BufferUsage::TransferSource;
properties.requiredMemory = bifrost::MemoryProperty::HostVisible;
properties.preferredMemory = bifrost::MemoryProperty::HostCoherent;
auto& upload = device.CreateBuffer(properties);
auto* bytes = static_cast<unsigned char*>(upload.getMemory().Map());
// Write at most properties.size bytes here.
upload.getMemory().Flush(0, properties.size);
upload.getMemory().Unmap();
```

Map covers the whole allocation and requires HostVisible memory. Double mapping
fails. Flush/Invalidate require a mapped, nonempty in-bounds range; WholeSize means
the remainder of the allocation. Vulkan rounds non-coherent ranges to atom
boundaries, clamping at allocation end. Coherent allocations need no native cache
operation. Flush publishes CPU writes; Invalidate makes completed GPU writes
visible to the CPU. Neither operation waits for GPU work. Complete conflicting
submissions before host access and discard pointers after Unmap.

# Images

`ImageProperties` describes type (1D/2D/3D), format, extent, mip levels, array layers,
samples, tiling, usage and initial layout. Initial layout is Undefined, or
Preinitialized for linear images. The Vulkan backend checks device format limits
before creation. `GetMipExtent()` and `GetAspects()` describe subresources.

Optimal image memory does not expose a linear pixel layout. Use staging buffers
and copy commands for pixels. [Views and samplers](../descriptors/index.md) provide
shader-facing representations. [Frame presentation](../frames/index.md) supplies
borrowed swapchain image wrappers; other external-memory import remains unsupported.

`Format` now lives under Core/Resources and `ImageUsageFlags` under Core/Images.
The old window header includes both for source compatibility. ImageUsageFlags are
now independent powers of two; previously sequential values overlapped. Persisted
numeric flag values must be regenerated.

# Copy commands

Recording buffers support `CopyBuffer`, `CopyBufferToImage`, `CopyImageToBuffer`
and `CopyImage`. Resources require matching transfer usage and the same device.
Regions describe byte offsets, image offsets/extents, mip levels, array layers,
and row/image pitch in texels. Zero pitch means tightly packed. A copy selects one
image aspect. For example:

```cpp
commands.CopyBuffer(upload, gpuBuffer, {{0, 0, 256}});
```

Buffer/image copies validate footprints, alignment and integer overflow. Buffer
offsets must be texel-size and four-byte aligned. Supported footprints cover
uncompressed scalar/vector and packed color formats listed in CopyTexelSize.cpp,
plus depth/stencil aspects. Compressed, multi-planar and unlisted formats are
rejected. Image copies require distinct images with matching format, type, samples
and selected aspect. Buffer copies allow a single buffer if all source/destination
ranges are disjoint. Queue-specific transfer granularity and feature-dependent
native limits remain the caller's responsibility.

# Barriers

`PipelineBarrierInfo` holds source/destination `PipelineStage` masks and global,
buffer or image barriers. These use Bifrost `AccessFlags`, optional queue-family
indices, byte ranges and image subresource ranges. UINT32_MAX ignores a family.
Ownership transfers require both family indices, matching release/acquire commands
and semaphore dependencies recorded by the caller.

```cpp
bifrost::ImageMemoryBarrier imageBarrier{};
imageBarrier.image = &image;
imageBarrier.newLayout = bifrost::ImageLayout::TransferDestinationOptimal;
imageBarrier.destinationAccess = bifrost::AccessFlags::TransferWrite;
bifrost::PipelineBarrierInfo transition{};
transition.sourceStages = bifrost::PipelineStage::TopOfPipe;
transition.destinationStages = bifrost::PipelineStage::Transfer;
transition.imageBarriers = {imageBarrier};
commands.PipelineBarrier(transition);
```

Vulkan uses ordinary pipeline barriers without requiring synchronization2. The
caller supplies compatible stages/access masks and current layouts. Bifrost does
not infer layouts, cross-queue ownership or recorded references. Keep resources
alive until submissions finish, and reset recordings after releasing referenced
resources. Release waits for device idle but cannot repair an invalid recording.

# Tests

Twelve native scenarios cover lifetime, commands, synchronization, mapping/cache
ranges, copy footprint overflow and barrier checks. The optional GPU target adds
a 320-byte round trip through a device-local buffer and two images using two mip/
array-layer regions. It compares every byte after fence completion and invalidation,
and enables synchronization validation when exposed by the installed layer. See
[commands](../commands/index.md) for test-mode configuration.

This implementation and its tests were AI-assisted.
