using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Render.UI_Old.DocmentSystem.Processing;

public static class Converters
{
     public static string? EncodeShiftBox(ShiftBox box, ShiftBox defaultValue)
     {
         if (Equals(box, defaultValue)) return null;
        if (MathF.Abs(box.Top - box.Bottom) < 1e-5 && MathF.Abs(box.Left - box.Right) < 1e-5)
            return MathF.Abs(box.Top - box.Left) < 1e-5 ? $"{box.Top}" : $"{box.Top} {box.Left}";
        return $"{box.Top} {box.Bottom} {box.Left} {box.Right}";
    }
    public static ShiftBox ParseShiftBox(string? value, ShiftBox defaultValue)
    {
        if (value is null) return defaultValue;
        var str = TextProcessor.Execute($"\"{value}\"", new Dictionary<string, string>()).Split(" ");
        return str.Length switch
        {
            1 => new ShiftBox(int.Parse(str[0])),
            2 => new ShiftBox(int.Parse(str[0]), int.Parse(str[1])),
            4 => new ShiftBox(int.Parse(str[0]), int.Parse(str[1]), int.Parse(str[2]), int.Parse(str[3])),
            _ => throw new Exception($"Invalid value {value}")
        };
    }
    
    
    public static string? EncodeColor(FVector4 color, FVector4 defaultValue)
    {
        if (Equals(color, defaultValue)) return null;
        var str = Convert.ToHexString(new[]
        {
            (byte)(color.X * 255),
            (byte)(color.Y * 255),
            (byte)(color.Z * 255),
            (byte)(color.W * 255)
        });
        if (str[0] != str[1] || str[2] != str[3] || str[4] != str[5] || str[6] != str[7]) return "#" + str;
        
        str = $"{str[0]}{str[2]}{str[4]}{(str[6] != '0' ? str[6] : "")}";
        if (str.Trim(str[0]) == "") str = $"{str[0]}";
        
        return "#" + str;
    }

    public static FVector4 ParseColor(string? value, FVector4 defaultValue)
    {
        if (value is null) return defaultValue;
        if (!value.StartsWith("#"))
            throw new Exception($"Invalid value {value}");

        var str = TextProcessor.Execute($"\"{value}\"", new Dictionary<string, string>())[1..];
        switch (str.Length)
        {
            case 1:
                str = string.Concat(Enumerable.Repeat(str, 8));
                break;
            case 2:
                str = string.Concat(Enumerable.Repeat(str, 4));
                break;
            case 3:
                str = $"{str[0]}{str[0]}{str[1]}{str[1]}{str[2]}{str[2]}00";
                break;
            case 4:
                str = $"{str[0]}{str[0]}{str[1]}{str[1]}{str[2]}{str[2]}{str[3]}{str[3]}";
                break;
            case 6:
                str += "00";
                break;
            case 8:
                break;
            default:
                throw new Exception($"Invalid value {value}");
        }

        var color = Convert.FromHexString(str);
        return new FVector4(
            (float)color[0] / 255,
            (float)color[1] / 255,
            (float)color[2] / 255,
            (float)color[3] / 255
        );
    }
}