using System.Security.Cryptography;
using System.Text;
using System.Xml.Linq;

namespace IgdrasilEngine.Editor.Build;

/// <summary>Content identity for an engine-owned Windows native build, independent of copied file timestamps.</summary>
internal static class BifrostBuildStamp
{
    internal static string Compute(string project, string configuration)
    {
        var root=Path.GetDirectoryName(Path.GetFullPath(project))!;
        using var hash=IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        void Text(string value) => hash.AppendData(Encoding.UTF8.GetBytes(value+"\0"));
        void FileContent(string path,string name)
        {
            Text(name);
            using var input=File.OpenRead(path);
            hash.AppendData(SHA256.HashData(input));
        }
        Text("Bifrost-Windows-x64-clean-build-v1");Text(configuration);
        FileContent(project,Path.GetFileName(project));
        var source=Path.Combine(root,"Bifrost");
        if(Directory.Exists(source))
            foreach(var file in Directory.EnumerateFiles(source,"*",SearchOption.AllDirectories)
                .Where(p=>Path.GetExtension(p) is ".cpp" or ".h" or ".hpp" or ".inl")
                .OrderBy(p=>p,StringComparer.Ordinal))
                FileContent(file,Path.GetRelativePath(root,file));
        // Vulkan-Hpp inline accessors and dispatch types are compiled into many
        // translation units. SDK replacement also invalidates the whole build.
        var xml=XDocument.Load(project);
        foreach(var property in new[]{"VulkanSdkDir","GlfwSdkDirX64"})
        {
            var value=xml.Descendants().FirstOrDefault(e=>e.Name.LocalName==property)?.Value.Trim();
            if(string.IsNullOrEmpty(value) || value.Contains("$(",StringComparison.Ordinal))continue;
            var directory=Path.GetFullPath(value,root);Text(property);Text(directory);
            var include=Path.Combine(directory,"Include");
            if(!Directory.Exists(include))continue;
            foreach(var file in Directory.EnumerateFiles(include,"*",SearchOption.AllDirectories)
                .Where(p=>Path.GetExtension(p) is ".h" or ".hpp" or ".inl")
                .OrderBy(p=>p,StringComparer.Ordinal))
                FileContent(file,property+"/"+Path.GetRelativePath(include,file));
        }
        return Convert.ToHexString(hash.GetHashAndReset());
    }

    internal static bool IsCurrent(string library,string fingerprint)
    {
        if(!File.Exists(library) || !File.Exists(library+".forge-build"))return false;
        try
        {
            var lines=File.ReadAllLines(library+".forge-build");
            return lines.Length==2 && lines[0]==fingerprint && lines[1]==LibraryHash(library);
        }
        catch(IOException){return false;}
    }

    internal static void Record(string library,string fingerprint)
        => File.WriteAllLines(library+".forge-build",[fingerprint,LibraryHash(library)]);

    private static string LibraryHash(string library)
    {
        using var input=File.OpenRead(library);
        return Convert.ToHexString(SHA256.HashData(input));
    }
}