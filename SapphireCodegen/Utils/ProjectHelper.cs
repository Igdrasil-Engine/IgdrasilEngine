using System.Collections;

namespace SapphireCodegen.Utils;

public class ProjectHelper
{
    public static List<string> GetProjectDependencies(string filePath)
    {
        var lines = File.ReadAllLines(filePath);
        return (from line in lines
                select line.Trim()
                into trimmedLine
                where trimmedLine.StartsWith("<ProjectReference Include=")
                let startIndex = trimmedLine.IndexOf('"') + 1
                let endIndex = trimmedLine.IndexOf('"', startIndex)
                select trimmedLine.Substring(startIndex, endIndex - startIndex)
                into relativePath
                select Path.GetFullPath(Path.Combine(Path.GetDirectoryName(filePath) ?? string.Empty, relativePath)))
            .ToList();
    }

    public static IReadOnlyDictionary<string, object> ResolveModuleParameters(string filePath)
    {
        var path = Path.GetDirectoryName(filePath) ?? string.Empty;
        var pathConfigFile = Path.Combine(path, "module_params.yml");
        return File.Exists(pathConfigFile) ? YamlConfig.LoadFromFile(pathConfigFile) : new Dictionary<string, object>();
    }
}