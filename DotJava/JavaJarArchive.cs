using System.IO.Compression;

namespace DotJava;

public sealed class JavaJarArchive
{
    private JavaJarArchive(
        string? sourcePath,
        IReadOnlyDictionary<string, JavaClassFile> classes,
        IReadOnlyDictionary<string, byte[]> resources)
    {
        SourcePath = sourcePath;
        Classes = classes;
        Resources = resources;
    }

    public string? SourcePath { get; }

    public IReadOnlyDictionary<string, JavaClassFile> Classes { get; }

    public IReadOnlyDictionary<string, byte[]> Resources { get; }

    public static JavaJarArchive Create(
        IReadOnlyDictionary<string, JavaClassFile> classes,
        IReadOnlyDictionary<string, byte[]>? resources = null,
        string? sourcePath = null)
    {
        ArgumentNullException.ThrowIfNull(classes);

        return new JavaJarArchive(
            sourcePath,
            new Dictionary<string, JavaClassFile>(classes, StringComparer.Ordinal),
            resources is null
                ? new Dictionary<string, byte[]>(StringComparer.Ordinal)
                : new Dictionary<string, byte[]>(resources, StringComparer.Ordinal));
    }

    public static JavaJarArchive Open(string jarPath)
    {
        ArgumentException.ThrowIfNullOrEmpty(jarPath);

        using var stream = File.OpenRead(jarPath);
        return Open(stream, jarPath);
    }

    public static JavaJarArchive Open(Stream jarStream, string? sourcePath = null)
    {
        ArgumentNullException.ThrowIfNull(jarStream);

        using var archive = new ZipArchive(jarStream, ZipArchiveMode.Read, leaveOpen: true);
        var classes = new Dictionary<string, JavaClassFile>(StringComparer.Ordinal);
        var resources = new Dictionary<string, byte[]>(StringComparer.Ordinal);

        foreach (var entry in archive.Entries)
        {
            if (string.IsNullOrEmpty(entry.Name))
            {
                continue;
            }

            using var entryStream = entry.Open();
            using var memory = new MemoryStream();
            entryStream.CopyTo(memory);
            var bytes = memory.ToArray();

            if (entry.FullName.EndsWith(".class", StringComparison.OrdinalIgnoreCase))
            {
                var classFile = JavaClassFile.Parse(bytes);
                classes[classFile.ThisClassName] = classFile;
            }
            else
            {
                resources[entry.FullName.Replace('\\', '/')] = bytes;
            }
        }

        return new JavaJarArchive(sourcePath, classes, resources);
    }
}
