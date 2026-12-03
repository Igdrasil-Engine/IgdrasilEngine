using System.Text;
using System.Text.RegularExpressions;
using IgdrasilEngine.Engine.Bifrost.Primitives.Shaders;

namespace IgdrasilEngine.Engine.Bifrost.Forge;

/// <summary>Deterministic material schema: 16-byte numeric slots and up to eight named sampled textures.</summary>
public sealed class ForgeParameterLayout
{
    private readonly Dictionary<string,(ShaderPropertyDefinition Property,int Offset,int Texture)> _entries = new(StringComparer.Ordinal);
    /// <summary>Definitions in declaration order.</summary>
    public IReadOnlyList<ShaderPropertyDefinition> Properties { get; }
    /// <summary>Numeric uniform bytes, at most 16384.</summary>
    public int ByteSize { get; }
    /// <summary>Number of named textures.</summary>
    public int TextureCount { get; }
    /// <summary>Validates supported types, names, duplicates and portable resource limits.</summary>
    /// <param name="properties">Rune property declarations.</param>
    public ForgeParameterLayout(IEnumerable<ShaderPropertyDefinition> properties)
    {
        ArgumentNullException.ThrowIfNull(properties); Properties = Array.AsReadOnly(properties.ToArray());
        var offset = 0; var texture = 0;
        foreach (var property in Properties)
        {
            ValidateName(property.Name);
            var slots = property.Type switch
            {
                ShaderPropertyType.Float or ShaderPropertyType.Int or ShaderPropertyType.UInt or ShaderPropertyType.Bool or
                ShaderPropertyType.Vector2 or ShaderPropertyType.Vector3 or ShaderPropertyType.Vector4 => 1,
                ShaderPropertyType.Matrix2x2 => 2, ShaderPropertyType.Matrix3x3 => 3, ShaderPropertyType.Matrix4x4 => 4,
                ShaderPropertyType.Texture2D or ShaderPropertyType.UIntTexture2D => 0,
                _ => throw new NotSupportedException($"Forge property '{property.Name}' has unsupported type {property.Type}.")
            };
            if (!_entries.TryAdd(property.Name,(property,offset,slots == 0 ? texture++ : -1))) throw new ArgumentException($"Duplicate property '{property.Name}'.");
            offset += slots * 16;
        }
        if (offset > 16384 || texture > 8) throw new ArgumentException("Forge supports at most 16 KiB of numeric properties and eight named textures.");
        ByteSize = offset; TextureCount = texture;
    }
    internal static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name) || !Regex.IsMatch(name,@"^[A-Za-z_][A-Za-z0-9_]*$") || name.StartsWith("Rune",StringComparison.Ordinal) || name.StartsWith("_Rune",StringComparison.Ordinal) || name == "main")
            throw new ArgumentException($"Invalid or reserved property identifier '{name}'.");
    }
    internal (ShaderPropertyDefinition Property,int Offset,int Texture) Find(string name, ShaderPropertyType type)
    {
        if (!_entries.TryGetValue(name,out var entry)) throw new KeyNotFoundException($"Unknown material property '{name}'.");
        if (entry.Property.Type != type) throw new ArgumentException($"Property '{name}' is {entry.Property.Type}, not {type}.");
        return entry;
    }
    internal (ShaderPropertyDefinition Property,int Offset,int Texture) FindTexture(string name)
    {
        if (!_entries.TryGetValue(name,out var entry)) throw new KeyNotFoundException($"Unknown material property '{name}'.");
        if (entry.Texture < 0) throw new ArgumentException($"Property '{name}' is not a texture.");
        return entry;
    }
    internal string ToSlang(IReadOnlyList<ShaderBindingDefinition> bindings)
    {
        var builder = new StringBuilder();
        if (ByteSize != 0) builder.AppendLine($"[[vk::binding(3, 0)]] cbuffer RuneMaterialParameters {{ float4 _RunePropertyData[{ByteSize / 16}]; }};");
        foreach (var property in Properties)
        {
            var entry = _entries[property.Name]; var slot = entry.Offset / 16;
            if (entry.Texture >= 0) { builder.AppendLine($"[[vk::binding({4 + entry.Texture}, 0)]] Sampler2D{(property.Type == ShaderPropertyType.UIntTexture2D ? "<uint4>" : "")} {property.Name};"); continue; }
            var type = property.Type switch
            {
                ShaderPropertyType.Float => "float", ShaderPropertyType.Int => "int", ShaderPropertyType.UInt => "uint", ShaderPropertyType.Bool => "bool",
                ShaderPropertyType.Vector2 => "float2", ShaderPropertyType.Vector3 => "float3", ShaderPropertyType.Vector4 => "float4",
                ShaderPropertyType.Matrix2x2 => "float2x2", ShaderPropertyType.Matrix3x3 => "float3x3", _ => "float4x4"
            };
            var data = $"_RunePropertyData[{slot}]";
            var value = property.Type switch
            {
                ShaderPropertyType.Float => data + ".x", ShaderPropertyType.Int => $"asint({data}.x)", ShaderPropertyType.UInt => $"asuint({data}.x)", ShaderPropertyType.Bool => $"(asuint({data}.x) != 0)",
                ShaderPropertyType.Vector2 => data + ".xy", ShaderPropertyType.Vector3 => data + ".xyz", ShaderPropertyType.Vector4 => data,
                _ => type + "(" + string.Join(",",Enumerable.Range(slot,property.Type == ShaderPropertyType.Matrix2x2 ? 2 : property.Type == ShaderPropertyType.Matrix3x3 ? 3 : 4)
                    .Select(index => $"_RunePropertyData[{index}]" + (property.Type == ShaderPropertyType.Matrix2x2 ? ".xy" : property.Type == ShaderPropertyType.Matrix3x3 ? ".xyz" : ""))) + ")"
            };
            builder.AppendLine($"static {type} {property.Name} = {value};");
        }
        var symbols = new HashSet<string>(_entries.Keys,StringComparer.Ordinal);
        foreach (var binding in bindings)
        {
            if (binding.SourceKind == ShaderBindingSourceKind.Engine)
            {
                var cameraSymbol = binding.SourceName switch
                {
                    "Projection" => "RuneProjection",
                    "InverseProjection" => "RuneInverseProjection",
                    _ => throw new NotSupportedException($"Unsupported Forge Engine binding '{binding.SourceName}'.")
                };
                ValidateName(binding.TargetName);
                if (!symbols.Add(binding.TargetName)) throw new ArgumentException($"Duplicate engine alias '{binding.TargetName}'.");
                builder.AppendLine($"#define {binding.TargetName} {(binding.Transpose ? $"transpose({cameraSymbol})" : cameraSymbol)}");
                continue;
            }
            if (binding.Transpose) throw new NotSupportedException("Forge properties use mathematical matrix rows; transpose aliases are not supported.");
            if (binding.SourceKind != ShaderBindingSourceKind.Property) throw new NotSupportedException("Forge custom parameters support Property aliases, not Engine bindings.");
            if (!_entries.TryGetValue(binding.SourceName,out var source)) throw new ArgumentException($"Unknown property binding '{binding.SourceName}'.");
            ValidateName(binding.TargetName);
            if (binding.TargetName == binding.SourceName) continue;
            if (!symbols.Add(binding.TargetName)) throw new ArgumentException($"Duplicate property alias '{binding.TargetName}'.");
            builder.AppendLine($"#define {binding.TargetName} {source.Property.Name}");
        }
        return builder.ToString();
    }
}
