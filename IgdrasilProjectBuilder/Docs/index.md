---
title: Project builder
---

# Building for Windows and Linux

Add targets to `igdrasil.build.json` beside the game project:

```json
{
  "targets": ["win-x64", "linux-x64"],
  "wslDistribution": "Debian"
}
```

Or use `igdrasil.build.yaml`:

```yaml
targets: [win-x64, linux-x64]
wslDistribution: Debian
```

Run the usual build command from the engine repository:

```powershell
dotnet run --project ProjectBuildingShell -- build --project path/to/Game.csproj --output artifacts/game --secret YOUR_BUNDLE_SECRET
```

Each target is built sequentially, with separate `staging/<target>` and
`dist/<target>` directories. Only those target directories are cleaned. A failure
stops the build with a nonzero exit code; completed distributions remain available.
Empty, duplicate and unsupported targets are rejected before any output is cleaned.
Without `targets`, the existing single host build and directory layout are preserved.

Override the manifest targets with `--targets linux-x64` or
`--targets win-x64,linux-x64`. `build-run` builds all configured targets and then
launches the one matching the current host. `run --distribution` expects a specific
target directory, for example `artifacts/game/dist/linux-x64`.

## Portable distributions

Set `selfContained` in either build manifest to include a private .NET runtime:

```json
{
  "targets": ["win-x64", "linux-x64"],
  "selfContained": true
}
```

The CLI option `--self-contained true` enables this mode and
`--self-contained false` disables it. An explicit CLI value overrides the manifest.
The default is false. Without an explicit target, portable mode selects the host
runtime identifier while retaining the single-build directory layout.

The builder publishes a self-contained bootstrap application under `dist/<target>/runtime`.
The launcher starts this apphost directly, without searching PATH or requiring
an installed .NET runtime. Keep the whole distribution together when sharing it;
copying just the launcher is insufficient. `build-run` and `run --distribution`
also support portable builds without a native bootloader.

Managed and native game dependencies are still packaged as usual. Portable Linux
builds include app-local ICU, and portable Windows builds copy the app-local x64
Visual C++ redistributable DLLs from Visual Studio Build Tools. Use Release native
binaries for distribution; the redistributable DLLs do not replace Debug CRT DLLs.
Graphics drivers, glibc and other Linux system/desktop libraries remain operating
system prerequisites. Build on a Linux distribution compatible with your players'
systems; self-contained .NET does not remove the native ABI requirements.

With portable mode disabled, the original framework-dependent bootstrap and
installed-.NET launch behavior are preserved.

## Native toolchains

Windows builds require Windows x64 and Visual Studio C++ Build Tools, together with
the Vulkan and GLFW SDKs already used by Bifrost. Native Windows compilation from
Linux is not supported.

Linux builds require an x64 Linux toolchain: CMake, a C++17 compiler, Make, Vulkan
development headers and GLFW 3.3 or later. On Debian/Ubuntu:

```sh
sudo apt-get update
sudo apt-get install build-essential cmake libvulkan-dev libglfw3-dev
```

On Windows, native Linux compilation runs through WSL. Install these packages in
the selected distribution. `wslDistribution` is optional; omitting it uses the WSL
default distribution. Bifrost requires Vulkan headers **1.4.357 or later**; distro
packages may contain older headers. Install a recent Vulkan SDK on Linux, or set
`VULKAN_SDK` on Windows: the WSL builder reuses its platform-independent `Include`
directory and links the Linux Vulkan loader. Managed projects are published by the host .NET SDK using
the target runtime identifier. With `selfContained: false`, a .NET 8 runtime must
be installed on the machine where the distribution runs, together with its system
dependencies (including ICU; for Debian 13, `sudo apt-get install libicu76`).

The Windows distribution contains an `.exe`, `Bifrost.dll` and `glfw3.dll`. The
Linux distribution contains an ELF launcher, `libBifrost.so` and `libglfw.so.3`.
The Linux launcher adds the distribution directory to the native library search
path and forwards arguments to the embedded managed bootstrap. Install appropriate
Vulkan drivers and the GLFW system dependencies on the target Linux machine.
When copying a Linux build through a filesystem or archive that loses executable
permissions, restore them with `chmod +x GameLauncher`.

## Prebuilt native libraries

Omit `bifrostNativeLibraryPath` to use automatic native output locations and build
missing libraries. A custom path supports `$(Configuration)`,
`$(RuntimeIdentifier)` and `$(NativeLibraryName)`:

```json
{
  "bifrostNativeLibraryPath": "native/$(RuntimeIdentifier)/$(Configuration)/$(NativeLibraryName)"
}
```

Paths are relative to the game project. Supply `glfw3.dll` beside `Bifrost.dll`, or
`libglfw.so.3` beside `libBifrost.so`. Existing Windows-only paths ending in `.dll`
continue to apply to Windows builds. Linux targets automatically use
`Bifrost/bin/linux-x64/<configuration>/libBifrost.so` instead and build missing
libraries with CMake (through WSL on Windows), without requiring a config change.

API callers can use `ProjectBuildPipeline.CreateBuildRequests` to inspect resolved
targets without touching output. `BuildAsync` returns `TargetResults` for a configured
target list; each child result includes its runtime identifier and artifact paths.
