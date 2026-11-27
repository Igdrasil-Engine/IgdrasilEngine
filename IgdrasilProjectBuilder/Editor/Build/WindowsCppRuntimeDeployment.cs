namespace IgdrasilEngine.Editor.Build;

internal static class WindowsCppRuntimeDeployment
{
    public static IReadOnlyList<string> Copy(ProjectBuildRequest request)
    {
        var msbuild = ProjectLauncherBuilder.FindMsBuildPath()
            ?? throw new InvalidOperationException("Portable Windows builds require Visual C++ Build Tools to package their native runtime DLLs.");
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
            foreach (var directory in new[] { request.DistributionDirectory, Path.Combine(request.DistributionDirectory, "runtime") })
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
