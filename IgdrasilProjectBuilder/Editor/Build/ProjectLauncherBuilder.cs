using System.Diagnostics;
using System.Text;

namespace IgdrasilEngine.Editor.Build;

public sealed class ProjectLauncherBuilder
{
    private const string EmbeddedPayloadHeaderFileName = "generated_bootstrap_payload.h";

    public async Task<string> BuildAsync(
        LauncherBuildRequest request,
        IProgress<string>? progress = null,
        CancellationToken cancellationToken = default)
    {
        if (request.UseHostFxrBootloader)
            throw new NotSupportedException("The hostfxr/nethost native bootloader mode is not implemented yet.");

        Directory.CreateDirectory(request.OutputDirectory);

        if (BuildTarget.IsLinux(request.RuntimeIdentifier))
            return await BuildLinuxAsync(request, progress, cancellationToken);

        var msbuildPath = FindMsBuildPath();
        if (msbuildPath is null)
            throw new InvalidOperationException("MSBuild for C++ was not found. Install Visual Studio C++ build tools or add MSBuild.exe to PATH.");

        var vcEnvironmentScriptPath = FindVcEnvironmentScriptPath(msbuildPath);
        if (vcEnvironmentScriptPath is null)
            throw new InvalidOperationException("VC++ environment initialization script was not found. Install Visual Studio C++ build tools so the native bootloader can initialize the toolchain.");

        var commandScriptPath = Path.Combine(request.OutputDirectory, "build-bootloader.cmd");
        var payloadHeaderPath = Path.Combine(request.ProjectDirectory, "src", EmbeddedPayloadHeaderFileName);
        await File.WriteAllTextAsync(
            commandScriptPath,
            BuildMsBuildScript(vcEnvironmentScriptPath, msbuildPath, request),
            Encoding.ASCII,
            cancellationToken);

        if (HasEmbeddedBootstrapPayload(request))
        {
            await File.WriteAllTextAsync(
                payloadHeaderPath,
                await BuildEmbeddedPayloadHeaderAsync(request, cancellationToken),
                Encoding.ASCII,
                cancellationToken);
        }
        else if (File.Exists(payloadHeaderPath))
        {
            File.Delete(payloadHeaderPath);
        }

        try
        {
            await ProcessRunner.RunAsync(
                "cmd.exe",
                [
                    "/d",
                    "/c",
                    commandScriptPath
                ],
                request.ProjectDirectory,
                progress,
                cancellationToken);
        }
        finally
        {
            if (File.Exists(commandScriptPath))
                File.Delete(commandScriptPath);

            if (File.Exists(payloadHeaderPath))
                File.Delete(payloadHeaderPath);
        }

        return RenameBootloaderArtifacts(request);
    }

    private static async Task<string> BuildLinuxAsync(LauncherBuildRequest request,
        IProgress<string>? progress, CancellationToken cancellationToken)
    {
        if (!HasEmbeddedBootstrapPayload(request))
            throw new InvalidOperationException("Linux bootloader requires a complete managed bootstrap payload.");
        var workDirectory = Path.Combine(request.OutputDirectory, "_launcher");
        Directory.CreateDirectory(workDirectory);
        var sourcePath = Path.Combine(workDirectory, "main_linux.cpp");
        File.Copy(Path.Combine(request.ProjectDirectory, "src", "main_linux.cpp"), sourcePath, overwrite: true);
        var header = await BuildEmbeddedPayloadHeaderAsync(request, cancellationToken);
        header = header.Replace("wchar_t", "char", StringComparison.Ordinal).Replace("L\"", "\"", StringComparison.Ordinal);
        await File.WriteAllTextAsync(Path.Combine(workDirectory, EmbeddedPayloadHeaderFileName), header,
            new UTF8Encoding(false), cancellationToken);
        var outputPath = Path.Combine(request.OutputDirectory, request.BootloaderName);
        var source = await LinuxNativeToolchain.PathAsync(sourcePath, request.WslDistribution, cancellationToken);
        var output = await LinuxNativeToolchain.PathAsync(outputPath, request.WslDistribution, cancellationToken);
        await LinuxNativeToolchain.RunAsync("g++", ["-std=c++17", "-O2", source, "-o", output],
            request.ProjectDirectory, request.WslDistribution, progress, cancellationToken);
        if (!File.Exists(outputPath))
            throw new FileNotFoundException("Linux bootloader compilation produced no executable.", outputPath);
        // DrvFS mounts may not persist the executable bit, so set it in Linux explicitly.
        await LinuxNativeToolchain.RunAsync("chmod", ["+x", output], request.ProjectDirectory,
            request.WslDistribution, progress, cancellationToken);
        return outputPath;
    }

