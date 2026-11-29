using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Bifrost.Enums;
using IgdrasilEngine.Engine.Bifrost.Shaders.Models;
using System.Buffers.Binary;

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
    /// <summary>SPIR-V bytes for compiled stages. Source paths and code are omitted.</summary>
    [SerializableField] public byte[]? SpirV { get; private set; }

    /// <summary>Creates a compiled shader stage without retaining its source.</summary>
    /// <param name="type">Shader stage.</param>
    /// <param name="data">Word-aligned SPIR-V module including its header.</param>
    /// <param name="entryPoint">Compiled entry point.</param>
    /// <returns>A serializable stage ready for Vulkan.</returns>
    public static ShaderStageDefinition FromSpirV(ShaderType type, ReadOnlySpan<byte> data, string entryPoint = "main")
    {
        ValidateSpirV(data);
        return new ShaderStageDefinition(type, ShaderSourceLanguage.SpirV, entryPoint, null, null) { SpirV = data.ToArray() };
    }

    /// <summary>Checks the SPIR-V header and word alignment before passing a module to native Vulkan.</summary>
    /// <param name="data">Compiled module bytes.</param>
    public static void ValidateSpirV(ReadOnlySpan<byte> data)
    {
        if (data.Length < 20 || data.Length % 4 != 0 || BinaryPrimitives.ReadUInt32LittleEndian(data) != 0x07230203)
            throw new ArgumentException("Shader data must contain a word-aligned SPIR-V module with a valid header.", nameof(data));
    }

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
