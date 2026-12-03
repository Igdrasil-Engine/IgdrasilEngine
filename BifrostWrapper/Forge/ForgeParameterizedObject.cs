using IgdrasilEngine.Engine.Bifrost.Forge.Interop;
using IgdrasilEngine.Engine.Mathematics.Vectors;
using IgdrasilEngine.Engine.Mathematics.Matrices;

namespace IgdrasilEngine.Engine.Bifrost.Forge;

/// <summary>Common typed parameter API for materials and compute programs.</summary>
public abstract class ForgeParameterizedObject : ForgeObject
{
    private readonly bool _compute;
    /// <summary>Named values initialized from Rune Properties.</summary>
    public ForgeParameters Parameters { get; }
    internal ForgeParameterizedObject(ulong handle, ForgeContext context, ForgeParameterLayout layout, bool compute) : base(handle,context)
    {
        _compute = compute; Parameters = new ForgeParameters(layout,CheckUsable,CheckCompatible,CheckThread);
    }
    /// <summary>Sets a Float property.</summary>
    public void SetFloat(string name, float value) => Parameters.SetFloat(name,value);
    /// <summary>Sets an Int property.</summary>
    public void SetInt(string name, int value) => Parameters.SetInt(name,value);
    /// <summary>Sets a UInt property.</summary>
    public void SetUInt(string name, uint value) => Parameters.SetUInt(name,value);
    /// <summary>Sets a Bool property.</summary>
    public void SetBool(string name, bool value) => Parameters.SetBool(name,value);
    /// <summary>Sets a Vector2 property.</summary>
    public void SetVector(string name, FVector2 value) => Parameters.SetVector(name,value);
    /// <summary>Sets a Vector3 property.</summary>
    public void SetVector(string name, FVector3 value) => Parameters.SetVector(name,value);
    /// <summary>Sets a Vector4 property.</summary>
    public void SetVector(string name, FVector4 value) => Parameters.SetVector(name,value);
    /// <summary>Sets a Matrix2x2 property.</summary>
    public void SetMatrix(string name, FMatrix2x2 value) => Parameters.SetMatrix(name,value);
    /// <summary>Sets a Matrix3x3 property.</summary>
    public void SetMatrix(string name, FMatrix3x3 value) => Parameters.SetMatrix(name,value);
    /// <summary>Sets a Matrix4x4 property without caller-side transposition.</summary>
    public void SetMatrix(string name, FMatrix4x4 value) => Parameters.SetMatrix(name,value);
    /// <summary>Sets a named Texture2D or UIntTexture2D property.</summary>
    public void SetTexture(string name, ForgeTexture? texture) => Parameters.SetTexture(name,texture);
    /// <summary>Loads Texture2D defaults through the application's asset resolver.</summary>
    public void LoadTextures(Func<string,ForgeTexture> loader) => Parameters.LoadTextures(loader);
    internal unsafe void FlushParameters()
    {
        CheckUsable(); Parameters.ValidateTextures(); if (!Parameters.Dirty) return;
        fixed (byte* bytes = Parameters.Data)
            ForgeNative.Check(_compute ? ForgeNative.SetComputeParameters(Handle,bytes,(uint)Parameters.Data.Length) : ForgeNative.SetMaterialParameters(Handle,bytes,(uint)Parameters.Data.Length));
        for (var index = 0; index < Parameters.Textures.Count; index++)
        {
            var texture = Parameters.Textures[index]; var handle = texture is null ? 0ul : unchecked((ulong)texture.Handle.DangerousGetHandle().ToInt64());
            ForgeNative.Check(_compute ? ForgeNative.SetComputeTextureParameter(Handle,(uint)index,handle) : ForgeNative.SetMaterialTextureParameter(Handle,(uint)index,handle));
            GC.KeepAlive(texture);
        }
        Parameters.Dirty = false;
    }
    /// <inheritdoc />
    public override void Dispose() { if (IsDisposed) return; CheckThread(); Parameters.Dispose(); base.Dispose(); }
}