    private static string BuildMsBuildScript(string vcEnvironmentScriptPath, string msbuildPath, LauncherBuildRequest request)
    {
        var outDir = EnsureTrailingSlash(Path.GetFullPath(request.OutputDirectory));
        return string.Join(Environment.NewLine, new[]
        {
            "@echo off",
            BuildVcEnvironmentCall(vcEnvironmentScriptPath),
            "if errorlevel 1 exit /b %errorlevel%",
            string.Join(" ", new[]
            {
                QuoteForCmd(msbuildPath),
                QuoteForCmd(request.ProjectFilePath),
                "/restore",
                $"/p:Configuration={request.Configuration}",
                "/p:Platform=x64",
                $"/p:OutDir={FormatMsBuildPropertyValue(outDir)}",
                $"/p:TargetName={FormatMsBuildPropertyValue(request.BootloaderName)}"
            }),
            "exit /b %errorlevel%"
        });
    }

    private static string RenameBootloaderArtifacts(LauncherBuildRequest request)
    {
        const string sourceBootloaderName = "IgdrasilBootloader";
        var sourceExePath = Path.Combine(request.OutputDirectory, $"{sourceBootloaderName}.exe");
        var destinationExePath = Path.Combine(request.OutputDirectory, $"{request.BootloaderName}.exe");
        RenameIfExists(sourceExePath, destinationExePath);

        RenameIfExists(
            Path.Combine(request.OutputDirectory, $"{sourceBootloaderName}.pdb"),
            Path.Combine(request.OutputDirectory, $"{request.BootloaderName}.pdb"));

        return destinationExePath;
    }

    internal static string? FindMsBuildPath()
    {
        var candidates = new List<string>();
        var pathMsBuild = FindExecutableInPath("MSBuild.exe");
        if (pathMsBuild is not null)
            candidates.Add(pathMsBuild);

        var programFilesX86 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
        var vswherePath = Path.Combine(programFilesX86, "Microsoft Visual Studio", "Installer", "vswhere.exe");

        if (File.Exists(vswherePath))
        {
            using var process = new Process();
            process.StartInfo = new ProcessStartInfo
            {
                FileName = vswherePath,
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            process.StartInfo.ArgumentList.Add("-latest");
            // Standalone Build Tools installations are excluded by vswhere unless all products are requested.
            process.StartInfo.ArgumentList.Add("-products");
            process.StartInfo.ArgumentList.Add("*");
            process.StartInfo.ArgumentList.Add("-requires");
            process.StartInfo.ArgumentList.Add("Microsoft.Component.MSBuild");
            process.StartInfo.ArgumentList.Add("-find");
            process.StartInfo.ArgumentList.Add(@"MSBuild\**\Bin\MSBuild.exe");

            process.Start();
            var output = process.StandardOutput.ReadToEnd();
            process.WaitForExit();

            candidates.AddRange(output
                .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries)
                .Select(path => path.Trim()));
        }

        candidates.AddRange(
        [
            Path.Combine(programFilesX86, "Microsoft Visual Studio", "2019", "BuildTools", "MSBuild", "Current", "Bin", "MSBuild.exe"),
            Path.Combine(programFilesX86, "Microsoft Visual Studio", "2019", "Community", "MSBuild", "Current", "Bin", "MSBuild.exe"),
            Path.Combine(programFilesX86, "Microsoft Visual Studio", "2019", "Professional", "MSBuild", "Current", "Bin", "MSBuild.exe"),
            Path.Combine(programFilesX86, "Microsoft Visual Studio", "2019", "Enterprise", "MSBuild", "Current", "Bin", "MSBuild.exe"),
            Path.Combine(programFilesX86, "Microsoft Visual Studio", "2022", "BuildTools", "MSBuild", "Current", "Bin", "MSBuild.exe"),
            Path.Combine(programFilesX86, "Microsoft Visual Studio", "2022", "Community", "MSBuild", "Current", "Bin", "MSBuild.exe"),
            Path.Combine(programFilesX86, "Microsoft Visual Studio", "2022", "Professional", "MSBuild", "Current", "Bin", "MSBuild.exe"),
            Path.Combine(programFilesX86, "Microsoft Visual Studio", "2022", "Enterprise", "MSBuild", "Current", "Bin", "MSBuild.exe")
        ]);
        return candidates.FirstOrDefault(File.Exists);
    }

