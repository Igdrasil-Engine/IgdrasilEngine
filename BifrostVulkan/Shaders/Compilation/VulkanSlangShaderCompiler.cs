using System.ComponentModel;
using System.Diagnostics;
using System.Text;
using IgdrasilEngine.Engine.Bifrost.Enums;
using IgdrasilEngine.Engine.Bifrost.Shaders.Compilation;
using IgdrasilEngine.Engine.Bifrost.Shaders.Models;

namespace IgdrasilEngine.Engine.Bifrost.Vulkan.Shaders.Compilation;

/// <summary>
/// Compiles Slang shader stages for Vulkan by invoking an external <c>slangc</c> tool.
/// </summary>
public sealed class VulkanSlangShaderCompiler : IShaderCompiler
{
    private readonly string _compilerPath;

    /// <summary>
    /// Initializes a new Vulkan Slang compiler wrapper.
    /// </summary>
    /// <param name="compilerPath">The path to the <c>slangc</c> executable.</param>
    public VulkanSlangShaderCompiler(string compilerPath = "slangc")
    {
        _compilerPath = string.IsNullOrWhiteSpace(compilerPath)
            ? throw new ArgumentException("Compiler path is required.", nameof(compilerPath))
            : compilerPath;
    }

    /// <inheritdoc />
    public string Name => "Vulkan Slang";

    /// <inheritdoc />
    public string BackendName => "Vulkan";

    /// <inheritdoc />
    public int Priority => 200;

    /// <inheritdoc />
    public bool CanCompile(ShaderCompilationRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        return request.BackendName.Equals(BackendName, StringComparison.OrdinalIgnoreCase)
               && request.Language == ShaderSourceLanguage.Slang;
    }

    /// <inheritdoc />
    public ShaderCompilationResult Compile(ShaderCompilationRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (!CanCompile(request))
        {
            throw new ShaderCompilationException(
                $"Compiler '{Name}' cannot compile backend '{request.BackendName}' with language '{request.Language}'.");
        }

        var tempRoot = Path.Combine(Path.GetTempPath(), "bifrost-shaders", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempRoot);

        try
        {
            var sourcePath = PrepareSourceFile(request, tempRoot);
            var outputPath = Path.Combine(tempRoot, $"{request.Stage.Type}.spv");
            var process = CreateProcess(request, sourcePath, outputPath);

            try
            {
                process.Start();
            }
            catch (Win32Exception ex)
            {
                throw new ShaderCompilationException(
                    "Unable to start 'slangc'. Install Slang or provide an explicit compiler path when constructing VulkanSlangShaderCompiler.",
                    ex);
            }

            var standardOutput = process.StandardOutput.ReadToEnd();
            var standardError = process.StandardError.ReadToEnd();
            process.WaitForExit();

            if (process.ExitCode != 0)
            {
                throw new ShaderCompilationException(
                    $"Slang compilation failed for '{request.GetSourceIdentifier()}'.{Environment.NewLine}{standardOutput}{Environment.NewLine}{standardError}".Trim());
            }

            if (!File.Exists(outputPath))
                throw new ShaderCompilationException($"Slang compiler did not produce output for '{request.GetSourceIdentifier()}'.");

            var artifact = new CompiledShaderArtifact(
                request.Stage.Type,
                ShaderArtifactFormat.SpirV,
                File.ReadAllBytes(outputPath),
                request.EntryPoint,
                BackendName,
                Name,
                request.Target.Profile ?? VulkanShaderCompilationProfiles.SpirV);

            var warnings = CollectWarnings(standardOutput, standardError);
            return new ShaderCompilationResult(Name, request.Target, [artifact], warnings);
        }
        finally
        {
            if (Directory.Exists(tempRoot))
                Directory.Delete(tempRoot, true);
        }
    }

