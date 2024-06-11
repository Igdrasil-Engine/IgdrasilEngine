using System.Drawing;
using System.IO.Compression;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Utils;
using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;
using YamlDotNet.Core.Tokens;
using YamlDotNet.RepresentationModel;

namespace IgdrasilEngine.Engine.IO.Implementations.YAML;

public class CompositeTextureYaml : IFileFormat<Dictionary<string, Texture>>
{
    public void Save(string file, Dictionary<string, Texture> data)
    {
        var yamlNodes = new YamlMappingNode();
        foreach (var (key, value) in data)
        {
            var tex = value.GetData();
            var encoded = Compression.Compress(tex, value.CompressionLevel);
            yamlNodes.Add(key, new YamlMappingNode(
                new KeyValuePair<YamlNode, YamlNode>("Width", value.Width.ToString()),
                new KeyValuePair<YamlNode, YamlNode>("Height", value.Height.ToString()),
                new KeyValuePair<YamlNode, YamlNode>("MinFilter", ((int)value.MinFilter).ToString()),
                new KeyValuePair<YamlNode, YamlNode>("MagFilter", ((int)value.MagFilter).ToString()),
                new KeyValuePair<YamlNode, YamlNode>("WrapHorizontal", ((int)value.WrapHorizontal).ToString()),
                new KeyValuePair<YamlNode, YamlNode>("WrapVertical", ((int)value.WrapVertical).ToString()),
                new KeyValuePair<YamlNode, YamlNode>("WrapDepth", ((int)value.WrapDepth).ToString()),
                new KeyValuePair<YamlNode, YamlNode>("BorderColor", value.BorderColor.ToArgb().ToString()),
                new KeyValuePair<YamlNode, YamlNode>("Compression", ((int)value.CompressionLevel).ToString()),
                new KeyValuePair<YamlNode, YamlNode>("Mipmap", value.MipmapLevel.ToString()),
                new KeyValuePair<YamlNode, YamlNode>("Data", Convert.ToBase64String(encoded))
            ));
        }
        var yaml = new YamlStream(new YamlDocument(yamlNodes));
        using var writer = File.CreateText(file);
        yaml.Save(writer, false);
    }

