using System.IO;

namespace IgdrasilEditorLite.Tools.Building.Actions;

public class MoveFile : IBuildAction
{
    public string SourcePath;
    public string TargetPath;
    public void Execute(Dictionary<string, object?> env)
    {
        File.Move($"{ProjectManager.ProjectPath}/{SourcePath}", TargetPath);
    }
}