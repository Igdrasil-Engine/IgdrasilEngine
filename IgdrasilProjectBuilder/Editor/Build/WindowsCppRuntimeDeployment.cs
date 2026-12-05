namespace IgdrasilEngine.Editor.Build;

internal static class WindowsCppRuntimeDeployment
{
    public static IReadOnlyList<string> Copy(ProjectBuildRequest request, IReadOnlyList<string>? destinationDirectories = null)
    {
        var msbuild = ProjectLauncherBuilder.FindMsBuildPath()
            ?? throw new InvalidOperationException("Windows native runtime packaging requires Visual C++ Build Tools to supply redistributable DLLs.");
        for (var root = new DirectoryInfo(Path.GetDirectoryName(msbuild)!); root is not null; root = root.Parent)
        {
            var redist = Path.Combine(root.FullName, "VC", "Redist", "MSVC");
            if (!Directory.Exists(redist)) continue;
            var crtDirectory = Directory.GetDirectories(redist)
                .Where(path => Version.TryParse(Path.GetFileName(path), out _))
                .OrderByDescending(path => Version.Parse(Path.GetFileName(path)))
                .Select(path => Path.Combine(path, "x64"))
                .Where(Directory.Exists)
                .SelectMany(path => Directory.GetDirectories(path, "Microsoft.VC*.CRT"))
                .FirstOrDefault();
            if (crtDirectory is null) continue;

            var files = new List<string>();
            foreach (var directory in destinationDirectories ?? [request.DistributionDirectory, Path.Combine(request.DistributionDirectory, "runtime")])
            {
                Directory.CreateDirectory(directory);
                foreach (var source in Directory.GetFiles(crtDirectory, "*.dll"))
                {
                    var destination = Path.Combine(directory, Path.GetFileName(source));
                    File.Copy(source, destination, overwrite: true);
                    files.Add(destination);
                }
            }
            return files;
        }
        throw new DirectoryNotFoundException("Visual C++ x64 redistributable DLLs were not found under VC/Redist/MSVC. Install the Visual C++ runtime redistributable component in Build Tools.");
    }
}
