using IgdrasilEngine.Engine.Mathematics.Boxes;
using IgdrasilEngine.Engine.Mathematics.Vectors;

namespace IgdrasilEngine.Testing.Visual;

public sealed class EngineVisualFrame
{
    public EngineVisualFrame(IVector2 size, byte[] pixels)
    {
        Size = size;
        Pixels = pixels;
    }

    public IVector2 Size { get; }

    public byte[] Pixels { get; }

    public int Width => Size.X;

    public int Height => Size.Y;

    public int CountApproxPixels(byte red, byte green, byte blue, byte tolerance = 4, byte minAlpha = 1, IBox2? zone = null)
    {
        var count = 0;

        var width = zone?.Max.X ?? Width;
        var height = zone?.Max.Y ?? Height;
        
        for (var y = zone?.Min.Y ?? 0; y < width; y++)
        for (var x = zone?.Min.X ?? 0; x < height; x++)
        {
            var i = (y * Width + x) * 4;
            if (Math.Abs(Pixels[i] - red) <= tolerance &&
                Math.Abs(Pixels[i + 1] - green) <= tolerance &&
                Math.Abs(Pixels[i + 2] - blue) <= tolerance &&
                Pixels[i + 3] >= minAlpha)
                count++;
        }

        return count;
    }
}
