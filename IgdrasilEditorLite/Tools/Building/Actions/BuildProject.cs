using IgdrasilAuto.Editor.Tools;
using IgdrasilAuto.Editor.Tools.Packing;
using Microsoft.Build.Framework;

namespace IgdrasilEditorLite.Tools.Building.Actions;

public class BuildProject : IBuildAction
{
    public string? LoggerListVar;

    public void Execute(Dictionary<string, object?> env)
    {
        // TODO: Project Build Pipeline
        // AssetPacker.PackAssets()

        if (LoggerListVar == null || !env.TryGetValue(LoggerListVar, out var value))
            ProjectManager.Project?.Build();
        else if (value is List<ILogger> loggers)
            ProjectManager.Project?.Build(loggers);
        else
            throw new ArgumentException($"Variable {LoggerListVar} with wrong type!");
    }

}
