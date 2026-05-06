using System.Reflection;

namespace IgdrasilEngine.Engine.Utils;

public class Resources(Assembly assembly)
{
    public IReadOnlyList<string> GetResourceNames()
    {
        return assembly.GetManifestResourceNames();
    }
    
    public string? ReadAsText(string resourceName)
    {
        if (!assembly.GetManifestResourceNames().Contains(resourceName)) return null;
        using var stream = assembly.GetManifestResourceStream(resourceName);
        if (stream == null) return null;
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}