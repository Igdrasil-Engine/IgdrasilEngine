using IgdrasilEngine.Engine.Math.Boxes;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.Utils;
using SharpFont;

namespace IgdrasilEngine.Engine.Graphics.Structures;

public class Font
{
    private static readonly Library Library = new();
    public string Name { get; private set; }
    private Dictionary<char, FBox2> Characters { get; set; } = new();
    private float _scale;

    public Font(string name, string path, float size = 26.6f, LoadTarget target = LoadTarget.Normal, int atlasMargin = 1)
    {
        Name = name;
        using var face = new Face(Library, path);
        ParseFont(target, size, face, atlasMargin);
    }
    public Font(string name, byte[] data, float size = 26.6f, LoadTarget target = LoadTarget.Normal, int atlasMargin = 1)
    {
        Name = name;
        using (var stream = File.Open("temp.bin", FileMode.OpenOrCreate, FileAccess.Write, FileShare.Read))
            stream.Write(data, 0, data.Length);
        var face = new Face(Library, "temp.bin");
        ParseFont(target, size, face, atlasMargin);
        face.Dispose();
        File.Delete("temp.bin");
    }

    public FVector2? GetStringSize(string text, float size)
    {
        var x = 0f;
        var y = 0f;
        foreach (var charSize in text.Select(GetCharacterSize))
        {
            x += charSize.X;
            y = MathF.Max(y, charSize.Y);
        }
        return new FVector2(x, y);
    }

    private void ParseFont(LoadTarget target, float size, Face face, int atlasMargin)
    {
        face.SetCharSize(0, size, 0, 96);
        var c = face.GetFirstChar(out var glyphId);

        float avgSize = 0;
        List<(RawImage img, uint ch)> data = []; 
        while (c != 0)
        {
            face.LoadGlyph(glyphId, LoadFlags.Render, target);
            var bitmap = face.Glyph.Bitmap;
            if (bitmap.Width > 0 && bitmap.Rows > 0)
            {
                data.Add(new ValueTuple<RawImage, uint>(new RawImage(
                    (uint)bitmap.Width, (uint)bitmap.Rows, bitmap.BufferData
                ), c));
                avgSize += bitmap.Rows;
            }
            c = face.GetNextChar(c, out glyphId);
        }

        var atlas = AtlasGenerator.GenerateAtlas(
            data.Select(pair => pair.img).ToList(), 
            out var remappers,
            atlasMargin
        );
        // atlas.SavePng(File.Open("temp.png", FileMode.Create, FileAccess.Write, FileShare.None));

        _scale = 0;
        for (var i = 0; i < remappers.Count; i++)
        {
            _scale += remappers[i].UV.Size.Y;
            Characters.Add((char)data[i].ch, remappers[i].UV);
        }
        _scale = 0.01f * avgSize / _scale;
        Igdrasil.LoadTexture(Name, atlas);
    }

    public FBox2 GetCharacterUV(char c) => Characters.GetValueOrDefault(c);
    public FVector2 GetCharacterSize(char c) => GetCharacterUV(c).Size * _scale;
}