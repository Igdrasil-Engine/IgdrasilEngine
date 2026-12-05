using System.Globalization;
using System.Runtime.InteropServices;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Mathematics.Vectors;
using IgdrasilEngine.Engine.Mathematics.Matrices;

namespace IgdrasilEngine.Engine.Bifrost.Primitives.Shaders;

[Serializable]
public class ShaderPropertyDefinition : IEquatable<ShaderPropertyDefinition>
{
    [SerializableField] public ShaderPropertyType Type { get; private set; }
    [SerializableField] public string Name { get; private set; }
    [SerializableField] public string? DisplayName { get; private set; }
    [SerializableField] public string DefaultValue { get; private set; }

    private ShaderPropertyDefinition()
    {
        Type = ShaderPropertyType.Float;
        Name = "";
        DefaultValue = "0";
    }

    public ShaderPropertyDefinition(ShaderPropertyType type, string name, string defaultValue, string? displayName = null)
    {
        Type = type;
        Name = name;
        DisplayName = displayName;
        DefaultValue = defaultValue;
    }

    public object? CreateDefaultValue() => Type switch
    {
        ShaderPropertyType.Float => float.Parse(DefaultValue, CultureInfo.InvariantCulture),
        ShaderPropertyType.Double => double.Parse(DefaultValue, CultureInfo.InvariantCulture),
        ShaderPropertyType.Int => int.Parse(DefaultValue, CultureInfo.InvariantCulture),
        ShaderPropertyType.UInt => uint.Parse(DefaultValue, CultureInfo.InvariantCulture),
        ShaderPropertyType.Bool => bool.Parse(DefaultValue),
        ShaderPropertyType.Vector2 => ParseVector2(DefaultValue),
        ShaderPropertyType.Vector3 => ParseVector3(DefaultValue),
        ShaderPropertyType.Vector4 => ParseVector4(DefaultValue),
        ShaderPropertyType.Matrix2x2 => ParseMatrix(DefaultValue,2),
        ShaderPropertyType.Matrix3x3 => ParseMatrix(DefaultValue,3),
        ShaderPropertyType.Matrix4x4 => ParseMatrix(DefaultValue,4),
        ShaderPropertyType.Texture2D or ShaderPropertyType.UIntTexture2D => TrimQuotes(DefaultValue),
        ShaderPropertyType.String => TrimQuotes(DefaultValue),
        _ => DefaultValue
    };

    public static ShaderPropertyType ParseType(string value)
    {
        return value.Trim().ToLowerInvariant() switch
        {
            "float" => ShaderPropertyType.Float,
            "double" => ShaderPropertyType.Double,
            "int" => ShaderPropertyType.Int,
            "uint" => ShaderPropertyType.UInt,
            "bool" => ShaderPropertyType.Bool,
            "vector2" or "float2" => ShaderPropertyType.Vector2,
            "vector3" or "float3" => ShaderPropertyType.Vector3,
            "vector4" or "float4" or "color" => ShaderPropertyType.Vector4,
            "texture2d" or "sampler2d" or "texture" => ShaderPropertyType.Texture2D,
            "string" => ShaderPropertyType.String,
            "uinttexture2d" or "texture2duint" => ShaderPropertyType.UIntTexture2D,
            "float2x2" or "matrix2x2" => ShaderPropertyType.Matrix2x2,
            "float3x3" or "matrix3x3" => ShaderPropertyType.Matrix3x3,
            "float4x4" or "matrix4x4" or "matrix" => ShaderPropertyType.Matrix4x4,
            _ => throw new FormatException($"Unknown shader property type '{value}'.")
        };
    }

    public static string FormatValue(object? value)
    {
        return value switch
        {
            null => "\"\"",
            string str => $"\"{str}\"",
            bool boolean => boolean ? "true" : "false",
            float number => number.ToString(CultureInfo.InvariantCulture),
            double number => number.ToString(CultureInfo.InvariantCulture),
            int number => number.ToString(CultureInfo.InvariantCulture),
            uint number => number.ToString(CultureInfo.InvariantCulture),
            FVector2 vector => FormatVector(vector.X, vector.Y),
            FVector3 vector => FormatVector(vector.X, vector.Y, vector.Z),
            FVector4 vector => FormatVector(vector.X, vector.Y, vector.Z, vector.W),
            FMatrix2x2 matrix => FormatMatrix(matrix),
            FMatrix3x3 matrix => FormatMatrix(matrix),
            FMatrix4x4 matrix => FormatMatrix(matrix),
            _ => Convert.ToString(value, CultureInfo.InvariantCulture) ?? "\"\""
        };
    }

    public bool Equals(ShaderPropertyDefinition? other)
    {
        return other is not null
               && Type == other.Type
               && string.Equals(Name, other.Name, StringComparison.Ordinal)
               && string.Equals(DisplayName, other.DisplayName, StringComparison.Ordinal)
               && string.Equals(DefaultValue, other.DefaultValue, StringComparison.Ordinal);
    }

    public override bool Equals(object? obj) => obj is ShaderPropertyDefinition other && Equals(other);

    public override int GetHashCode() => HashCode.Combine((int)Type, Name, DisplayName, DefaultValue);

    private static string TrimQuotes(string value)
    {
        var text = value.Trim();
        return text.Length >= 2 && text[0] == '"' && text[^1] == '"'
            ? text[1..^1]
            : text;
    }

    private static float[] ParseVectorComponents(string value, int expectedCount)
    {
        var text = value.Trim();
        if (text.StartsWith("(") && text.EndsWith(")"))
            text = text[1..^1];

        var components = text.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .Select(item => float.Parse(item, CultureInfo.InvariantCulture))
            .ToArray();
        if (components.Length != expectedCount)
            throw new FormatException($"Vector value '{value}' must contain {expectedCount} components.");
        return components;
    }

    private static FVector2 ParseVector2(string value)
    {
        var components = ParseVectorComponents(value, 2);
        return new FVector2(components[0], components[1]);
    }

    private static FVector3 ParseVector3(string value)
    {
        var components = ParseVectorComponents(value, 3);
        return new FVector3(components[0], components[1], components[2]);
    }

    private static FVector4 ParseVector4(string value)
    {
        var components = ParseVectorComponents(value, 4);
        return new FVector4(components[0], components[1], components[2], components[3]);
    }

    private static string FormatVector(params float[] values) =>
        $"({string.Join(", ", values.Select(value => value.ToString(CultureInfo.InvariantCulture)))})";

    private static string FormatMatrix<T>(T value) where T : unmanaged =>
        FormatVector(MemoryMarshal.Cast<T,float>(MemoryMarshal.CreateReadOnlySpan(ref value,1)).ToArray());

    private static object ParseMatrix(string value, int size)
    {
        if (value.Trim().Equals("Identity",StringComparison.OrdinalIgnoreCase))
            return size switch { 2 => (object)FMatrix2x2.Identity, 3 => FMatrix3x3.Identity, _ => FMatrix4x4.Identity };
        var data = ParseVectorComponents(value,size * size);
        return size switch
        {
            2 => (object)new FMatrix2x2(data[0],data[1],data[2],data[3]),
            3 => new FMatrix3x3(data[0],data[1],data[2],data[3],data[4],data[5],data[6],data[7],data[8]),
            _ => new FMatrix4x4(data[0],data[1],data[2],data[3],data[4],data[5],data[6],data[7],data[8],data[9],data[10],data[11],data[12],data[13],data[14],data[15])
        };
    }
}