    internal static string? FindVcEnvironmentScriptPath(string msbuildPath)
    {
        try
        {
            var msbuildDirectory = new DirectoryInfo(Path.GetDirectoryName(msbuildPath)!);
            // MSBuild may live in Bin or Bin/amd64. Locate VC scripts by walking ancestors instead of a fixed depth.
            for (var installationRoot = msbuildDirectory; installationRoot is not null; installationRoot = installationRoot.Parent)
            {
                var vcVarsCandidate = Path.Combine(installationRoot.FullName, "VC", "Auxiliary", "Build", "vcvars64.bat");
                if (File.Exists(vcVarsCandidate))
                    return vcVarsCandidate;

                var candidate = Path.Combine(installationRoot.FullName, "Common7", "Tools", "VsDevCmd.bat");
                if (File.Exists(candidate))
                    return candidate;
            }
        }
        catch
        {
            // Fall through to known locations.
        }

        var programFilesX86 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
        var candidates = new[]
        {
            Path.Combine(programFilesX86, "Microsoft Visual Studio", "2019", "BuildTools", "VC", "Auxiliary", "Build", "vcvars64.bat"),
            Path.Combine(programFilesX86, "Microsoft Visual Studio", "2019", "Community", "VC", "Auxiliary", "Build", "vcvars64.bat"),
            Path.Combine(programFilesX86, "Microsoft Visual Studio", "2019", "Professional", "VC", "Auxiliary", "Build", "vcvars64.bat"),
            Path.Combine(programFilesX86, "Microsoft Visual Studio", "2019", "Enterprise", "VC", "Auxiliary", "Build", "vcvars64.bat"),
            Path.Combine(programFilesX86, "Microsoft Visual Studio", "2022", "BuildTools", "VC", "Auxiliary", "Build", "vcvars64.bat"),
            Path.Combine(programFilesX86, "Microsoft Visual Studio", "2022", "Community", "VC", "Auxiliary", "Build", "vcvars64.bat"),
            Path.Combine(programFilesX86, "Microsoft Visual Studio", "2022", "Professional", "VC", "Auxiliary", "Build", "vcvars64.bat"),
            Path.Combine(programFilesX86, "Microsoft Visual Studio", "2022", "Enterprise", "VC", "Auxiliary", "Build", "vcvars64.bat"),
            Path.Combine(programFilesX86, "Microsoft Visual Studio", "2019", "BuildTools", "Common7", "Tools", "VsDevCmd.bat"),
            Path.Combine(programFilesX86, "Microsoft Visual Studio", "2019", "Community", "Common7", "Tools", "VsDevCmd.bat"),
            Path.Combine(programFilesX86, "Microsoft Visual Studio", "2019", "Professional", "Common7", "Tools", "VsDevCmd.bat"),
            Path.Combine(programFilesX86, "Microsoft Visual Studio", "2019", "Enterprise", "Common7", "Tools", "VsDevCmd.bat"),
            Path.Combine(programFilesX86, "Microsoft Visual Studio", "2022", "BuildTools", "Common7", "Tools", "VsDevCmd.bat"),
            Path.Combine(programFilesX86, "Microsoft Visual Studio", "2022", "Community", "Common7", "Tools", "VsDevCmd.bat"),
            Path.Combine(programFilesX86, "Microsoft Visual Studio", "2022", "Professional", "Common7", "Tools", "VsDevCmd.bat"),
            Path.Combine(programFilesX86, "Microsoft Visual Studio", "2022", "Enterprise", "Common7", "Tools", "VsDevCmd.bat")
        };

        return candidates.FirstOrDefault(File.Exists);
    }

