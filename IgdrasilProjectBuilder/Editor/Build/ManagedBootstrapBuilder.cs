using System.Text;

namespace IgdrasilEngine.Editor.Build;

public sealed class ManagedBootstrapBuilder
{
    public async Task<string> BuildAsync(
        ManagedBootstrapBuildRequest request,
        IProgress<string>? progress = null,
        CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(request.OutputDirectory);
        var bootstrapProjectDirectory = Path.GetDirectoryName(request.BootstrapProjectPath)
                                        ?? Directory.GetCurrentDirectory();
        var embeddedConfigPath = Path.Combine(bootstrapProjectDirectory, "EmbeddedBootstrapConfiguration.g.cs");

        try
        {
            await File.WriteAllTextAsync(
                embeddedConfigPath,
                BuildEmbeddedBootstrapConfiguration(request),
                Encoding.UTF8,
                cancellationToken);

            await ProcessRunner.RunAsync(
                "dotnet",
                [
                    "publish",
                    request.BootstrapProjectPath,
                    "-c", request.Configuration,
                    "-o", request.OutputDirectory
                ],
                bootstrapProjectDirectory,
                progress,
                cancellationToken);

            RenamePublishedArtifacts(request);
        }
        finally
        {
            if (File.Exists(embeddedConfigPath))
                File.Delete(embeddedConfigPath);
        }

        return Path.Combine(request.OutputDirectory, $"{request.BootstrapAssemblyName}.dll");
    }

    private static void RenamePublishedArtifacts(ManagedBootstrapBuildRequest request)
    {
        const string sourceAssemblyName = "IgdrasilManagedBootstrap";
        RenameIfExists(
            Path.Combine(request.OutputDirectory, $"{sourceAssemblyName}.dll"),
            Path.Combine(request.OutputDirectory, $"{request.BootstrapAssemblyName}.dll"));
        RenameIfExists(
            Path.Combine(request.OutputDirectory, $"{sourceAssemblyName}.deps.json"),
            Path.Combine(request.OutputDirectory, $"{request.BootstrapAssemblyName}.deps.json"));
        RenameIfExists(
            Path.Combine(request.OutputDirectory, $"{sourceAssemblyName}.runtimeconfig.json"),
            Path.Combine(request.OutputDirectory, $"{request.BootstrapAssemblyName}.runtimeconfig.json"));
        RenameIfExists(
            Path.Combine(request.OutputDirectory, $"{sourceAssemblyName}.pdb"),
            Path.Combine(request.OutputDirectory, $"{request.BootstrapAssemblyName}.pdb"));

        DeleteIfExists(Path.Combine(request.OutputDirectory, $"{sourceAssemblyName}.exe"));
        DeleteIfExists(Path.Combine(request.OutputDirectory, $"{sourceAssemblyName}.xml"));
    }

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

    private static void DeleteIfExists(string path)
    {
        if (File.Exists(path))
            File.Delete(path);
    }

    private static string BuildEmbeddedBootstrapConfiguration(ManagedBootstrapBuildRequest request) =>
        $$"""
          namespace IgdrasilManagedBootstrap;

          internal static class EmbeddedBootstrapConfiguration
          {
              public static BootstrapConfiguration Create() => new()
              {
                  BundleFile = "{{EscapeCSharp(request.BundleFileName)}}",
                  BundleSecret = "{{EscapeCSharp(request.BundleSecret)}}",
                  BundleEncrypted = {{request.BundleEncrypted.ToString().ToLowerInvariant()}},
                  EntryAssembly = "{{EscapeCSharp(request.GameAssemblyName)}}",
                  WindowTitle = "{{EscapeCSharp(request.WindowTitle)}}",
                  WindowWidth = {{FormatNullableInt(request.WindowWidth)}},
                  WindowHeight = {{FormatNullableInt(request.WindowHeight)}}
              };
          }
          """;

    private static string EscapeCSharp(string value) =>
        value.Replace("\\", "\\\\", StringComparison.Ordinal)
            .Replace("\"", "\\\"", StringComparison.Ordinal);

    private static string FormatNullableInt(int? value) =>
        value?.ToString() ?? "null";
}
