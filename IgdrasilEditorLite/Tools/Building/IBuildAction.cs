namespace IgdrasilEditorLite.Tools.Building;

public interface IBuildAction
{
    public void Execute(Dictionary<string, object?> env);
}