    public Dictionary<string, Texture> Load(string file)
    {
        var yaml = new YamlStream();
        using var reader = File.OpenText(file);
        yaml.Load(reader);
        if (yaml.Documents[0].RootNode is not YamlMappingNode root)
            throw new IOException("Language YAML parsing error! Languages is not key-value pairs!");
        
        var textures = new Dictionary<string, Texture>();
        foreach (var (key, value) in root.Children)
        {
            if (key is not YamlScalarNode name) 
                throw new IOException($"Texture YAML parsing error! Wrong name node {key}!");
            if (name.Value == null)  
                throw new IOException("Texture YAML parsing error! Name value is null!");
            
            if (value is not YamlMappingNode properties) 
                throw new IOException($"Texture YAML parsing error! Wrong texture node {value}!");

            var widthNode = properties["Width"];
            if (widthNode is not YamlScalarNode widthStr) 
                throw new IOException($"Texture YAML parsing error! Wrong width node {widthNode}!");
            if (widthStr.Value == null)  
                throw new IOException("Texture YAML parsing error! Width value is null!");
            if (!int.TryParse(widthStr.Value, out var width))
                throw new IOException("Texture YAML parsing error! Width value is incorrect!");
            
            var heightNode = properties["Height"];
            if (heightNode is not YamlScalarNode heightStr) 
                throw new IOException($"Texture YAML parsing error! Wrong height node {heightNode}!");
            if (heightStr.Value == null)  
                throw new IOException("Texture YAML parsing error! Height value is null!");
            if (!int.TryParse(heightStr.Value, out var height))
                throw new IOException("Texture YAML parsing error! Height value is incorrect!");
            
            var mipmapNode = properties["Mipmap"];
            if (mipmapNode is not YamlScalarNode mipmapStr) 
                throw new IOException($"Texture YAML parsing error! Wrong mipmap node {mipmapNode}!");
            if (mipmapStr.Value == null)  
                throw new IOException("Texture YAML parsing error! Mipmap value is null!");
            if (!int.TryParse(mipmapStr.Value, out var mipmap))
                throw new IOException("Texture YAML parsing error! Mipmap value is incorrect!");
            
            var dataNode = properties["Data"];
            if (dataNode is not YamlScalarNode dataStr) 
                throw new IOException($"Texture YAML parsing error! Wrong data node {dataNode}!");
            if (dataStr.Value == null)  
                throw new IOException("Texture YAML parsing error! Data value is null!");

            var encoded = Convert.FromBase64String(dataStr.Value);
            var texture = new Texture(width, height, Compression.Decompress(encoded), mipmap);


            if (properties.Children.ContainsKey("MinFilter"))
            {
                var minFilterNode = properties["MinFilter"];
                if (minFilterNode is not YamlScalarNode minFilterStr)
                    throw new IOException($"Texture YAML parsing error! Wrong min filter node {minFilterNode}!");
                if (minFilterStr.Value == null)
                    throw new IOException("Texture YAML parsing error! Min filter value is null!");
                if (!int.TryParse(minFilterStr.Value, out var minFilter))
                    throw new IOException("Texture YAML parsing error! Min filter value is incorrect!");
                texture.MinFilter = (TextureMinFilter)minFilter;
            }

            if (properties.Children.ContainsKey("MagFilter"))
            {
                var magFilterNode = properties["MagFilter"];
                if (magFilterNode is not YamlScalarNode magFilterStr)
                    throw new IOException($"Texture YAML parsing error! Wrong mag filter node {magFilterNode}!");
                if (magFilterStr.Value == null)
                    throw new IOException("Texture YAML parsing error! Mag filter value is null!");
                if (!int.TryParse(magFilterStr.Value, out var magFilter))
                    throw new IOException("Texture YAML parsing error! Mag filter value is incorrect!");
                texture.MagFilter = (TextureMagFilter)magFilter;
            }

            if (properties.Children.ContainsKey("WrapHorizontal"))
            {
                var wrapHorizontalNode = properties["WrapHorizontal"];
                if (wrapHorizontalNode is not YamlScalarNode wrapHorizontalStr)
                    throw new IOException(
                        $"Texture YAML parsing error! Wrong wrap horizontal node {wrapHorizontalNode}!");
                if (wrapHorizontalStr.Value == null)
                    throw new IOException("Texture YAML parsing error! Wrap horizontal value is null!");
                if (!int.TryParse(wrapHorizontalStr.Value, out var wrapHorizontal))
                    throw new IOException("Texture YAML parsing error! Wrap horizontal value is incorrect!");
                texture.WrapHorizontal = (TextureWrapMode)wrapHorizontal;
            }

            if (properties.Children.ContainsKey("WrapVertical"))
            {
                var wrapVerticalNode = properties["WrapVertical"];
                if (wrapVerticalNode is not YamlScalarNode wrapVerticalStr)
                    throw new IOException($"Texture YAML parsing error! Wrong wrap vertical node {wrapVerticalNode}!");
                if (wrapVerticalStr.Value == null)
                    throw new IOException("Texture YAML parsing error! Wrap vertical value is null!");
                if (!int.TryParse(wrapVerticalStr.Value, out var wrapVertical))
                    throw new IOException("Texture YAML parsing error! Wrap vertical value is incorrect!");
                texture.WrapVertical = (TextureWrapMode)wrapVertical;
            }

            if (properties.Children.ContainsKey("WrapDepth"))
            {
                var wrapDepthNode = properties["WrapDepth"];
                if (wrapDepthNode is not YamlScalarNode wrapDepthStr)
                    throw new IOException($"Texture YAML parsing error! Wrong wrap depth node {wrapDepthNode}!");
                if (wrapDepthStr.Value == null)
                    throw new IOException("Texture YAML parsing error! Wrap depth value is null!");
                if (!int.TryParse(wrapDepthStr.Value, out var wrapDepth))
                    throw new IOException("Texture YAML parsing error! Wrap depth value is incorrect!");
                texture.WrapDepth = (TextureWrapMode)wrapDepth;
            }

            if (properties.Children.ContainsKey("BorderColor"))
            {
                var borderColorNode = properties["BorderColor"];
                if (borderColorNode is not YamlScalarNode borderColorStr)
                    throw new IOException($"Texture YAML parsing error! Wrong border color node {borderColorNode}!");
                if (borderColorStr.Value == null)
                    throw new IOException("Texture YAML parsing error! Border color value is null!");
                if (!int.TryParse(borderColorStr.Value, out var borderColor))
                    throw new IOException("Texture YAML parsing error! Border color value is incorrect!");
                var color = Color.FromArgb(borderColor);
                texture.BorderColor = new Color4<Rgba>(color.R, color.G, color.B, color.A);
            }

            if (properties.Children.ContainsKey("Compression"))
            {
                var compressionNode = properties["Compression"];
                if (compressionNode is not YamlScalarNode compressionStr)
                    throw new IOException(
                        $"Texture YAML parsing error! Wrong compression level node {compressionNode}!");
                if (compressionStr.Value == null)
                    throw new IOException("Texture YAML parsing error! Compression level value is null!");
                if (!int.TryParse(compressionStr.Value, out var compression))
                    throw new IOException("Texture YAML parsing error! Compression level value is incorrect!");
                texture.CompressionLevel = (CompressionLevel)compression;
            }

            textures.Add(name.Value, texture);
        }

        return textures;
    }
}