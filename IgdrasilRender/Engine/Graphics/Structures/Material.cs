using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Math.Matrices;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Graphics.Structures;

[Serializable]
public class Material
{
    [SerializableField, ShowInInspector] public string ShaderName { get; private set; }
    [SerializableField, ShowInInspector] public List<Property> Properties { get; private set; }
    
    private Material() {}

    public Material(string shaderName)
    {
        ShaderName = shaderName;
        Properties = new List<Property>();
    }

    public bool IsShaderExists()
    {
        var buffer = Igdrasil.Context?.GetShaderBuffer();
        return buffer != null && buffer.Contains(ShaderName);
    }

    public bool Apply()
    {
        var buffer = Igdrasil.Context?.GetShaderBuffer();
        if (buffer == null || !buffer.Contains(ShaderName)) return false;
        var shader = buffer[ShaderName];
        shader.Apply();
        foreach (var property in Properties)
            switch (property.Value) 
            {
                case uint value:
                    shader.SetUniform(property.Name, value);
                    break;
                case int value:
                    shader.SetUniform(property.Name, value);
                    break;
                case float value:
                    shader.SetUniform(property.Name, value);
                    break;
                case double value:
                    shader.SetUniform(property.Name, value);
                    break;
                
                case FVector2 value:
                    shader.SetUniform(property.Name, value);
                    break;
                case IVector2 value:
                    shader.SetUniform(property.Name, value);
                    break;
                case FVector3 value:
                    shader.SetUniform(property.Name, value);
                    break;
                case IVector3 value:
                    shader.SetUniform(property.Name, value);
                    break;
                case FVector4 value:
                    shader.SetUniform(property.Name, value);
                    break;
                case IVector4 value:
                    shader.SetUniform(property.Name, value);
                    break;
                
                case FMatrix2x2 value:
                    shader.SetUniform(property.Name, value, property.Transpose);
                    break;
                case FMatrix2x3 value:
                    shader.SetUniform(property.Name, value, property.Transpose);
                    break;
                case FMatrix2x4 value:
                    shader.SetUniform(property.Name, value, property.Transpose);
                    break;
                
                case FMatrix3x2 value:
                    shader.SetUniform(property.Name, value, property.Transpose);
                    break;
                case FMatrix3x3 value:
                    shader.SetUniform(property.Name, value, property.Transpose);
                    break;
                case FMatrix3x4 value:
                    shader.SetUniform(property.Name, value, property.Transpose);
                    break;
                
                case FMatrix4x2 value:
                    shader.SetUniform(property.Name, value, property.Transpose);
                    break;
                case FMatrix4x3 value:
                    shader.SetUniform(property.Name, value, property.Transpose);
                    break;
                case FMatrix4x4 value:
                    shader.SetUniform(property.Name, value, property.Transpose);
                    break;
            }
        return true;
    }

    private string[] baseProperties = [
        "world_to_view", 
        "view_to_world", 
        "view_to_screen",
        "screen_to_view",
        "object_to_world",
        "world_to_object"
    ];
    public void ApplyBaseProperties(Viewport? viewport, FMatrix4x4 transform)
    {
        Properties.RemoveAll(property => baseProperties.Contains(property.Name));
        Properties.Add(new Property("world_to_view", viewport?.WorldToViewMatrix ?? FMatrix4x4.Identity));
        Properties.Add(new Property("view_to_world", viewport?.WorldToViewMatrix.Inverse ?? FMatrix4x4.Identity));
        Properties.Add(new Property("view_to_screen", viewport?.ViewToScreenMatrix ?? FMatrix3x3.Identity));
        Properties.Add(new Property("screen_to_view", viewport?.ScreenToViewMatrix ?? FMatrix3x3.Identity));
        Properties.Add(new Property("object_to_world", transform));
        Properties.Add(new Property("world_to_object", transform.Inverse));
    }
    // public virtual void ApplyBaseProperties()
    // {
    //     Properties.RemoveAll(property => property.Name == "transform");
    //     
    //     Properties.Add(new Property("transform", transform));
    // }

    public uint? GetAttributeLocation(string name)
    {
        var buffer = Igdrasil.Context?.GetShaderBuffer();
        if (buffer == null || !buffer.Contains(ShaderName)) return null;
        return buffer[ShaderName].GetAttributeLocation(name);
    }
    public void SetValue(string name, uint val)
    {
        Properties.Add(new Property(name, val));
    }

    public void SetValue(string name, int val)
    {
        Properties.Add(new Property(name, val));
    }
    public void SetValue(string name, float val)
    {
        Properties.Add(new Property(name, val));
    }
    public void SetValue(string name, double val)
    {
        Properties.Add(new Property(name, val));
    }
    public void SetValue(string name, FVector2 vec)
    {
        Properties.Add(new Property(name, vec));
    }
    public void SetValue(string name, IVector2 vec)
    {
        Properties.Add(new Property(name, vec));
    }
    public void SetValue(string name, FVector3 vec)
    {
        Properties.Add(new Property(name, vec));
    }
    public void SetValue(string name, IVector3 vec)
    {
        Properties.Add(new Property(name, vec));
    }
    public void SetValue(string name, FVector4 vec)
    {
        Properties.Add(new Property(name, vec));
    }
    public void SetValue(string name, IVector4 vec)
    {
        Properties.Add(new Property(name, vec));
    }
    public void SetValue(string name, FMatrix2x2 mtx, bool transpose)
    {
        Properties.Add(new Property(name, mtx, transpose));
    }
    public void SetValue(string name, FMatrix2x3 mtx, bool transpose)
    {
        Properties.Add(new Property(name, mtx, transpose));
    }
    public void SetValue(string name, FMatrix2x4 mtx, bool transpose)
    {
        Properties.Add(new Property(name, mtx, transpose));
    }
    public void SetValue(string name, FMatrix3x2 mtx, bool transpose)
    {
        Properties.Add(new Property(name, mtx, transpose));
    }
    public void SetValue(string name, FMatrix3x3 mtx, bool transpose)
    {
        Properties.Add(new Property(name, mtx, transpose));
    }
    public void SetValue(string name, FMatrix3x4 mtx, bool transpose)
    {
        Properties.Add(new Property(name, mtx, transpose));
    }
    public void SetValue(string name, FMatrix4x2 mtx, bool transpose)
    {
        Properties.Add(new Property(name, mtx, transpose));
    }
    public void SetValue(string name, FMatrix4x3 mtx, bool transpose)
    {
        Properties.Add(new Property(name, mtx, transpose));
    }
    public void SetValue(string name, FMatrix4x4 mtx, bool transpose)
    {
        Properties.Add(new Property(name, mtx, transpose));
    }
    
    [Serializable]
    public class Property
    {
        [SerializableField, ShowInInspector] public string Name { get; private set; }
        [SerializableField, ShowInInspector] public object Value { get; private set; }
        [SerializableField, ShowInInspector] public bool Transpose { get; private set; }

        private Property() : this("", null) { }
        public Property(string name, object value, bool transpose = false)
        {
            Name = name;
            Value = value;
            Transpose = transpose;
        }
    }
}