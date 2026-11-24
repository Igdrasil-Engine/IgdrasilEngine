using IgdrasilEngine.Engine.Mathematics.Vectors;
using IgdrasilEngine.Engine.Bifrost.Forge;

internal static class CubeData
{
    internal static ForgeVertex[] Vertices()
    {
        FVector3[][] faces =
        [
            [new(-1,-1,1), new(1,-1,1), new(1,1,1), new(-1,1,1)],
            [new(1,-1,-1), new(-1,-1,-1), new(-1,1,-1), new(1,1,-1)],
            [new(1,-1,1), new(1,-1,-1), new(1,1,-1), new(1,1,1)],
            [new(-1,-1,-1), new(-1,-1,1), new(-1,1,1), new(-1,1,-1)],
            [new(-1,1,1), new(1,1,1), new(1,1,-1), new(-1,1,-1)],
            [new(-1,-1,-1), new(1,-1,-1), new(1,-1,1), new(-1,-1,1)]
        ];
        FVector3[] normals = [FVector3.Forward, -FVector3.Forward, FVector3.Right, -FVector3.Right, FVector3.Up, -FVector3.Up];
        FVector2[] uv = [new(0,1), new(1,1), new(1,0), new(0,0)];
        var vertices = new ForgeVertex[24];
        for (var face = 0; face < 6; face++)
            for (var corner = 0; corner < 4; corner++)
                vertices[face * 4 + corner] = new ForgeVertex(faces[face][corner], uv[corner], normals[face]);
        return vertices;
    }

    internal static uint[] Indices()
    {
        var indices = new uint[36];
        uint[] pattern = [0, 1, 2, 2, 3, 0];
        for (uint face = 0; face < 6; face++)
            for (var i = 0; i < 6; i++) indices[face * 6 + i] = face * 4 + pattern[i];
        return indices;
    }

    internal static byte[] Checkerboard()
    {
        var pixels = new byte[64 * 64 * 4];
        for (var y = 0; y < 64; y++) for (var x = 0; x < 64; x++)
        {
            var light = (x / 8 + y / 8) % 2 == 0;
            var offset = (y * 64 + x) * 4;
            pixels[offset] = (byte)(light ? 235 : 28); pixels[offset + 1] = (byte)(light ? 220 : 105);
            pixels[offset + 2] = (byte)(light ? 180 : 185); pixels[offset + 3] = 255;
        }
        return pixels;
    }
}
