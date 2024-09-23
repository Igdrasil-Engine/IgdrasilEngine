using System.Text.Json;
using System.Text.Json.Nodes;
using System.Xml;
using System.Xml.Linq;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Graphics.Structures;
using Silk.NET.OpenGL;
using YamlDotNet.RepresentationModel;

namespace IgdrasilAuto.Editor.Packing.Assets;

public struct ShaderAsset : IEquatable<ShaderAsset>
{
    [SerializableField("Scripts")] private List<ShaderScript> _scripts;
    public IReadOnlyList<ShaderScript> Scripts => _scripts;
    public string? Name { get; set; }

    public ShaderAsset(IEnumerable<ShaderScript> scripts)
    {
        _scripts = scripts.ToList();
    }

    public ShaderAsset(string path)
    {
        var xml = new XmlDocument();
        xml.Load(path);
        var root = xml.DocumentElement;
        if (root == null)
            throw new FileNotFoundException("Shader asset structure malformed!");
        if (root.HasAttribute("name")) 
            Name = root.GetAttribute("name");
        
        _scripts = new List<ShaderScript>();
        foreach (XmlElement element in root)
            _scripts.Add(new ShaderScript(
                Enum.Parse<ShaderType>(element.GetAttribute("type")), 
                element.InnerText));
    }

    public void Save(string path)
    {
        ToXml().Save(path);
    }
    public override string ToString()
    {
        return ToXml().ToString();
    }
    private XDocument ToXml()
    {
        var node = new XDocument();
        var shaders = new XElement("program");
        if (Name != null) node.Add(new XAttribute("name", Name));
        node.Add(shaders);
        foreach (var (type, code) in _scripts)
        {
            var shaderXml = new XElement("shader");
            shaderXml.Add(new XAttribute("type", type));
            shaderXml.Add(code);
            shaders.Add(shaderXml);
        }
        return node;
    }

    public bool Equals(ShaderAsset other)
    {
        if (other._scripts.Count != _scripts.Count) return false;
        var set = other._scripts.ToHashSet();
        _scripts.ForEach(script => set.Remove(script));
        return set.Count == 0;
    }

    public override bool Equals(object? obj)
    {
        return obj is ShaderAsset other && Equals(other);
    }

    public override int GetHashCode()
    {
        return _scripts.GetHashCode();
    }
}