    private static string? FindExecutableInPath(string fileName)
    {
        var pathValue = Environment.GetEnvironmentVariable("PATH");
        if (string.IsNullOrWhiteSpace(pathValue))
            return null;

        foreach (var segment in pathValue.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            try
            {
                var candidate = Path.Combine(segment, fileName);
                if (File.Exists(candidate))
                    return candidate;
            }
            catch
            {
                // Ignore malformed PATH entries and continue probing.
            }
        }

        return null;
    }

    internal static string BuildVcEnvironmentCall(string vcEnvironmentScriptPath)
    {
        var fileName = Path.GetFileName(vcEnvironmentScriptPath);
        if (fileName.Equals("vcvars64.bat", StringComparison.OrdinalIgnoreCase))
            return $"call {QuoteForCmd(vcEnvironmentScriptPath)}";

        return $"call {QuoteForCmd(vcEnvironmentScriptPath)} -arch=x64";
    }

    internal static string FormatMsBuildPropertyValue(string value)
    {
        if (value.Contains(' '))
        {
            var escaped = value.EndsWith("\\", StringComparison.Ordinal)
                ? value + "\\"
                : value;
            return QuoteForCmd(escaped);
        }

        return value;
    }

    internal static string QuoteForCmd(string value) => $"\"{value}\"";

    private static void RenameIfExists(string sourcePath, string destinationPath)
    {
        if (!File.Exists(sourcePath))
            return;

        if (string.Equals(sourcePath, destinationPath, StringComparison.OrdinalIgnoreCase))
            return;

        if (File.Exists(destinationPath))
            File.Delete(destinationPath);

        File.Move(sourcePath, destinationPath);
    }

    internal static string EnsureTrailingSlash(string path)
    {
        if (path.EndsWith(Path.DirectorySeparatorChar) || path.EndsWith(Path.AltDirectorySeparatorChar))
            return path;

        return path + Path.DirectorySeparatorChar;
    }

    private static bool HasEmbeddedBootstrapPayload(LauncherBuildRequest request) =>
        request.SelfContained || (File.Exists(request.BootstrapDllPath)
        && File.Exists(request.BootstrapDepsJsonPath)
        && File.Exists(request.BootstrapRuntimeConfigPath));

    internal static async Task<string> BuildEmbeddedPayloadHeaderAsync(
        LauncherBuildRequest request,
        CancellationToken cancellationToken)
    {
        if (request.SelfContained)
        {
            var executable = "runtime/" + request.EntryAssemblyName + (BuildTarget.IsLinux(request.RuntimeIdentifier) ? "" : ".exe");
            return $$"""
                #pragma once
                #define IGDRASIL_SELF_CONTAINED 1
                namespace bootloader_payload
                {
                    inline constexpr wchar_t kBootstrapExecutablePath[] = L"{{EscapeWideLiteral(executable)}}";
                    inline constexpr wchar_t kLaunchBaseDirectoryEnv[] = L"IGDRASIL_LAUNCH_BASE_DIRECTORY";
                }
                """;
        }
        var dllBytes = await File.ReadAllBytesAsync(request.BootstrapDllPath!, cancellationToken);
        var depsBytes = await File.ReadAllBytesAsync(request.BootstrapDepsJsonPath!, cancellationToken);
        var runtimeConfigBytes = await File.ReadAllBytesAsync(request.BootstrapRuntimeConfigPath!, cancellationToken);
        var supportFiles = await LoadBootstrapSupportFilesAsync(request, cancellationToken);
        var externalFiles = request.BootstrapSupportFilePaths?
            .Where(path => File.Exists(path) && IsAppLocalIcuLibrary(path))
            .Select(path => $"L\"{EscapeWideLiteral(Path.GetFileName(path))}\"")
            .Distinct().ToArray() ?? [];

        return $$"""
                 #pragma once

                 #include <cstddef>

                 namespace bootloader_payload
                 {
                     inline constexpr wchar_t kBootstrapAssemblyName[] = L"{{EscapeWideLiteral(request.EntryAssemblyName)}}";
                     inline constexpr wchar_t kLaunchBaseDirectoryEnv[] = L"IGDRASIL_LAUNCH_BASE_DIRECTORY";

                     inline constexpr unsigned char kBootstrapDllBytes[] = { {{FormatByteArray(dllBytes)}} };
                     inline constexpr std::size_t kBootstrapDllSize = sizeof(kBootstrapDllBytes);

                     inline constexpr unsigned char kBootstrapDepsBytes[] = { {{FormatByteArray(depsBytes)}} };
                     inline constexpr std::size_t kBootstrapDepsSize = sizeof(kBootstrapDepsBytes);

                     inline constexpr unsigned char kBootstrapRuntimeConfigBytes[] = { {{FormatByteArray(runtimeConfigBytes)}} };
                     inline constexpr std::size_t kBootstrapRuntimeConfigSize = sizeof(kBootstrapRuntimeConfigBytes);

                     struct EmbeddedFile
                     {
                         const wchar_t* name;
                         const unsigned char* bytes;
                         std::size_t size;
                     };
                 {{FormatEmbeddedSupportArrays(supportFiles)}}

                     inline constexpr EmbeddedFile kSupportFiles[] =
                     {
                 {{FormatEmbeddedSupportTable(supportFiles)}}
                     };

                     inline constexpr std::size_t kSupportFileCount = sizeof(kSupportFiles) / sizeof(kSupportFiles[0]);
                     inline constexpr const wchar_t* kExternalSupportFileNames[] = { {{(externalFiles.Length == 0 ? "nullptr" : string.Join(", ", externalFiles))}} };
                 }
                 """;
    }

