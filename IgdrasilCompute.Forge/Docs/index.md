---
title: Forge and OpenCL shared textures
order: 1
category: Guides
tags: [opencl, vulkan, interop]
related-api:
  - IgdrasilEngine.Engine.Runtime.GPU.Forge.OpenClForgeTexture
  - IgdrasilEngine.Engine.Runtime.GPU.ExternalImageWriteSession
---

# Direct shared-image publication

This optional adapter keeps IgdrasilCompute independent of rendering. It imports
a dedicated Vulkan RGBA8 UNORM image and two binary semaphores using OS opaque handles: Win32
NT handles on Windows, or opaque FDs on Linux. Pixels are written into the same image later sampled by Forge; this is
not a shared buffer followed by a GPU image copy, nor a CPU upload.

Rebuild and deploy Bifrost.dll (Windows) or libBifrost.so (Linux) together with the updated managed wrapper. These
additive ABI v1 entry points are not present in older native binaries. The engine
solution includes this optional project; applications must reference it explicitly.

Windows/Linux x64 and matching physical OpenCL/Vulkan devices are required. Device UUID,
extensions, import handle types and Vulkan image export capabilities are checked.
Unsupported hardware fails explicitly; there is no silent readback fallback.

```csharp
var identity = graphics.GetDeviceInteropInfo(); // A Forge window must be open.
var selected = ComputeDeviceDescriptor.Enumerate()
    .Single(d => d.MatchesUuid(identity.DeviceUuid.Span));
using var compute = new ComputeContext(selected);
using var device = new ComputeDevice(compute);
using var queue = new CommandQueue(device);
using var program = ProgramCache.ForDevice(device).Acquire("""
    __kernel void fill(write_only image2d_t output) {
        int2 p = (int2)(get_global_id(0), get_global_id(1));
        write_imagef(output, p, (float4)(0.2f, 0.6f, 0.9f, 1.0f));
    }
    """);
using var kernel = program.CreateKernel("fill");
using var shared = new OpenClForgeTexture(graphics, device, 256, 256);
shared.BeginWrite(queue);
kernel.SetArgs(shared.Image);
kernel.Run2D(queue, 256, 256, 1, 1);
shared.Publish();
using var texture = shared.RetainTexture();
material.SetTexture(texture);
```

Create, publish, retain graphics handles and dispose the adapter on the rendering
thread. BeginWrite and writing kernels may run on a worker, but every write must
use the same in-order queue that acquired the image. Join the producer before
publishing; do not race publication against writes.

The image argument is valid only between BeginWrite and Publish. Publication is
one-shot: create a new texture version to update it. Native materials reject
unpublished textures and external textures reject CPU Update. Export is allowed
only once. RetainTexture returns an independently owned Forge handle; materials
and frame snapshots retain the underlying allocation normally.

Publish enqueues CL memory release, a compute-complete signal, and graphics
acquisition with external queue-family barriers and layout transitions. It does
not wait for pixels on CPU. IsWriteComplete polls this write's completion event;
use it in a render-thread retirement list before disposing an adapter. Normal
disposal waits for this event, not unrelated later work on the CL queue. Failed
submission paths may require a full queue wait during error cleanup.

Deterministic disposal is recommended. The adapter pins its native texture until
CL imports are released, then closes exported handles. Abandoned instances perform
best-effort deferred cleanup; native Forge releases still require the creating
thread's usual DrainPendingReleases processing. Finalizers never wait on GPU work.
Do not dispose the exporting graphics/compute contexts while work is in flight.

# Color and current scope

The texture is linear RGBA8 UNORM with straight alpha and a single mip. There is
no implicit sRGB view reinterpretation or premultiplication. Callers supplying
encoded sRGB colors must decode RGB before writing; alpha is never sRGB-decoded.

The first implementation intentionally excludes in-place rewrites, timeline
semaphores, Linux FD imports, recovery from GPU device loss and automatic planetary
LOD scheduling. It provides the tested shared resource/synchronization mechanism;
renderer-specific texture selection and composition remain caller responsibilities.

On Linux the driver must provide VK_KHR_external_memory_fd and VK_KHR_external_semaphore_fd,
plus cl_khr_external_memory_opaque_fd and cl_khr_external_semaphore_opaque_fd.
Successful OpenCL import owns an FD duplicate; the original Forge exports remain owned
by the caller. Failed imports close unconsumed duplicates. The GPU driver/ICD must be
installed on the host; a bundled CPU PoCL runtime does not provide GPU interop.

Linux FD support was AI-assisted and requires review alongside the lifetime tests.
