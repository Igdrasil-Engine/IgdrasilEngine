namespace IgdrasilEngine.Engine.Render.UI_Old.DocmentSystem.Processing.Commands;

public class RgbaCommand : ICommand
{
    public string Name => "rgba";

    public void Execute(TextProcessor.Engine engine)
    {
        var a = engine.Pop();
        var b = engine.Pop();
        var g = engine.Pop();
        var r = engine.Pop();
        
        engine.Push($"#{Convert.ToHexString([byte.Parse(r), byte.Parse(g), byte.Parse(b), byte.Parse(a)])}");
    }
}