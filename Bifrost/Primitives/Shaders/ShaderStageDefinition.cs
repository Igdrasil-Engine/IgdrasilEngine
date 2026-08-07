using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Bifrost.Enums;

namespace IgdrasilEngine.Engine.Bifrost.Primitives.Shaders;

[Serializable]
public class ShaderStageDefinition
{
    [SerializableField] public ShaderType Type { get; private set; }
    [SerializableField] public string? SourcePath { get; private set; }
    [SerializableField] public string? Code { get; private set; }

    private ShaderStageDefinition() {}

    public ShaderStageDefinition(ShaderType type, string? sourcePath, string? code)
    {
        Type = type;
        SourcePath = sourcePath;
        Code = code;
    }

    public ShaderScript ToScript() => new(Type, Code ?? "");
}
