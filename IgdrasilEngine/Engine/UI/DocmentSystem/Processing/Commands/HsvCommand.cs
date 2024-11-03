using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.UI.DocmentSystem.Processing.Commands;

public class HsvCommand : ICommand
{
    public string Name => "hsva";

    public void Execute(TextProcessor.Engine engine)
    {
        var alpha = byte.Parse(engine.Pop());
        var value = double.Parse(engine.Pop());
        var saturation = double.Parse(engine.Pop());
        var hue = double.Parse(engine.Pop());

        var hi = Convert.ToInt32(System.Math.Floor(hue / 60)) % 6;
        var f = hue / 60 - System.Math.Floor(hue / 60);

        value *= 255;
        var v = (byte)Convert.ToInt32(value);
        var p = (byte)Convert.ToInt32(value * (1 - saturation));
        var q = (byte)Convert.ToInt32(value * (1 - f * saturation));
        var t = (byte)Convert.ToInt32(value * (1 - (1 - f) * saturation));

        engine.Push($"#{Convert.ToHexString(hi switch {
            0 => [v, t, p, alpha],
            1 => [q, v, p, alpha],
            2 => [p, v, t, alpha],
            3 => [p, q, v, alpha],
            4 => [t, p, v, alpha],
            _ => [v, p, q, alpha],
        })}");
    }
}