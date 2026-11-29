---
title: Program caching and device selection
order: 1
category: Guides
tags: [opencl, caching, interop]
related-api:
  - IgdrasilEngine.Engine.Runtime.GPU.ProgramCache
  - IgdrasilEngine.Engine.Runtime.GPU.ProgramLease
  - IgdrasilEngine.Engine.Runtime.GPU.ComputeDeviceDescriptor
---

# Cached executables

```csharp
var cache = ProgramCache.ForDevice(device);
using var executable = cache.Acquire(source, buildOptions);
using var kernel = executable.CreateKernel("generate");
```

The default cache belongs to a live context/device and is released by context
disposal. Do not dispose that shared cache from a short-lived generator. Executable
leases retain native program references independently of cache eviction/disposal.
Each executor must create its own kernel: kernel arguments are mutable.

For explicit cache ownership and configuration:

```csharp
using var cache = new ProgramCache(device, directory, capacity: 64,
    maxDiskBytes: 256L * 1024 * 1024);
```

Pass an empty directory string to disable disk caching. Null selects
`LocalApplicationData/Igdrasil/OpenCL/Programs`. Disk failures do not disable
source compilation. The device/context must remain live for new acquisitions.

Complete source and exact options determine the executable key, together with
platform, device, driver and compiler identity. Include all external source/header
contents in the supplied source; changing an external include file alone is not
tracked. Self-contained generated sources are recommended.

Memory entries use LRU eviction. Identical concurrent acquisitions compile once.
Failed builds are not cached. Files contain a version marker and a SHA-256 payload
checksum, are atomically replaced and are pruned to an approximate shared budget.
Corrupt or driver-rejected binaries are rebuilt from source. Cross-process writers
may compile independently; live native programs are never shared across processes.

`SourceBuildCount`, `BinaryLoadCount`, `MemoryHitCount` and `CachedProgramCount`
provide diagnostics. `ProgramLease.Origin` reports how an acquisition was served.
There is no silent fallback for genuine source compilation errors.

# Double-precision device selection

Physics kernels using `double`, `double3` or `double4` require an FP64-capable
device. Request this capability when creating the context:

```csharp
using var context = new ComputeContext(DeviceType.Gpu, DeviceType.Cpu,
    requireDoublePrecision: true);
using var device = new ComputeDevice(context);
```

This checks `CL_DEVICE_DOUBLE_FP_CONFIG` and skips incompatible devices, trying
all GPUs before the CPU fallback. A packaged PoCL runtime supplies the CPU
platform when enabled in the builder. If no capable device can create a context,
creation fails explicitly; arithmetic is never changed to single precision.
`ComputeDeviceDescriptor.SupportsDoublePrecision` exposes the same capability.
The existing two-argument constructor retains its original selection behavior.

# Exact graphics device selection

```csharp
var identity = graphics.GetDeviceInteropInfo(); // Forge window must already be open
var selected = ComputeDeviceDescriptor.Enumerate()
    .Single(d => d.MatchesUuid(identity.DeviceUuid.Span));
using var context = new ComputeContext(selected);
using var device = new ComputeDevice(context);
```

This context contains exactly the selected device; it never falls back to another
GPU. `ComputeDeviceDescriptor.Describe(device)` describes an already-created device.
Compare raw UUID bytes, not Guid-converted byte order or a device name substring.

The descriptor's `AdvertisesWin32Interop` only checks advertised base extensions
and UUID availability. Forge's export flags check the Vulkan resource/handle tuple.
Neither alone proves a shared image can be imported and synchronized in OpenCL.
The optional IgdrasilCompute.Forge adapter now provides dedicated image import and
binary semaphore handoff; see its Docs/index.md for the one-shot publication contract.
Actual shared-image rendering has been tested on the current Windows x64 device,
not guaranteed merely by extension strings on all hardware.

This implementation is AI-assisted; native resource and synchronization work should
receive maintainer review before production use.
