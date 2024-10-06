namespace IgdrasilEditorLite.Tools.Building.Actions;

public class AddVariable<T> : IBuildAction
{
    public string Name;
    public T? Data;
    public void Execute(Dictionary<string, object?> env)
    {
        env.Add(Name, Data);
    }
}