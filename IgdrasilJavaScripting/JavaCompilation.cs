using System.Diagnostics;
using System.IO.Compression;
using IgdrasilEngine.Engine.Scripting.Exceptions;

namespace IgdrasilEngine.Engine.Scripting.Java;

public static class JavaCompilation
{
    private const string DefaultJavaCompilerName = "javac";
    private const string DefaultKotlinCompilerName = "kotlinc";
    private const string DefaultJavaSourceExtension = ".java";
    private const string DefaultKotlinSourceExtension = ".kt";
    private const string JavaHostSource = """
        package igdrasil.scripting;

        public final class JavaHost {
            private JavaHost() {
            }

            public static native Object get(String path);
            public static native boolean has(String path);
            public static native Object invoke(String path, Object... args);
        }
        """;

    public static JavaCompilationResult CompileJavaFile(
        string sourcePath,
        JavaCompilationTarget target = JavaCompilationTarget.Jar,
        string? outputPath = null,
        string? compilerPath = null)
    {
        ArgumentException.ThrowIfNullOrEmpty(sourcePath);
        return CompileSourceFile(
            sourcePath,
            JavaSourceLanguage.Java,
            target,
            outputPath,
            compilerPath);
    }

    public static JavaCompilationResult CompileKotlinFile(
        string sourcePath,
        JavaCompilationTarget target = JavaCompilationTarget.Jar,
        string? outputPath = null,
        string? compilerPath = null)
    {
        ArgumentException.ThrowIfNullOrEmpty(sourcePath);
        return CompileSourceFile(
            sourcePath,
            JavaSourceLanguage.Kotlin,
            target,
            outputPath,
            compilerPath);
    }

    public static JavaCompilationResult CompileJavaSource(
        string sourceCode,
        string fileName,
        JavaCompilationTarget target = JavaCompilationTarget.Jar,
        string? outputPath = null,
        string? compilerPath = null)
    {
        ArgumentException.ThrowIfNullOrEmpty(fileName);
        return CompileInlineSource(
            sourceCode,
            fileName,
            JavaSourceLanguage.Java,
            target,
            outputPath,
            compilerPath);
    }

    public static JavaCompilationResult CompileKotlinSource(
        string sourceCode,
        string fileName,
        JavaCompilationTarget target = JavaCompilationTarget.Jar,
        string? outputPath = null,
        string? compilerPath = null)
    {
        ArgumentException.ThrowIfNullOrEmpty(fileName);
        return CompileInlineSource(
            sourceCode,
            fileName,
            JavaSourceLanguage.Kotlin,
            target,
            outputPath,
            compilerPath);
    }