    private static async Task<IReadOnlyList<EmbeddedSupportFile>> LoadBootstrapSupportFilesAsync(
        LauncherBuildRequest request,
        CancellationToken cancellationToken)
    {
        if (request.BootstrapSupportFilePaths is null || request.BootstrapSupportFilePaths.Count == 0)
            return [];

        var files = new List<EmbeddedSupportFile>(request.BootstrapSupportFilePaths.Count);
        foreach (var path in request.BootstrapSupportFilePaths
                     .Where(File.Exists)
                     .Where(path => !IsAppLocalIcuLibrary(path))
                     .Distinct(StringComparer.OrdinalIgnoreCase)
                     .OrderBy(path => Path.GetFileName(path), StringComparer.OrdinalIgnoreCase))
        {
            files.Add(new EmbeddedSupportFile(
                Path.GetFileName(path),
                await File.ReadAllBytesAsync(path, cancellationToken)));
        }

        return files;
    }

    private static string FormatByteArray(byte[] bytes) =>
        string.Join(", ", bytes.Select(value => $"0x{value:X2}"));

    private static bool IsAppLocalIcuLibrary(string path) =>
        Path.GetFileName(path).StartsWith("icu", StringComparison.OrdinalIgnoreCase)
        && path.EndsWith(".dll", StringComparison.OrdinalIgnoreCase);

    private static string EscapeWideLiteral(string value) =>
        value.Replace("\\", "\\\\", StringComparison.Ordinal)
            .Replace("\"", "\\\"", StringComparison.Ordinal);

    private static string FormatEmbeddedSupportArrays(IReadOnlyList<EmbeddedSupportFile> files)
    {
        if (files.Count == 0)
            return string.Empty;

        var builder = new StringBuilder();
        for (var index = 0; index < files.Count; index++)
        {
            var file = files[index];
            builder.AppendLine();
            builder.Append("                     inline constexpr unsigned char kSupportFileBytes");
            builder.Append(index);
            builder.Append("[] = { ");
            builder.Append(FormatByteArray(file.Bytes));
            builder.AppendLine(" };");
        }

        return builder.ToString().TrimEnd();
    }

    private static string FormatEmbeddedSupportTable(IReadOnlyList<EmbeddedSupportFile> files)
    {
        if (files.Count == 0)
            return "                         { nullptr, nullptr, 0 }";

        var lines = files
            .Select((file, index) =>
                $"                         {{ L\"{EscapeWideLiteral(file.FileName)}\", kSupportFileBytes{index}, sizeof(kSupportFileBytes{index}) }}");
        return string.Join("," + Environment.NewLine, lines);
    }

    private sealed record EmbeddedSupportFile(string FileName, byte[] Bytes);
}
