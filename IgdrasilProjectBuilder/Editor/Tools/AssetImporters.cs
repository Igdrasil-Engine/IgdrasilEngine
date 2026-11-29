using System.Globalization;
using IgdrasilEngine.Engine.Audio;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Graphics.Structures.Shaders;
using IgdrasilEngine.Engine.IO.AssetBundle.Serializers;
using IgdrasilEngine.Engine.IO.Assets;
using IgdrasilEngine.Engine.Loaders;
using SharpFont;
using YamlDotNet.RepresentationModel;

namespace IgdrasilEngine.Editor.Tools;

internal sealed class ContainerAssetImporter : IAssetImporter
{
    public bool CanImport(AssetImportContext context) =>
        context.AssetType.Equals("container", StringComparison.OrdinalIgnoreCase);

    public AssetImportResult Import(AssetImportContext context)
    {
        var data = File.ReadAllBytes(context.SourcePath);
        var container = AssetPacker.GetAssetBundleSerializer(context.Properties).Deserialize(data)
                        ?? throw new NullReferenceException("File not deserialized!");
        return new AssetImportResult(container, context.CurrentName);
    }
}

internal sealed class AudioAssetImporter : IAssetImporter
{
    public bool CanImport(AssetImportContext context) =>
        context.AssetType.Equals("audio", StringComparison.OrdinalIgnoreCase);

    public AssetImportResult Import(AssetImportContext context)
    {
        var image = AudioFile.Decode(context.SourcePath);
        var codec = Enum.Parse<AudioAsset.Codec>((context.Properties["Codec"] as YamlScalarNode)?.Value!);
        return new AssetImportResult(
            new AudioAsset(image, codec, codecValue => ReadCodecParameters(context.Properties, codecValue.ToString())),
            context.CurrentName);
    }

    private static int[] ReadCodecParameters(YamlMappingNode properties, string key)
    {
        if (properties.Children.ContainsKey(key) && properties[key] is YamlSequenceNode node)
        {
            return node.SelectMany(yamlNode =>
            {
                if (yamlNode is YamlScalarNode scalar && int.TryParse(scalar.Value, out var value))
                    return new[] { value };
                return Array.Empty<int>();
            }).ToArray();
        }

        return Array.Empty<int>();
    }
}

internal sealed class ShaderAssetImporter : IAssetImporter
{
    public bool CanImport(AssetImportContext context) =>
        context.AssetType.Equals("shader", StringComparison.OrdinalIgnoreCase);

    public AssetImportResult Import(AssetImportContext context)
    {
        if (context.VulkanShaderCompiler is not null)
        {
            var shader = VulkanShaderAssetPrecompiler.Compile(context.SourcePath, context.VulkanShaderCompiler);
            return new AssetImportResult(shader, shader.Name ?? context.CurrentName);
        }
        var asset = new ShaderProgram(context.SourcePath);
        var name = asset.Name ?? context.CurrentName;
        if (!context.CompileShaders)
            return new AssetImportResult(asset, name);

        if (context.GraphicsApi is null)
            throw new InvalidOperationException("Shader compilation requires an initialized graphics API.");

        return new AssetImportResult(CompiledShaderProgram.Compile(context.GraphicsApi, asset.Scripts), name);
    }
}

internal sealed class CompiledShaderAssetImporter : IAssetImporter
{
    public bool CanImport(AssetImportContext context) =>
        context.AssetType.Equals("compiled shader", StringComparison.OrdinalIgnoreCase);

    public AssetImportResult Import(AssetImportContext context)
    {
        using var stream = File.OpenRead(context.SourcePath);
        return new AssetImportResult(new CompiledShaderProgram(stream), context.CurrentName);
    }
}

internal sealed class ImageAssetImporter : IAssetImporter
{
    public bool CanImport(AssetImportContext context) =>
        context.AssetType.Equals("image", StringComparison.OrdinalIgnoreCase);

    public AssetImportResult Import(AssetImportContext context)
    {
        using var stream = File.OpenRead(context.SourcePath);
        var image = new RawImage(stream);
        var codec = Enum.Parse<ImageAsset.Codec>((context.Properties["Codec"] as YamlScalarNode)?.Value ?? nameof(ImageAsset.Codec.NIC));
        return new AssetImportResult(
            new ImageAsset(image, codec, codecValue => ReadCodecParameters(context.Properties, codecValue.ToString())),
            context.CurrentName);
    }

    private static int[] ReadCodecParameters(YamlMappingNode properties, string key)
    {
        if (properties.Children.ContainsKey(key) && properties[key] is YamlSequenceNode node)
        {
            return node.SelectMany(yamlNode =>
            {
                if (yamlNode is YamlScalarNode scalar && int.TryParse(scalar.Value, out var value))
                    return new[] { value };
                return Array.Empty<int>();
            }).ToArray();
        }

        return Array.Empty<int>();
    }
}

internal sealed class TextAssetImporter : IAssetImporter
{
    public bool CanImport(AssetImportContext context) =>
        context.AssetType.Equals("text", StringComparison.OrdinalIgnoreCase);

    public AssetImportResult Import(AssetImportContext context) =>
        new(new TextAsset(File.ReadAllText(context.SourcePath)), context.CurrentName);
}

internal sealed class CodeAssetImporter : IAssetImporter
{
    public bool CanImport(AssetImportContext context) =>
        context.AssetType.Equals("code", StringComparison.OrdinalIgnoreCase);

    public AssetImportResult Import(AssetImportContext context)
    {
        if (!context.PackCode)
            return new AssetImportResult(null, context.CurrentName);

        return new AssetImportResult(new CodeAsset(File.ReadAllText(context.SourcePath)), context.CurrentName);
    }
}

internal sealed class FontAssetImporter : IAssetImporter
{
    public bool CanImport(AssetImportContext context) =>
        context.AssetType.Equals("font", StringComparison.OrdinalIgnoreCase);

    public AssetImportResult Import(AssetImportContext context)
    {
        var target = Enum.Parse<LoadTarget>((context.Properties["Render"] as YamlScalarNode)?.Value ?? LoadTarget.Normal.ToString());
        var size = float.Parse((context.Properties["Size"] as YamlScalarNode)?.Value ?? "26.6", CultureInfo.InvariantCulture);
        return new AssetImportResult(new FontAsset(File.ReadAllBytes(context.SourcePath), target, size), context.CurrentName);
    }
}

internal sealed class BinaryAssetImporter : IAssetImporter
{
    public bool CanImport(AssetImportContext context) =>
        context.AssetType.Equals("binary", StringComparison.OrdinalIgnoreCase);

    public AssetImportResult Import(AssetImportContext context) =>
        new(new BinaryAsset(File.ReadAllBytes(context.SourcePath)), context.CurrentName);
}