    private static JavaCompilationResult CompileInlineSource(
        string sourceCode,
        string fileName,
        JavaSourceLanguage language,
        JavaCompilationTarget target,
        string? outputPath,
        string? compilerPath)
    {
        ArgumentNullException.ThrowIfNull(sourceCode);

        var tempRoot = Path.Combine(Path.GetTempPath(), $"igdrasil-java-compile-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempRoot);

        var normalizedFileName = EnsureExtension(fileName, language);
        var sourcePath = Path.Combine(tempRoot, normalizedFileName);
        File.WriteAllText(sourcePath, sourceCode);
        var effectiveOutputPath = outputPath ?? CreateTemporaryOutputPath(normalizedFileName, target);

        try
        {
            return CompileSourceFile(sourcePath, language, target, effectiveOutputPath, compilerPath, preserveOutput: true);
        }
        finally
        {
            TryDeleteDirectory(tempRoot);
        }
    }

    private static JavaCompilationResult CompileSourceFile(
        string sourcePath,
        JavaSourceLanguage language,
        JavaCompilationTarget target,
        string? outputPath,
        string? compilerPath,
        bool preserveOutput = false)
    {
        if (!File.Exists(sourcePath))
        {
            throw new FileNotFoundException("Source file was not found.", sourcePath);
        }

        var compilerExecutable = ResolveCompilerPath(language, compilerPath);
        var workspaceRoot = Path.GetDirectoryName(Path.GetFullPath(sourcePath))
            ?? throw new InvalidOperationException("Unable to determine source directory.");
        var fileName = Path.GetFileName(sourcePath);

        var tempRoot = Path.Combine(Path.GetTempPath(), $"igdrasil-java-build-{Guid.NewGuid():N}");
        var tempClassesRoot = Path.Combine(tempRoot, "classes");
        Directory.CreateDirectory(tempClassesRoot);

        try
        {
            var compilationOutputPath = outputPath is null
                ? CreateDefaultOutputPath(sourcePath, target)
                : Path.GetFullPath(outputPath);

            EnsureParentDirectory(compilationOutputPath, target);
            var inputs = PrepareCompilationInputs(language, sourcePath, tempRoot);

            var startInfo = CreateCompilerStartInfo(
                compilerExecutable,
                language,
                inputs,
                fileName,
                tempClassesRoot,
                target == JavaCompilationTarget.Jar ? compilationOutputPath : null);

            var (exitCode, standardOutput, standardError) = RunCompiler(startInfo);
            if (exitCode != 0)
            {
                throw new ScriptCompilationException(
                    $"The {language} compiler exited with code {exitCode}.",
                    scriptSource: TryReadSourceText(sourcePath),
                    diagnosticInfo: $"{standardOutput}{Environment.NewLine}{standardError}".Trim());
            }

            if (target == JavaCompilationTarget.Jar)
            {
                if (language == JavaSourceLanguage.Java)
                {
                    CreateJarFromDirectory(tempClassesRoot, compilationOutputPath);
                }
            }
            else
            {
                CopyDirectory(tempClassesRoot, compilationOutputPath);
            }

            var artifactBytes = target == JavaCompilationTarget.Jar
                ? File.ReadAllBytes(compilationOutputPath)
                : Array.Empty<byte>();

            return new JavaCompilationResult(
                language,
                target,
                compilationOutputPath,
                artifactBytes,
                standardOutput,
                standardError);
        }
        finally
        {
            TryDeleteDirectory(tempRoot);
            if (!preserveOutput && outputPath is null && target == JavaCompilationTarget.ClassDirectory)
            {
                // Keep default class output directory because it is the result artifact.
            }
        }
    }

    private static ProcessStartInfo CreateCompilerStartInfo(
        string compilerExecutable,
        JavaSourceLanguage language,
        JavaCompilationInputs inputs,
        string fileName,
        string classesDirectory,
        string? jarOutputPath)
    {
        return language switch
        {
            JavaSourceLanguage.Java => new ProcessStartInfo
            {
                FileName = compilerExecutable,
                Arguments = BuildJavaCompilerArguments(classesDirectory, inputs),
                WorkingDirectory = inputs.WorkingDirectory,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            },
            JavaSourceLanguage.Kotlin => new ProcessStartInfo
            {
                FileName = compilerExecutable,
                Arguments = BuildKotlinCompilerArguments(classesDirectory, jarOutputPath, fileName, inputs),
                WorkingDirectory = inputs.WorkingDirectory,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            },
            _ => throw new NotSupportedException($"Unsupported language '{language}'.")
        };
    }

    private static (int ExitCode, string StandardOutput, string StandardError) RunCompiler(ProcessStartInfo startInfo)
    {
        using var process = Process.Start(startInfo);
        if (process is null)
        {
            throw new InvalidOperationException($"Failed to start compiler '{startInfo.FileName}'.");
        }

        process.WaitForExit();
        var standardOutput = process.StandardOutput.ReadToEnd();
        var standardError = process.StandardError.ReadToEnd();
        return (process.ExitCode, standardOutput, standardError);
    }

    private static string ResolveCompilerPath(JavaSourceLanguage language, string? explicitPath)
    {
        if (!string.IsNullOrWhiteSpace(explicitPath))
        {
            return explicitPath;
        }

        var javaHome = Environment.GetEnvironmentVariable("JAVA_HOME");
        if (!string.IsNullOrWhiteSpace(javaHome))
        {
            var compilerName = language == JavaSourceLanguage.Java ? "javac.exe" : "kotlinc.bat";
            var candidate = Path.Combine(javaHome, "bin", compilerName);
            if (File.Exists(candidate))
            {
                return candidate;
            }
        }

        return language == JavaSourceLanguage.Java
            ? DefaultJavaCompilerName
            : DefaultKotlinCompilerName;
    }

    private static JavaCompilationInputs PrepareCompilationInputs(
        JavaSourceLanguage language,
        string sourcePath,
        string tempRoot)
    {
        var workingDirectory = Path.GetDirectoryName(Path.GetFullPath(sourcePath))
            ?? throw new InvalidOperationException("Unable to determine source directory.");

        return language switch
        {
            JavaSourceLanguage.Java => PrepareJavaInputs(sourcePath, workingDirectory, tempRoot),
            JavaSourceLanguage.Kotlin => PrepareKotlinInputs(sourcePath, workingDirectory, tempRoot),
            _ => throw new NotSupportedException($"Unsupported language '{language}'.")
        };
    }

    private static JavaCompilationInputs PrepareJavaInputs(
        string sourcePath,
        string workingDirectory,
        string tempRoot)
    {
        var hostSourcePath = WriteJavaHostStubSource(tempRoot);
        return new JavaCompilationInputs(
            workingDirectory,
            [sourcePath, hostSourcePath],
            ClassPath: null);
    }

    private static JavaCompilationInputs PrepareKotlinInputs(
        string sourcePath,
        string workingDirectory,
        string tempRoot)
    {
        var javacPath = ResolveCompilerPath(JavaSourceLanguage.Java, explicitPath: null);
        var hostSourcePath = WriteJavaHostStubSource(tempRoot);
        var hostClassesDirectory = Path.Combine(tempRoot, "host-classes");
        Directory.CreateDirectory(hostClassesDirectory);

        var startInfo = new ProcessStartInfo
        {
            FileName = javacPath,
            Arguments = $"-d \"{hostClassesDirectory}\" \"{hostSourcePath}\"",
            WorkingDirectory = workingDirectory,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
        };

        var (exitCode, standardOutput, standardError) = RunCompiler(startInfo);
        if (exitCode != 0)
        {
            throw new ScriptCompilationException(
                "Failed to compile Java host interop stubs required for Kotlin compilation.",
                diagnosticInfo: $"{standardOutput}{Environment.NewLine}{standardError}".Trim());
        }

        return new JavaCompilationInputs(
            workingDirectory,
            [sourcePath],
            hostClassesDirectory);
    }

    private static string WriteJavaHostStubSource(string tempRoot)
    {
        var sourcePath = Path.Combine(tempRoot, "interop", "igdrasil", "scripting", "JavaHost.java");
        var directory = Path.GetDirectoryName(sourcePath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        File.WriteAllText(sourcePath, JavaHostSource);
        return sourcePath;
    }

    private static string BuildJavaCompilerArguments(string classesDirectory, JavaCompilationInputs inputs)
    {
        var args = new List<string> { "-d", Quote(classesDirectory) };
        if (!string.IsNullOrWhiteSpace(inputs.ClassPath))
        {
            args.Add("-classpath");
            args.Add(Quote(inputs.ClassPath));
        }

        args.AddRange(inputs.SourceFiles.Select(Quote));
        return string.Join(" ", args);
    }

    private static string BuildKotlinCompilerArguments(
        string classesDirectory,
        string? jarOutputPath,
        string fileName,
        JavaCompilationInputs inputs)
    {
        var args = new List<string>();
        if (!string.IsNullOrWhiteSpace(inputs.ClassPath))
        {
            args.Add("-classpath");
            args.Add(Quote(inputs.ClassPath));
        }

        if (jarOutputPath is not null)
        {
            args.Add("-include-runtime");
            args.Add("-d");
            args.Add(Quote(jarOutputPath));
            args.Add(Quote(fileName));
            return string.Join(" ", args);
        }

        args.Add("-d");
        args.Add(Quote(classesDirectory));
        args.Add(Quote(fileName));
        return string.Join(" ", args);
    }

    private static string CreateDefaultOutputPath(string sourcePath, JavaCompilationTarget target)
    {
        var directory = Path.GetDirectoryName(Path.GetFullPath(sourcePath))
            ?? throw new InvalidOperationException("Unable to determine source directory.");
        var fileNameWithoutExtension = Path.GetFileNameWithoutExtension(sourcePath);

        return target switch
        {
            JavaCompilationTarget.Jar => Path.Combine(directory, $"{fileNameWithoutExtension}.jar"),
            JavaCompilationTarget.ClassDirectory => Path.Combine(directory, $"{fileNameWithoutExtension}.classes"),
            _ => throw new NotSupportedException($"Unsupported compilation target '{target}'.")
        };
    }

    private static string CreateTemporaryOutputPath(string fileName, JavaCompilationTarget target)
    {
        var fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);
        var tempRoot = Path.Combine(Path.GetTempPath(), $"igdrasil-java-artifact-{Guid.NewGuid():N}");

        return target switch
        {
            JavaCompilationTarget.Jar => Path.Combine(tempRoot, $"{fileNameWithoutExtension}.jar"),
            JavaCompilationTarget.ClassDirectory => Path.Combine(tempRoot, $"{fileNameWithoutExtension}.classes"),
            _ => throw new NotSupportedException($"Unsupported compilation target '{target}'.")
        };
    }

    private static void EnsureParentDirectory(string outputPath, JavaCompilationTarget target)
    {
        if (target == JavaCompilationTarget.ClassDirectory)
        {
            Directory.CreateDirectory(outputPath);
            return;
        }

        var parentDirectory = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrWhiteSpace(parentDirectory))
        {
            Directory.CreateDirectory(parentDirectory);
        }
    }

