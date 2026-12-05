using System.Buffers.Binary;
using System.Runtime.InteropServices;
using IgdrasilEngine.Engine.Bifrost.Forge.Interop;
using IgdrasilEngine.Engine.Bifrost.Primitives.Shaders;
using IgdrasilEngine.Engine.Mathematics.Matrices;
using IgdrasilEngine.Engine.Mathematics.Vectors;

namespace IgdrasilEngine.Engine.Bifrost.Forge;

/// <summary>Typed named values and retained texture bindings for one material, compute program or pipeline.</summary>
public sealed class ForgeParameters : IDisposable
{
    private readonly Action _checkOwner, _checkDispose;
    private readonly Action<ForgeTexture> _validateTexture;
    private byte[] _data;
    private ForgeTexture?[] _textures;
    private bool[] _textureAssigned;
    private bool _disposed;
    internal bool Dirty { get; set; }
    internal long Version { get; private set; }
    internal ReadOnlySpan<byte> Data => _data;
    internal IReadOnlyList<ForgeTexture?> Textures => _textures;
    /// <summary>Immutable schema used to validate all setters.</summary>
    public ForgeParameterLayout Layout { get; }

    /// <summary>Creates an independent parameter collection with Rune defaults.</summary>
    /// <param name="properties">Supported property declarations.</param>
    public ForgeParameters(IEnumerable<ShaderPropertyDefinition> properties)
        : this(new ForgeParameterLayout(properties),() => { },texture => texture.CheckUsable(),() => { }) { }

