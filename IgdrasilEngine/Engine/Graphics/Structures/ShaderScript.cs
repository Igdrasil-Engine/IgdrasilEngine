using IgdrasilEngine.Editor.Attributes;
using Silk.NET.OpenGL;

namespace IgdrasilEngine.Engine.Graphics.Structures;

public struct ShaderScript
{
    [SerializableField] public ShaderType Type { get; }
    [SerializableField] public string Code { get; }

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
}