---
title: Resource ownership and lifetime
order: 1
---

# Ownership

Resource objects retain their concrete backend implementation and a stable address.
They cannot be copied or moved: property accessors and dependent objects refer to
their original address. Descriptors and other value representations remain ordinary
backend-independent values.

| Object | Owner | Borrowed handle remains valid until |
| --- | --- | --- |
| Physical device | Render backend | Backend shutdown or reinitialization |
| Logical device created through the backend | Render backend | Device destruction or backend shutdown |
| Queue | Logical device | Device release |
| Command pool, fence, semaphore | Logical device | Device release or DestroyResource() |
| Command buffer | Command pool | Buffer Free(), pool/device release |
| Buffer and image | Logical device | Device release or DestroyResource() |
| Dedicated DeviceMemory allocation | Buffer or image | Resource release |
| ImageView, BufferView, Sampler, descriptor layout/pool | Logical device | Device release or DestroyResource() |
| DescriptorSet | DescriptorPool | Free(), Reset(), pool/device release |
| FrameLoop and swapchain image/view wrappers | SwapChain | Release(), recreation (images/views), window close |
| Window backend data and surface | Window | Window close |
| Swap chain | Window backend data | Window backend data close |

Factories on the backend return references; enumeration returns borrowed pointers.
Do not delete these handles or construct another owning smart pointer from them.
Keep references explicitly with `auto&`; plain `auto` would request a forbidden copy.

```cpp
auto devices = backend.getPhysicalDevices();
backend.SetPreferredPhysicalDevice(devices.at(0));

bifrost::LogicalDeviceProperties properties{};
properties.name = "main";
// Supply queueProperties and the features/extensions required by the backend.
auto& device = backend.CreateLogicalDevice(properties);
```

`PhysicalDevice::CreateLogicalDevice` is the lower-level ownership-transfer factory:
it returns `std::unique_ptr<LogicalDevice>`. A caller using this factory directly must
destroy the result before its physical device and backend. Prefer the backend factory
for devices managed by the engine.

# Release and destruction

`Release()` is idempotent and leaves a released object in place until its owner
destroys it. A device releases its registered swap chains and queues before its
native device. A released swap chain clears its borrowed device pointer, so closing
its window later does not access a destroyed device. Creating a new swap chain on
a released device fails.

Backend shutdown closes registered window backend data, then releases logical
devices, physical-device wrappers, and native instance resources. The GLFW windows
themselves remain owned by their windows/managers. Closing backend data unregisters
it, allowing the window object to be destroyed after backend shutdown.

Native Vulkan owners use RAII destruction or `clear()`. Vulkan-Hpp `release()` only
detaches a handle and must not be used to destroy an owned resource. Image views
are destroyed before their swap chain, and surfaces before the instance. Device and
swap-chain release wait for idle; a device-lost error is logged while cleanup proceeds.

Vulkan swap-chain recreation waits for idle, destroys the old image views and swap
chain, then creates replacements. A minimized window defers recreation. If creation
fails, the native swap chain is empty; callers must retry recreation before using it.
Recreation currently chooses the same format/present-mode policy as initial creation.

Resource creation, release, and backend switching must be serialized by the caller.
Borrowed handles become invalid at the boundaries listed above.

# Validation

Native lifetime tests compile the real core with a test backend and require no GPU
or Vulkan SDK. They live outside the NUnit host because this native C++ API has no
managed test binding.

From a Visual Studio developer PowerShell at the repository root:

```powershell
MSBuild Bifrost/Tests/BifrostResourceTests.vcxproj /p:Configuration=Debug /p:Platform=x64
./artifacts/BifrostResourceTests/bin/BifrostResourceTests.exe
```

They verify concrete types, stable device identity, owned names, duplicate and
foreign-device rejection, dependency order, and repeated cleanup. They do not
exercise GPU submission or presentation by default. The optional Vulkan test mode
is described in [Commands and synchronization](../commands/index.md).

This ownership implementation and its tests were AI-assisted.
