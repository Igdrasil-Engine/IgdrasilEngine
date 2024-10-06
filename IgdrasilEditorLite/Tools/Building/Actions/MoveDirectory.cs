using System.IO;

namespace IgdrasilEditorLite.Tools.Building.Actions;

public class MoveDirectory : IBuildAction
{
    public string SourcePath;
    public string TargetPath;
    public void Execute(Dictionary<string, object?> env)
    {
        Directory.Move($"{ProjectManager.ProjectPath}/{SourcePath}", TargetPath);
    }
}