using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Mathematics.Vectors;

namespace IgdrasilEngine.Testing.Visual;

public static class TestImages
{
    public static RawImage Checkerboard(
        uint width,
        uint height,
        int cellSize,
        FVector4 first,
        FVector4 second)
    {
        var image = new RawImage(width, height);

        for (var y = 0; y < height; y++)
        for (var x = 0; x < width; x++)
        {
            var cellX = x / cellSize;
            var cellY = y / cellSize;
            var color = (cellX + cellY) % 2 == 0 ? first : second;
            image.DrawPixel((int)x, (int)y, color);
        }

        return image;
    }
}
