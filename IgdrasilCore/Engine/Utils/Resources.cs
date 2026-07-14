using System.Reflection;

namespace IgdrasilEngine.Engine.Utils;

public class Resources(Assembly assembly)
{
    public IReadOnlyList<string> GetResourceNames()
    {
        return assembly.GetManifestResourceNames();
    }
    
    public Stream? GetStream(string resourceName) => 
        assembly.GetManifestResourceNames().Contains(resourceName)
            ? assembly.GetManifestResourceStream(resourceName)
            : null;

    public string? ReadAsText(string resourceName)
    {
        using var stream = GetStream(resourceName);
        if (stream == null) return null;
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}