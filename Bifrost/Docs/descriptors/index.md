---
title: Views, samplers and descriptors
order: 4
---

# Ownership

Logical devices own `ImageView`, `BufferView`, `Sampler`, `DescriptorSetLayout`
and `DescriptorPool`. A pool owns its `DescriptorSet` objects. Factories return
borrowed references to backend-specific implementations through Bifrost interfaces.
Resource objects cannot be copied or moved.

Views register dependencies on their image/buffer. Releasing or destroying the
parent releases native views first, then the resource and its allocation. Released
view wrappers remain owned by the device until `DestroyResource()` or device
release; `getImage()`/`getBuffer()` then return null. Destroying a view independently
unregisters it from its parent.

Sets register dependencies on their layouts. Layout release releases all dependent
sets before destroying the native layout. These released wrappers remain in the
pool until Free/Reset/pool release, but no longer consume its capacity.

Descriptor payloads are borrowed, not retained. Keep referenced buffers, views and
samplers alive until all submissions finish. Releasing a payload invalidates the
corresponding descriptor contents; rewrite before reuse. Updating a set or freeing
its resources can also invalidate existing command recordings as specified by
the backend. No descriptor update is allowed while the set is pending on the GPU.

# Image and buffer views

`ImageViewProperties` selects image, view type, format, component mapping and
mip/layer/aspect range. Undefined format inherits the image's format. Mutable
formats are not enabled, so explicit formats must match the image. Supported types
are 1D/2D/3D, 1D/2D arrays, cube and cube arrays. Cube views require an image created
with `cubeCompatible=true`, square extent and at least six layers. Cube-array views
also require `imageCubeArray` in the logical device's enabled features.

```cpp
#include "Bifrost/Core/Images/ImageView.h"

bifrost::ImageViewProperties properties{};
properties.image = &image;
properties.subresource.aspects = bifrost::ImageAspect::Color;
auto& view = device.CreateImageView(properties);
```

Images require shader or attachment usage. Non-array views select one layer;
depth/stencil and input-attachment views require identity swizzles. 2D views of 3D
images and reinterpretation through mutable formats are not implemented.

Buffer views represent formatted texel buffers. Specify buffer, format, byte offset
and range; WholeSize selects the remainder. The buffer must have UniformTexel or
StorageTexel usage. The backend checks format features, texel alignment, device
offset alignment and maximum element count. Supported formats follow the
uncompressed color formats recognized by CopyTexelSize.cpp.

# Samplers

`SamplerProperties` specifies min/mag/mipmap filters, address modes, LOD range and
bias, comparison operation, border color, anisotropy and normalized coordinates.
Defaults use linear filtering and repeat addressing. Samplers do not own images.

Anisotropy requires `samplerAnisotropy` enabled at device creation and a supported
maximum. MirrorClampToEdge requires `samplerMirrorClampToEdge`. Unnormalized
coordinates require equal min/mag filters, nearest mip filtering, zero min/max LOD,
clamp U/V addressing and disabled anisotropy/comparison. Shader-side constraints
on image dimensions and sampler instructions remain the caller's responsibility.

# Layouts, pools and sets

Bindings specify a unique binding number, descriptor type, array count and Bifrost
`ShaderStageFlags`. Input attachments are fragment-only. The initial API supports
all eleven classic descriptor types: sampler, combined/sampled/storage image,
uniform/storage texel buffer, uniform/storage buffer, their dynamic forms, and
input attachment. Empty layouts are permitted.

```cpp
#include "Bifrost/Core/Descriptors/DescriptorSetLayout.h"
#include "Bifrost/Core/Descriptors/DescriptorPool.h"

bifrost::DescriptorSetLayoutProperties layoutProperties{};
layoutProperties.bindings = {
    {0, bifrost::DescriptorType::UniformBuffer, 1, bifrost::ShaderStageFlags::Vertex},
    {1, bifrost::DescriptorType::CombinedImageSampler, 1, bifrost::ShaderStageFlags::Fragment}
};
auto& layout = device.CreateDescriptorSetLayout(layoutProperties);
bifrost::DescriptorPoolProperties poolProperties{};
poolProperties.maxSets = 2;
poolProperties.sizes = {
    {bifrost::DescriptorType::UniformBuffer, 2},
    {bifrost::DescriptorType::CombinedImageSampler, 2}
};
auto& pool = device.CreateDescriptorPool(poolProperties);
auto& set = pool.Allocate(layout);
```

Pools enforce maxSets and the total capacity of each descriptor type. Duplicate
type capacities are added with overflow checks. Free/set release restores capacity.
`pool.Reset()` releases and destroys all wrappers, resets the native pool and
invalidates every borrowed set reference. Set release leaves a released wrapper
until Free/Reset, and is idempotent. Vulkan pools enable individual descriptor-set
freeing; RAII sets are freed before native pool reset/destruction. Destruction
waits for device idle using the same conservative policy as other Bifrost resources.

# Updating descriptors

`DescriptorWrite` selects a binding and starting array element. Its type is inferred
from the layout. Supply exactly one category: buffers, images, or texel buffer
views. Writes stay inside one binding; consecutive-binding spill is rejected.

```cpp
bifrost::DescriptorWrite uniform{};
uniform.binding = 0;
uniform.buffers = {{&uniformBuffer, 0, 64}};
bifrost::DescriptorWrite texture{};
texture.binding = 1;
texture.images = {{&sampler, &view, bifrost::ImageLayout::ShaderReadOnlyOptimal}};
set.Update({uniform, texture});
```

Buffer descriptors require Uniform/Storage usage, valid ranges and device offset/
range limits. Dynamic descriptor offsets will be supplied at binding time when
pipeline layouts are introduced. Texel descriptors require a compatible view usage.
Image descriptors check usage, one selected aspect, sampler presence and expected
layout. Storage images require General and identity swizzles. Sampled/input images
accept General, ShaderReadOnlyOptimal, or DepthStencilReadOnlyOptimal for depth/
stencil views. Updating descriptors does not transition layouts.

The API rejects foreign/released resources and malformed payloads before native
updates. Vulkan payload arrays remain alive for the entire native update call.
Unwritten array elements remain uninitialized and must not be used by shaders.

[Pipeline layouts and command binding](../pipelines/index.md) now support these
sets, including dynamic offsets. Immutable samplers, descriptor copies/templates, push descriptors,
descriptor indexing, variable counts and update-after-bind are not implemented.

# Tests

The native target runs seventeen scenarios, including view dependency order,
sampler validation, pool capacity/reuse, descriptor arrays, range/type/device
validation and layout/set lifetime. The optional Vulkan target creates and updates
all eleven descriptor types, performs partial array writes, Free/Reset/reallocation,
cube/array view creation and parent destruction under validation. It does not yet
exercise shader consumption of descriptors. See [commands](../commands/index.md)
for test-mode configuration.

The implementation, tests and documentation were AI-assisted.
