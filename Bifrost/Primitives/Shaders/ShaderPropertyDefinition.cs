using System.Globalization;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Bifrost.Enums;
using IgdrasilEngine.Engine.Mathematics.Vectors;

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
        ShaderPropertyType.Texture2D => TrimQuotes(DefaultValue),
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
            _ => Convert.ToString(value, CultureInfo.InvariantCulture) ?? "\"\""
        };
    }

    public static ShaderPropertyType FromUniformType(GraphicsType type) => type switch
    {
        GraphicsType.Int => ShaderPropertyType.Int,
        GraphicsType.UnsignedInt => ShaderPropertyType.UInt,
        GraphicsType.Float => ShaderPropertyType.Float,
        GraphicsType.Double => ShaderPropertyType.Double,
        GraphicsType.FloatVector2 => ShaderPropertyType.Vector2,
        GraphicsType.FloatVector3 => ShaderPropertyType.Vector3,
        GraphicsType.FloatVector4 => ShaderPropertyType.Vector4,
        GraphicsType.Sampler2D => ShaderPropertyType.Texture2D,
        _ => ShaderPropertyType.String
    };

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
}