    private static void CreateJarFromDirectory(string sourceDirectory, string outputJarPath)
    {
        if (File.Exists(outputJarPath))
        {
            File.Delete(outputJarPath);
        }

        ZipFile.CreateFromDirectory(sourceDirectory, outputJarPath);
    }

    private static void CopyDirectory(string sourceDirectory, string destinationDirectory)
    {
        if (Directory.Exists(destinationDirectory))
        {
            Directory.Delete(destinationDirectory, recursive: true);
        }

        Directory.CreateDirectory(destinationDirectory);

        foreach (var file in Directory.GetFiles(sourceDirectory, "*", SearchOption.AllDirectories))
        {
            var relativePath = Path.GetRelativePath(sourceDirectory, file);
            var destinationPath = Path.Combine(destinationDirectory, relativePath);
            var destinationParent = Path.GetDirectoryName(destinationPath);
            if (!string.IsNullOrWhiteSpace(destinationParent))
            {
                Directory.CreateDirectory(destinationParent);
            }

            File.Copy(file, destinationPath, overwrite: true);
        }
    }

    private static string EnsureExtension(string fileName, JavaSourceLanguage language)
    {
        var expectedExtension = language == JavaSourceLanguage.Java
            ? DefaultJavaSourceExtension
            : DefaultKotlinSourceExtension;

        return Path.HasExtension(fileName) ? fileName : $"{fileName}{expectedExtension}";
    }

    private static string Quote(string value) => $"\"{value}\"";

    private static string TryReadSourceText(string sourcePath)
    {
        try
        {
            return File.ReadAllText(sourcePath);
        }
        catch
        {
            return string.Empty;
        }
    }

    private static void TryDeleteDirectory(string path)
    {
        try
        {
            if (Directory.Exists(path))
            {
                Directory.Delete(path, recursive: true);
            }
        }
        catch
        {
        }
    }
}

internal sealed record JavaCompilationInputs(
    string WorkingDirectory,
    IReadOnlyList<string> SourceFiles,
    string? ClassPath);

public sealed record JavaCompilationResult(
    JavaSourceLanguage Language,
    JavaCompilationTarget Target,
    string OutputPath,
    byte[] ArtifactBytes,
    string StandardOutput,
    string StandardError)
{
    public Stream OpenReadStream()
    {
        if (Target != JavaCompilationTarget.Jar)
        {
            throw new InvalidOperationException("Only JAR compilation results can be opened as a single artifact stream.");
        }

        return File.OpenRead(OutputPath);
    }
}

public enum JavaSourceLanguage
{
    Java,
    Kotlin
}

public enum JavaCompilationTarget
{
    Jar,
    ClassDirectory
}
