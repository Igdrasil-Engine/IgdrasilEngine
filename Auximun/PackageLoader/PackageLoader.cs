using System.Reflection;

namespace Auximun.PackageLoader;

public class PackageLoader
{
    
    public void LoadPackages(string root)
    {
        foreach (var directory in Directory.EnumerateDirectories(root))
            LoadPackage(directory);
    }
    
    public void LoadPackage(string directory)
    {
        var assets = Directory.EnumerateFiles(directory, "*.asset", SearchOption.AllDirectories);
        foreach (var asset in assets)
        {
            
        }
        
        var simpleObjects = Directory.EnumerateFiles(directory, "*.json", SearchOption.AllDirectories);
        foreach (var objects in simpleObjects)
        {
            
        }
        var dlls = Directory.EnumerateFiles(directory, "*.dll", SearchOption.AllDirectories);
        foreach (var dll in dlls)
        {
            var assembly = Assembly.LoadFrom(dll);
        }
    }
}