using System.IO;

namespace IgdrasilEditorLite.Tools.Building.Actions;

public class AddFile : IBuildAction
{
    public string Path;
    public string Content;
    
    public void Execute(Dictionary<string, object?> env)
    {
        File.WriteAllText($"{ProjectManager.ProjectPath}/{Path}", StringFormat(Content, env));
    }
    private static string StringFormat(string format, IDictionary<string, object?> values)
    {
        return values.Aggregate(format, (current, p) => 
            current.Replace("{" + p.Key + "}", p.Value?.ToString()));
    }
}