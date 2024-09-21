using IgdrasilEngine.Editor.Attributes;
using Silk.NET.OpenGL;

namespace IgdrasilEngine.Engine.Graphics.Structures;

public struct ShaderScript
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
}