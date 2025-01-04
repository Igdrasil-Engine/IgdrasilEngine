namespace IgdrasilUtilities.Engine.AI;

public interface IModule
{
    public string Keyword { get; }
    string ArgumentDescription { get; }
    public string Description { get; }
    public string Execute(string args);
}