    internal ForgeParameters(ForgeParameterLayout layout, Action check, Action<ForgeTexture> validateTexture, Action checkDispose)
    {
        Layout = layout; _checkOwner = check; _checkDispose = checkDispose; _validateTexture = validateTexture;
        _data = new byte[layout.ByteSize]; _textures = new ForgeTexture?[layout.TextureCount]; _textureAssigned = new bool[layout.TextureCount];
        foreach (var property in layout.Properties)
        {
            var value = property.CreateDefaultValue();
            switch (value)
            {
                case float number: SetFloat(property.Name,number); break;
                case int number: SetInt(property.Name,number); break;
                case uint number: SetUInt(property.Name,number); break;
                case bool boolean: SetBool(property.Name,boolean); break;
                case FVector2 vector: SetVector(property.Name,vector); break;
                case FVector3 vector: SetVector(property.Name,vector); break;
                case FVector4 vector: SetVector(property.Name,vector); break;
                case FMatrix2x2 matrix: SetMatrix(property.Name,matrix); break;
                case FMatrix3x3 matrix: SetMatrix(property.Name,matrix); break;
                case FMatrix4x4 matrix: SetMatrix(property.Name,matrix); break;
            }
        }
        Version = 0; Dirty = layout.Properties.Count != 0;
    }
    private void Check() { _checkOwner(); ObjectDisposedException.ThrowIf(_disposed,this); }
    private void Changed() { Dirty = true; Version++; }
    private int Offset(string name, ShaderPropertyType type) { Check(); return Layout.Find(name,type).Offset; }
    private void Floats(string name, ShaderPropertyType type, ReadOnlySpan<float> values, int columns = 0)
    {
        var offset = Offset(name,type);
        foreach (var value in values) if (!float.IsFinite(value)) throw new ArgumentOutOfRangeException(nameof(values),"Parameters must contain finite values.");
        for (var index = 0; index < values.Length; index++)
        {
            var element = columns == 0 ? index * 4 : index / columns * 16 + index % columns * 4;
            BinaryPrimitives.WriteSingleLittleEndian(_data.AsSpan(offset + element,4),values[index]);
        }
        Changed();
    }
    /// <summary>Sets a Float property for subsequent draws/dispatches.</summary>
    public void SetFloat(string name, float value) => Floats(name,ShaderPropertyType.Float,[value]);
    /// <summary>Sets an Int property.</summary>
    public void SetInt(string name, int value) { var offset = Offset(name,ShaderPropertyType.Int); BinaryPrimitives.WriteInt32LittleEndian(_data.AsSpan(offset,4),value); Changed(); }
    /// <summary>Sets a UInt property.</summary>
    public void SetUInt(string name, uint value) { var offset = Offset(name,ShaderPropertyType.UInt); BinaryPrimitives.WriteUInt32LittleEndian(_data.AsSpan(offset,4),value); Changed(); }
    /// <summary>Sets a Bool property.</summary>
    public void SetBool(string name, bool value) { var offset = Offset(name,ShaderPropertyType.Bool); BinaryPrimitives.WriteUInt32LittleEndian(_data.AsSpan(offset,4),value ? 1u : 0u); Changed(); }
    /// <summary>Sets a Vector2 property.</summary>
    public void SetVector(string name, FVector2 value) => Floats(name,ShaderPropertyType.Vector2,[value.X,value.Y]);
    /// <summary>Sets a Vector3 property.</summary>
    public void SetVector(string name, FVector3 value) => Floats(name,ShaderPropertyType.Vector3,[value.X,value.Y,value.Z]);
    /// <summary>Sets a Vector4/Color property.</summary>
    public void SetVector(string name, FVector4 value) => Floats(name,ShaderPropertyType.Vector4,[value.X,value.Y,value.Z,value.W]);
    /// <summary>Sets a Matrix2x2 in IgdrasilMath's mathematical row order.</summary>
    public void SetMatrix(string name, FMatrix2x2 value) => Floats(name,ShaderPropertyType.Matrix2x2,MemoryMarshal.Cast<FMatrix2x2,float>(MemoryMarshal.CreateReadOnlySpan(ref value,1)),2);
    /// <summary>Sets a Matrix3x3 in IgdrasilMath's mathematical row order.</summary>
    public void SetMatrix(string name, FMatrix3x3 value) => Floats(name,ShaderPropertyType.Matrix3x3,MemoryMarshal.Cast<FMatrix3x3,float>(MemoryMarshal.CreateReadOnlySpan(ref value,1)),3);
    /// <summary>Sets a Matrix4x4 in IgdrasilMath's mathematical row order; no transpose is required.</summary>
    public void SetMatrix(string name, FMatrix4x4 value) => Floats(name,ShaderPropertyType.Matrix4x4,MemoryMarshal.Cast<FMatrix4x4,float>(MemoryMarshal.CreateReadOnlySpan(ref value,1)),4);
    /// <summary>Retains a sampled texture independently of the caller's handle. Null selects white for Texture2D; UIntTexture2D must be bound before execution.</summary>
    public void SetTexture(string name, ForgeTexture? texture)
    {
        Check(); var entry = Layout.FindTexture(name);
        ForgeTexture? retained = null;
        if (texture is not null)
        {
            _validateTexture(texture);
            var unsigned = texture.ColorFormat is ForgeRenderTargetColorFormat.R32Uint or ForgeRenderTargetColorFormat.Rg32Uint or ForgeRenderTargetColorFormat.Rgba32Uint;
            if (unsigned != (entry.Property.Type == ShaderPropertyType.UIntTexture2D) || texture.ColorFormat == ForgeRenderTargetColorFormat.None)
                throw new ArgumentException($"Texture numeric type does not match property '{name}'.");
            retained = Retain(texture);
        }
        _textures[entry.Texture]?.Dispose(); _textures[entry.Texture] = retained; _textureAssigned[entry.Texture] = true; Changed();
    }
    private static ForgeTexture Retain(ForgeTexture texture)
    {
        texture.CheckUsable(); ForgeNative.Check(ForgeNative.RetainTexture(texture.Handle,out var result));
        return new ForgeTexture(result,texture.Context!);
    }
    /// <summary>Resolves unassigned sampled-texture defaults through the application's asset loader. Returned source handles remain loader-owned.</summary>
    /// <param name="loader">Loads a path or asset identifier declared as the property's default.</param>
    public void LoadTextures(Func<string,ForgeTexture> loader)
    {
        Check(); ArgumentNullException.ThrowIfNull(loader);
        foreach (var property in Layout.Properties.Where(property => property.Type is ShaderPropertyType.Texture2D or ShaderPropertyType.UIntTexture2D))
        {
            var entry = Layout.FindTexture(property.Name); var path = (string)property.CreateDefaultValue()!;
            if (!_textureAssigned[entry.Texture] && path.Length != 0 && !path.Equals("white",StringComparison.OrdinalIgnoreCase))
                SetTexture(property.Name,loader(path) ?? throw new InvalidOperationException($"Texture loader returned null for '{path}'."));
        }
    }
    internal void ValidateTextures()
    {
        Check();
        foreach (var property in Layout.Properties.Where(property => property.Type is ShaderPropertyType.Texture2D or ShaderPropertyType.UIntTexture2D))
        {
            var entry = Layout.FindTexture(property.Name); var path = (string)property.CreateDefaultValue()!;
            if ((property.Type == ShaderPropertyType.UIntTexture2D && _textures[entry.Texture] is null) || (!_textureAssigned[entry.Texture] && path.Length != 0 && !path.Equals("white",StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Texture property '{property.Name}' default '{path}' is not loaded. Use SetTexture or LoadTextures.");
        }
    }
    internal void CopyFrom(ForgeParameters source)
    {
        Check(); source.Check();
        if (!Layout.Properties.SequenceEqual(source.Layout.Properties)) throw new ArgumentException("Parameter schemas differ.");
        var copies = new ForgeTexture?[_textures.Length];
        try { for (var index = 0; index < copies.Length; index++) if (source._textures[index] is { } texture) { _validateTexture(texture); copies[index] = Retain(texture); } }
        catch { foreach (var texture in copies) texture?.Dispose(); throw; }
        foreach (var texture in _textures) texture?.Dispose();
        _textures = copies; source._textureAssigned.CopyTo(_textureAssigned,0); source._data.CopyTo(_data,0); Changed();
    }
    /// <summary>Releases retained texture handles. Materials and pipelines dispose their owned collections automatically.</summary>
    public void Dispose()
    {
        if (_disposed) return; _checkDispose();
        foreach (var texture in _textures) texture?.Dispose(); _disposed = true;
    }
}
