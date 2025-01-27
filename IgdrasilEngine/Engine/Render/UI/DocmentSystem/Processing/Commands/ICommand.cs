namespace IgdrasilEngine.Engine.Render.UI.DocmentSystem.Processing.Commands;

public interface ICommand
{
    public string Name { get; }
    public void Execute(TextProcessor.Engine engine);
}