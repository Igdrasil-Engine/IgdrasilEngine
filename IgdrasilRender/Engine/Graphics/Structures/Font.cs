using IgdrasilEngine.Engine.Mathematics.Boxes;
using IgdrasilEngine.Engine.Mathematics.Vectors;
using IgdrasilEngine.Engine.Utils;
using SharpFont;

namespace IgdrasilEngine.Engine.Graphics.Structures;
/// <summary>
/// Класс для работы со шрифтами
/// </summary>
public class Font
{
    /// <summary>
    /// Библиотека FreeType
    /// </summary>
    private static readonly Library Library = new();
    /// <summary>
    /// Имя шрифта
    /// </summary>
    public string Name { get; private set; }
    /// <summary>
    /// Словарь символов и их UV координат в атласе
    /// </summary>
    private Dictionary<char, FBox2> Characters { get; set; } = [];
    /// <summary>
    /// Масштаб шрифта
    /// </summary>
    private float _scale;
    /// <summary>
    /// Создает шрифт из файла или из массива байт
    /// </summary>
    /// <param name="name">Имя шрифта</param>
    /// <param name="path">Путь к файлу шрифта</param>
    /// <param name="size">Размер шрифта</param>
    /// <param name="target">Цель загрузки шрифта</param>
    /// <param name="atlasMargin">Отступы в атласе</param>
    public Font(string name, string path, float size = 26.6f, LoadTarget target = LoadTarget.Normal, int atlasMargin = 1)
    {
        Name = name;
        using var face = new Face(Library, path);
        ParseFont(target, size, face, atlasMargin);
    }
    /// <summary>
    /// Создает шрифт из массива байт
    /// </summary>
    /// <param name="name">Имя шрифта</param>
    /// <param name="data">Массив байт шрифта</param>
    /// <param name="size">Размер шрифта</param>
    /// <param name="target">Цель загрузки шрифта</param>
    /// <param name="atlasMargin">Отступы в атласе</param>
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
    /// <summary>
    /// Получает размер строки в пикселях
    /// </summary>
    /// <param name="text">Текст строки</param>
    /// <param name="size">Размер шрифта</param>
    /// <returns>Размер строки в пикселях</returns>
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
    /// <summary>
    /// Парсит шрифт и создает атлас текстур
    /// </summary>
    /// <param name="target">Цель загрузки шрифта</param>
    /// <param name="size">Размер шрифта</param>
    /// <param name="face">Объект шрифта FreeType</param>
    /// <param name="atlasMargin">Отступы в атласе</param>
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
            atlasMargin,
            Name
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
    /// <summary>
    /// Получает UV координаты символа
    /// </summary>
    /// <param name="c">Символ</param>
    /// <returns>UV координаты символа</returns>
    public FBox2 GetCharacterUV(char c) => Characters.GetValueOrDefault(c);
    /// <summary>
    /// Получает размер символа в пикселях
    /// </summary>
    /// <param name="c">Символ</param>
    /// <returns>Размер символа в пикселях</returns>
    public FVector2 GetCharacterSize(char c) => GetCharacterUV(c).Size * _scale;
}