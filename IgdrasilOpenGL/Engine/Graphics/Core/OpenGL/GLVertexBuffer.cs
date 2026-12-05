using System.Runtime.InteropServices;
using Silk.NET.OpenGL;

namespace IgdrasilEngine.Engine.Graphics.Core.OpenGL;

/// <summary>
/// Generic OpenGL vertex buffer (VBO/EBO) wrapper for storing vertex or index data on GPU.
/// </summary>
/// <typeparam name="T">Vertex data structure type. Must be unmanaged (no references) for direct GPU upload.</typeparam>
/// <remarks>
/// GLVertexBuffer<T> manages GPU memory for vertex attributes (positions, colors, UVs) or indices.
/// Supports both static and dynamic usage patterns with optimized update paths.
/// 
/// Lifecycle:
/// 1. Constructor allocates GPU buffer object
/// 2. Load() uploads initial data (StaticDraw or DynamicDraw)
/// 3. Update() modifies buffer contents (full or partial)
/// 4. Bind() activates buffer for rendering
/// 5. Dispose() releases GPU resources
/// 
/// Index management: Index property converts between vertex count and byte offset internally.
/// Pointer property returns current byte position for sequential writes.
/// </remarks>
internal class GLVertexBuffer<T> : IVertexBuffer<T> where T : unmanaged
{
    /// <summary>
    /// OpenGL buffer object identifier.
    /// </summary>
    /// <remarks>Created via glGenBuffers() and holds vertex or index data on GPU.</remarks>
    private readonly uint _buffer;
    
    /// <summary>
    /// OpenGL API context for buffer operations.
    /// </summary>
    private readonly GL _gl;
    
    /// <summary>
    /// Buffer target (GL_ARRAY_BUFFER for VBO, GL_ELEMENT_ARRAY_BUFFER for EBO).
    /// </summary>
    /// <remarks>Set during construction, determines buffer usage purpose.</remarks>
    private readonly BufferTargetARB _target;
    
    /// <summary>
    /// Size of single vertex element in bytes.
    /// </summary>
    /// <remarks>Calculated via Marshal.SizeOf<T>() during construction. Used for Index ↔ byte offset conversion.</remarks>
    private readonly int _vertexSize;
    
    /// <summary>
    /// Current write position in buffer (byte offset).
    /// </summary>
    /// <remarks>Incremented by Update(). Use Index property to get vertex count instead of byte offset.</remarks>
    private uint _index;

    /// <summary>
    /// Gets or sets the current buffer position as vertex count (not byte offset).
    /// </summary>
    /// <remarks>
    /// Getter: divides internal byte offset by vertex size to get vertex count.
    /// Setter: multiplies vertex count by size to update internal byte offset.
    /// Use this property instead of raw Pointer when working with vertex indices.
    /// </remarks>
    public uint Index
    {
        get => (uint)(_index / _vertexSize); 
        set => _index = (uint)(value * _vertexSize);
    }
    
    /// <summary>
    /// Initializes a vertex buffer with specified target.
    /// </summary>
    /// <param name="gl">OpenGL API context for buffer operations.</param>
    /// <param name="target">Buffer target (GL_ARRAY_BUFFER for vertices, GL_ELEMENT_ARRAY_BUFFER for indices).</param>
    /// <remarks>
    /// Creates GPU buffer object and initializes internal state.
    /// Buffer remains unbound after construction; call Bind() before uploading data.
    /// </remarks>
    internal GLVertexBuffer(GL gl, BufferTargetARB target)
    {
        _gl = gl;
        _buffer = gl.GenBuffer();
        _target = target;
        _vertexSize = Marshal.SizeOf<T>();
        Bind();
        _index = 0;
        Index = 0;
    }
    
    /// <summary>
    /// Activates this buffer for subsequent GPU operations.
    /// </summary>
    /// <remarks>Calls glBindBuffer(). After binding, all buffer operations target this object.</remarks>
    public void Bind()
    {
        _gl.BindBuffer(_target, _buffer);
    }

    /// <summary>
    /// Deactivates this buffer.
    /// </summary>
    /// <remarks>Calls glBindBuffer(_target, 0). Prevents accidental modifications to this buffer.</remarks>
    public void Unbind()
    {
        _gl.BindBuffer(_target, 0);
    }

    /// <summary>
    /// Uploads vertex data to GPU buffer.
    /// </summary>
    /// <param name="data">Vertex data to upload.</param>
    /// <param name="hint">Usage hint: GL_STATIC_DRAW for non-changing data, GL_DYNAMIC_DRAW for frequently updated data.</param>
    /// <remarks>
    /// Calls glBufferData(). Initializes or replaces entire buffer contents.
    /// Use Update() for partial modifications after initial Load().
    /// Static hint: optimization for data that doesn't change (vertex meshes, terrain)
    /// Dynamic hint: optimization for data updated each frame (particle vertices, animated bones)
    /// </remarks>
    public void Load(ReadOnlySpan<T> data, BufferUsageARB hint)
    {
        Bind();
        _gl.BufferData(_target, data, hint);
    }

    /// <summary>
    /// Updates buffer data at specified byte offset.
    /// </summary>
    /// <param name="shift">Byte offset in buffer where update begins.</param>
    /// <param name="data">New vertex data to write at offset.</param>
    /// <remarks>
    /// Calls glBufferSubData(). Modifies existing buffer without full reallocation.
    /// More efficient than Load() for partial updates. Updates internal position to end of written data.
    /// Common pattern: write new vertices at current Index position without full buffer recreate.
    /// </remarks>
    public void Update(uint shift, ReadOnlySpan<T> data)
    {
        Bind();
        _gl.BufferSubData(_target, new IntPtr(shift), data);
        _index = shift + (uint)(data.Length * _vertexSize);
    }

    /// <summary>
    /// Updates buffer data at current position.
    /// </summary>
    /// <param name="data">New vertex data to append at current Index.</param>
    /// <remarks>
    /// Convenience overload that calls Update(shift, data) at current byte position.
    /// Equivalent to: Update(_index, data).
    /// </remarks>
    public void Update(ReadOnlySpan<T> data) => Update(_index, data);
    
    /// <summary>
    /// Resets internal position counter to zero.
    /// </summary>
    /// <remarks>
    /// Sets Index property to 0 without modifying GPU buffer contents.
    /// Use before reloading buffer or when recycling for different vertex count.
    /// </remarks>
    public void ResetIndex()
    {
        _index = 0;
    }

    /// <summary>
    /// Releases GPU buffer resources.
    /// </summary>
    /// <remarks>Calls glDeleteBuffer(). After disposal, this buffer cannot be used.</remarks>
    public void Dispose()
    {
        Unbind();
        _gl.DeleteBuffer(_buffer);
    }

    /// <summary>
    /// Gets current buffer position as byte offset.
    /// </summary>
    /// <remarks>Returns internal _index value. Use Index property to get vertex count instead.</remarks>
    public uint Pointer => _index;
}
