using System.ComponentModel;
using System.Runtime.InteropServices;
using Silk.NET.Core.Contexts;
using Silk.NET.OpenCL;

namespace IgdrasilEngine.Engine.Runtime.GPU;

internal static class BundledOpenClRuntime
{
    internal static CL CreateApi()
    {
        var root = FindRoot();
        if (root is null) return CL.GetApi();
        var windows = OperatingSystem.IsWindows();
        var directory = Path.Combine(root, windows ? "bin" : "lib");
        var loader = Path.Combine(directory, windows ? "IgdrasilOpenCL.dll" : "libOpenCL.so.1");
        var driver = Path.Combine(directory, windows ? "pocl.dll" : "libpocl.so.2");
        if (!File.Exists(loader) || !File.Exists(driver))
            throw new DllNotFoundException($"The packaged PoCL runtime is incomplete in '{root}'. Rebuild with bundlePocl enabled.");
        var existing = Environment.GetEnvironmentVariable("OCL_ICD_FILENAMES");
        SetVariable("OCL_ICD_FILENAMES", string.IsNullOrWhiteSpace(existing)
            ? driver : existing + Path.PathSeparator + driver);
        SetVariable("POCL_DEVICES", Environment.GetEnvironmentVariable("POCL_DEVICES") ?? "cpu");
        var bin = Path.Combine(root, "bin");
        SetVariable("PATH", bin + Path.PathSeparator + Environment.GetEnvironmentVariable("PATH"));
        if (windows)
        {
            // Load dependencies from this DLL's directory without installing anything or changing the registry.
            if (LoadLibraryExW(driver, 0, 0x00001100) == 0)
                throw new Win32Exception(Marshal.GetLastWin32Error(), $"Unable to load packaged PoCL '{driver}'.");
        }
        else
        {
            SetVariable("POCL_PATH_CLANG", Path.Combine(bin, "clang-19"));
            SetVariable("POCL_PATH_LLVM_SPIRV", Path.Combine(bin, "llvm-spirv-19"));
        }
        return new CL(new DefaultNativeContext(loader));
    }

    private static string? FindRoot()
    {
        var app = Path.TrimEndingDirectorySeparator(AppContext.BaseDirectory);
        foreach (var baseDirectory in new[] { Environment.GetEnvironmentVariable("IGDRASIL_LAUNCH_BASE_DIRECTORY"),
            app, Path.GetFileName(app).Equals("runtime", StringComparison.OrdinalIgnoreCase) ? Path.GetDirectoryName(app) : null,
            Directory.GetCurrentDirectory() })
        {
            if (string.IsNullOrWhiteSpace(baseDirectory)) continue;
            var root = Path.GetFullPath(Path.Combine(baseDirectory, "tools", "pocl"));
            if (Directory.Exists(root)) return root;
        }
        return null;
    }

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern nint LoadLibraryExW(string name, nint file, uint flags);

    private static void SetVariable(string name, string value)
    {
        Environment.SetEnvironmentVariable(name, value);
        // Native ICDs use libc's environment, which must also see changes made after .NET startup.
        if (OperatingSystem.IsLinux() && SetEnv(name, value, 1) != 0)
            throw new Win32Exception(Marshal.GetLastWin32Error(), $"Unable to configure '{name}' for packaged PoCL.");
    }

    [DllImport("libc", EntryPoint = "setenv", SetLastError = true)]
    private static extern int SetEnv(string name, string value, int overwrite);
}
