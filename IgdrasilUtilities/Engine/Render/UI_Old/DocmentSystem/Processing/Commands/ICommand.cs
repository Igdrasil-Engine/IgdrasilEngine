namespace IgdrasilEngine.Engine.Render.UI_Old.DocmentSystem.Processing.Commands;

public interface ICommand
{
    public string Name { get; }
    public void Execute(TextProcessor.Engine engine);
}