    private Process CreateProcess(ShaderCompilationRequest request, string sourcePath, string outputPath)
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = ResolveCompilerPath(_compilerPath),
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };
        if (OperatingSystem.IsLinux() && Path.IsPathRooted(startInfo.FileName))
        {
            var compilerDirectory = Path.GetDirectoryName(startInfo.FileName)!;
            var libraryDirectory = Path.GetFullPath(Path.Combine(compilerDirectory, "..", "lib"));
            startInfo.Environment["LD_LIBRARY_PATH"] = string.Join(Path.PathSeparator,
                new[] { libraryDirectory, compilerDirectory, Environment.GetEnvironmentVariable("LD_LIBRARY_PATH") }
                    .Where(path => !string.IsNullOrWhiteSpace(path)));
        }
        if (Path.IsPathRooted(startInfo.FileName))
        {
            var compilerDirectory = Path.GetDirectoryName(startInfo.FileName)!;
            foreach (var root in new[] { compilerDirectory, Path.GetFullPath(Path.Combine(compilerDirectory, "..", "lib")) })
            {
                if (!Directory.Exists(root)) continue;
                foreach (var moduleDirectory in Directory.GetDirectories(root, "slang-standard-module-*"))
                {
                    startInfo.ArgumentList.Add("-I");
                    startInfo.ArgumentList.Add(moduleDirectory);
                }
            }
        }

        foreach (var directory in request.IncludeDirectories)
        {
            startInfo.ArgumentList.Add("-I");
            startInfo.ArgumentList.Add(directory);
        }
        startInfo.ArgumentList.Add("-target");
        startInfo.ArgumentList.Add("spirv");
        startInfo.ArgumentList.Add("-entry");
        startInfo.ArgumentList.Add(request.EntryPoint);
        startInfo.ArgumentList.Add("-stage");
        startInfo.ArgumentList.Add(MapStage(request.Stage.Type));

        if (!string.IsNullOrWhiteSpace(request.Target.Profile))
        {
            startInfo.ArgumentList.Add("-profile");
            startInfo.ArgumentList.Add(request.Target.Profile);
        }

        if (request.Target.EmitDebugInformation)
            startInfo.ArgumentList.Add("-g");

        if (!request.Target.Optimize)
            startInfo.ArgumentList.Add("-O0");

        startInfo.ArgumentList.Add("-o");
        startInfo.ArgumentList.Add(outputPath);
        startInfo.ArgumentList.Add(sourcePath);

        return new Process { StartInfo = startInfo };
    }

    private static string ResolveCompilerPath(string configuredPath)
    {
        if (configuredPath is not ("slangc" or "slangc.exe")) return configuredPath;
        var executable = OperatingSystem.IsWindows() ? "slangc.exe" : "slangc";
        var appDirectory = Path.TrimEndingDirectorySeparator(AppContext.BaseDirectory);
        var directories = new[]
        {
            Environment.GetEnvironmentVariable("IGDRASIL_LAUNCH_BASE_DIRECTORY"),
            appDirectory,
            Path.GetFileName(appDirectory).Equals("runtime", StringComparison.OrdinalIgnoreCase)
                ? Path.GetDirectoryName(appDirectory) : null,
            Directory.GetCurrentDirectory()
        };
        foreach (var directory in directories)
        {
            if (string.IsNullOrWhiteSpace(directory)) continue;
            var packaged = Path.GetFullPath(Path.Combine(directory, "tools", "slang", "bin", executable));
            if (File.Exists(packaged)) return packaged;
            var adjacent = Path.GetFullPath(Path.Combine(directory, executable));
            if (File.Exists(adjacent)) return adjacent;
        }
        var sdk = Environment.GetEnvironmentVariable("VULKAN_SDK");
        if (!string.IsNullOrWhiteSpace(sdk))
        {
            var sdkCompiler = Path.Combine(sdk, OperatingSystem.IsWindows() ? "Bin" : "bin", executable);
            if (File.Exists(sdkCompiler)) return Path.GetFullPath(sdkCompiler);
        }
        return configuredPath;
    }

    private static string PrepareSourceFile(ShaderCompilationRequest request, string tempRoot)
    {
        if (!string.IsNullOrWhiteSpace(request.SourcePath) && File.Exists(request.SourcePath))
            return request.SourcePath;

        if (string.IsNullOrWhiteSpace(request.SourceCode))
        {
            throw new ShaderCompilationException(
                $"Shader stage '{request.GetSourceIdentifier()}' does not provide source code or a valid source path.");
        }

        var extension = request.Language switch
        {
            ShaderSourceLanguage.Slang => ".slang",
            ShaderSourceLanguage.Glsl => ".glsl",
            _ => ".rune"
        };

        var sourcePath = Path.Combine(tempRoot, $"source{extension}");
        File.WriteAllText(sourcePath, request.SourceCode, Encoding.UTF8);
        return sourcePath;
    }

    private static IReadOnlyList<string> CollectWarnings(string standardOutput, string standardError)
    {
        var warnings = new List<string>();

        if (!string.IsNullOrWhiteSpace(standardOutput))
            warnings.Add(standardOutput.Trim());

        if (!string.IsNullOrWhiteSpace(standardError))
            warnings.Add(standardError.Trim());

        return warnings;
    }

    private static string MapStage(ShaderType stage) => stage switch
    {
        ShaderType.VertexShader => "vertex",
        ShaderType.FragmentShader => "fragment",
        ShaderType.GeometryShader => "geometry",
        ShaderType.TessControlShader => "hull",
        ShaderType.TessEvaluationShader => "domain",
        ShaderType.ComputeShader => "compute",
        _ => throw new ShaderCompilationException($"Stage '{stage}' is not supported by the Vulkan Slang compiler.")
    };
}
