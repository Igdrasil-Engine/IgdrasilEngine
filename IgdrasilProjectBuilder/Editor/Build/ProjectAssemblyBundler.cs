using System.Reflection.PortableExecutable;

namespace IgdrasilEngine.Editor.Build;

public sealed class ProjectAssemblyBundler
{
    private readonly AssemblyBundleWriter _writer = new();

    public AssemblyBundleResult Bundle(AssemblyBundleRequest request)
    {
        var excluded = request.ExcludedAssemblyNames
            .Select(NormalizeAssemblyName)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var assemblyPaths = Directory.GetFiles(request.InputDirectory, "*.dll", SearchOption.TopDirectoryOnly)
            .Where(path => !excluded.Contains(NormalizeAssemblyName(path)))
            .Where(IsManagedAssembly)
            .OrderBy(path => path, StringComparer.OrdinalIgnoreCase)
            .ToArray();

        _writer.Write(
            request.OutputFilePath,
            assemblyPaths,
            request.Encrypt,
            request.Secret);

        return new AssemblyBundleResult
        {
            OutputFilePath = request.OutputFilePath,
            BundledAssemblies = assemblyPaths.Select(Path.GetFullPath).ToArray()
        };
    }

    private static string NormalizeAssemblyName(string pathOrName)
    {
        var fileName = Path.GetFileName(pathOrName);
        return Path.GetFileNameWithoutExtension(fileName);
    }

    private static bool IsManagedAssembly(string path)
    {
        using var stream = File.OpenRead(path);
        using var image = new PEReader(stream);
        return image.HasMetadata;
    }
}
