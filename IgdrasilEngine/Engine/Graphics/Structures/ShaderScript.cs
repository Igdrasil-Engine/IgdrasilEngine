using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using Silk.NET.OpenGL;

namespace IgdrasilEngine.Engine.Graphics.Structures;

public struct ShaderScript : IEquatable<ShaderScript>
{
    [SerializableField] public ShaderType Type { get; private set; }
    [SerializableField] public string Code { get; private set; }

    public ShaderScript(ShaderType type, string code)
    {
        Type = type;
        Code = code;
    }

    public void Deconstruct(out ShaderType type, out string code)
    {
        type = Type;
        code = Code;
    }

    public bool Equals(ShaderScript other)
    {
        return Type == other.Type && Code == other.Code;
    }

    public override bool Equals(object? obj)
    {
        return obj is ShaderScript other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine((int)Type, Code);
    }
}