using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Math.Matrices;
using IgdrasilEngine.Engine.Math.Vectors;
using Silk.NET.OpenGL;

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
                
                case Vector2 value:
                    shader.SetUniform(property.Name, value);
                    break;
                case Vector2I value:
                    shader.SetUniform(property.Name, value);
                    break;
                case Vector3 value:
                    shader.SetUniform(property.Name, value);
                    break;
                case Vector3I value:
                    shader.SetUniform(property.Name, value);
                    break;
                case Vector4 value:
                    shader.SetUniform(property.Name, value);
                    break;
                case Vector4I value:
                    shader.SetUniform(property.Name, value);
                    break;
                
                case Matrix2x2 value:
                    shader.SetUniform(property.Name, value, property.Transpose);
                    break;
                case Matrix2x3 value:
                    shader.SetUniform(property.Name, value, property.Transpose);
                    break;
                case Matrix2x4 value:
                    shader.SetUniform(property.Name, value, property.Transpose);
                    break;
                
                case Matrix3x2 value:
                    shader.SetUniform(property.Name, value, property.Transpose);
                    break;
                case Matrix3x3 value:
                    shader.SetUniform(property.Name, value, property.Transpose);
                    break;
                case Matrix3x4 value:
                    shader.SetUniform(property.Name, value, property.Transpose);
                    break;
                
                case Matrix4x2 value:
                    shader.SetUniform(property.Name, value, property.Transpose);
                    break;
                case Matrix4x3 value:
                    shader.SetUniform(property.Name, value, property.Transpose);
                    break;
                case Matrix4x4 value:
                    shader.SetUniform(property.Name, value, property.Transpose);
                    break;
            }
        return true;
    }

    public virtual void SetSystemProperties(Vector4 color, float zIndex, Matrix4x4 transform)
    {
        Properties.RemoveAll(property => property.Name == "color");
        Properties.RemoveAll(property => property.Name == "zIndex");
        Properties.RemoveAll(property => property.Name == "transform");
        
        Properties.Add(new Property("color", color));
        Properties.Add(new Property("zIndex", zIndex));
        Properties.Add(new Property("transform", transform));
    }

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
    public void SetValue(string name, Vector2 vec)
    {
        Properties.Add(new Property(name, vec));
    }
    public void SetValue(string name, Vector2I vec)
    {
        Properties.Add(new Property(name, vec));
    }
    public void SetValue(string name, Vector3 vec)
    {
        Properties.Add(new Property(name, vec));
    }
    public void SetValue(string name, Vector3I vec)
    {
        Properties.Add(new Property(name, vec));
    }
    public void SetValue(string name, Vector4 vec)
    {
        Properties.Add(new Property(name, vec));
    }
    public void SetValue(string name, Vector4I vec)
    {
        Properties.Add(new Property(name, vec));
    }
    public void SetValue(string name, Matrix2x2 mtx, bool transpose)
    {
        Properties.Add(new Property(name, mtx, transpose));
    }
    public void SetValue(string name, Matrix2x3 mtx, bool transpose)
    {
        Properties.Add(new Property(name, mtx, transpose));
    }
    public void SetValue(string name, Matrix2x4 mtx, bool transpose)
    {
        Properties.Add(new Property(name, mtx, transpose));
    }
    public void SetValue(string name, Matrix3x2 mtx, bool transpose)
    {
        Properties.Add(new Property(name, mtx, transpose));
    }
    public void SetValue(string name, Matrix3x3 mtx, bool transpose)
    {
        Properties.Add(new Property(name, mtx, transpose));
    }
    public void SetValue(string name, Matrix3x4 mtx, bool transpose)
    {
        Properties.Add(new Property(name, mtx, transpose));
    }
    public void SetValue(string name, Matrix4x2 mtx, bool transpose)
    {
        Properties.Add(new Property(name, mtx, transpose));
    }
    public void SetValue(string name, Matrix4x3 mtx, bool transpose)
    {
        Properties.Add(new Property(name, mtx, transpose));
    }
    public void SetValue(string name, Matrix4x4 mtx, bool transpose)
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