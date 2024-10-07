using System.IO;
using IgdrasilEngine.Engine.Utils;

namespace IgdrasilEditorLite.Tools.Building.Actions;

public class AddFile : IBuildAction
{
    public string Path;
    public string Content;
    
    public void Execute(Dictionary<string, object?> env)
    {
        File.WriteAllText($"{ProjectManager.ProjectPath}/{Path}", 
            Content.Format(env.Select(pair => (pair.Key, pair.Value?.ToString() ?? "")).ToDictionary()));
    }
}