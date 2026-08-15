using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Bifrost.Enums;
using IgdrasilEngine.Engine.Bifrost.Shaders.Models;

namespace IgdrasilEngine.Engine.Bifrost.Primitives.Shaders;

[Serializable]
public class ShaderStageDefinition
{
    /// <summary>
    /// Gets the shader stage type.
    /// </summary>
    [SerializableField] public ShaderType Type { get; private set; }

    /// <summary>
    /// Gets the source language used by the stage.
    /// </summary>
    [SerializableField] public ShaderSourceLanguage Language { get; private set; }

    /// <summary>
    /// Gets the shader entry point.
    /// </summary>
    [SerializableField] public string EntryPoint { get; private set; }

    /// <summary>
    /// Gets the optional source file path.
    /// </summary>
    [SerializableField] public string? SourcePath { get; private set; }

    /// <summary>
    /// Gets the inline source code.
    /// </summary>
    [SerializableField] public string? Code { get; private set; }

    private ShaderStageDefinition()
    {
        Language = ShaderSourceLanguage.Rune;
        EntryPoint = "main";
    }

    public ShaderStageDefinition(ShaderType type, string? sourcePath, string? code)
        : this(type, ShaderSourceLanguage.Rune, "main", sourcePath, code)
    {
    }

    /// <summary>
    /// Creates a shader stage definition with explicit language and entry point.
    /// </summary>
    /// <param name="type">The shader stage type.</param>
    /// <param name="language">The source language.</param>
    /// <param name="entryPoint">The stage entry point.</param>
    /// <param name="sourcePath">The optional source file path.</param>
    /// <param name="code">The optional inline source code.</param>
    public ShaderStageDefinition(ShaderType type, ShaderSourceLanguage language, string entryPoint, string? sourcePath, string? code)
    {
        Type = type;
        Language = language;
        EntryPoint = string.IsNullOrWhiteSpace(entryPoint) ? "main" : entryPoint;
        SourcePath = sourcePath;
        Code = code;
    }

    public ShaderScript ToScript() => new(Type, Code ?? "");
}
