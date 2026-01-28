

using Silk.NET.OpenGL;

namespace IgdrasilEngine.Engine.Graphics.Core.OpenGL;

/// <summary>
/// OpenGL Vertex Array Object (VAO) wrapper managing vertex attribute bindings.
/// </summary>
/// <remarks>
/// GLVertexAttributes encapsulates VAO state for configuring how vertex data maps to shader inputs.
/// Manages vertex attribute pointers (positions, colors, UVs, etc.) and their enable/disable states.
/// 
/// Workflow:
/// 1. Create GLVertexAttributes
/// 2. Bind vertex buffer (VBO)
/// 3. AddAttribute() for each vertex property with type, size, offset
/// 4. Bind() activates VAO for rendering
/// 5. Draw calls use configured attributes
/// 6. Unbind() deactivates VAO
/// 7. Dispose() releases VAO resources
/// 
/// One VAO per unique vertex layout. Can switch VAOs to render different mesh types.
/// </remarks>
internal class GLVertexAttributes : IVertexAttributes
{
    /// <summary>
    /// OpenGL API context for VAO operations.
    /// </summary>
    private readonly GL _gl;
    
    /// <summary>
    /// OpenGL Vertex Array Object identifier.
    /// </summary>
    /// <remarks>Created via glGenVertexArrays(). Stores vertex attribute bindings and state.</remarks>
    private readonly uint _array;
    
    /// <summary>
    /// Set of enabled vertex attribute indices.
    /// </summary>
    /// <remarks>Tracks which attributes have been added. Used to validate enable/disable operations.</remarks>
    private readonly HashSet<uint> _indexes;
    
    /// <summary>
    /// Initializes a Vertex Array Object for managing vertex attributes.
    /// </summary>
    /// <param name="gl">OpenGL API context for VAO operations.</param>
    /// <remarks>
    /// Creates VAO and immediately binds it to ensure subsequent attribute additions register to this VAO.
    /// </remarks>
    internal GLVertexAttributes(GL gl)
    {
        _gl = gl;
        _indexes = new HashSet<uint>();
        _array = gl.GenVertexArray();
        Bind();
    }

    /// <summary>
    /// Configures a vertex attribute pointer in this VAO.
    /// </summary>
    /// <param name="index">Attribute index (0-15 typical, matches shader layout(location=index)).</param>
    /// <param name="size">Components per attribute (1-4, e.g., 3 for vec3 position).</param>
    /// <param name="type">Data type (Float, Int, UnsignedInt, etc.).</param>
    /// <param name="normalized">Whether to normalize integer data to [0,1] range.</param>
    /// <param name="stride">Bytes between consecutive vertices (0 = tightly packed).</param>
    /// <param name="offset">Byte offset of this attribute within vertex structure.</param>
    /// <remarks>
    /// Calls glVertexAttribPointer(). Registers how to interpret vertex buffer data for this attribute.
    /// Must call after binding vertex buffer (VBO) and with VAO bound.
    /// Common example: position at offset 0 (3 floats), color at offset 12 (4 floats), stride 28 bytes.
    /// After calling AddAttribute, shader will read this attribute from bound VBO during rendering.
    /// </remarks>
    public void AddAttribute(uint index, int size, 
        VertexAttribPointerType type, 
        bool normalized, uint stride, int offset)
    {
        Bind();
        _gl.VertexAttribPointer(index, size, type, normalized, stride, new IntPtr(offset));
        _indexes.Add(index);
    }

    /// <summary>
    /// Activates this VAO for rendering.
    /// </summary>
    /// <remarks>Calls glBindVertexArray(). Subsequent Draw* calls use this VAO's attribute configuration.</remarks>
    public void Bind()
    {
        _gl.BindVertexArray(_array);
    }
    
    /// <summary>
    /// Deactivates this VAO.
    /// </summary>
    /// <remarks>Calls glBindVertexArray(0). Prevents accidental modification of this VAO's state.</remarks>
    public void Unbind()
    {
        _gl.BindVertexArray(0);
    }
    
    /// <summary>
    /// Enables a vertex attribute for rendering.
    /// </summary>
    /// <param name="index">Attribute index (must be previously added via AddAttribute).</param>
    /// <returns>True if attribute exists and was enabled, false if attribute not found.</returns>
    /// <remarks>
    /// Calls glEnableVertexAttribArray(). Enabled attributes are interpolated and passed to vertex/fragment shaders.
    /// Only works for attributes previously registered with AddAttribute().
    /// </remarks>
    public bool EnableAttribute(uint index)
    {
        if (!_indexes.Contains(index)) return false;
        _gl.EnableVertexAttribArray(index);
        return true;
    }
    
    /// <summary>
    /// Disables a vertex attribute for rendering.
    /// </summary>
    /// <param name="index">Attribute index (must be previously added via AddAttribute).</param>
    /// <returns>True if attribute exists and was disabled, false if attribute not found.</returns>
    /// <remarks>
    /// Calls glDisableVertexAttribArray(). Disabled attributes still receive values but from const arrays instead of VBO.
    /// Only works for attributes previously registered with AddAttribute().
    /// </remarks>
    public bool DisableAttribute(uint index)
    {
        if (!_indexes.Contains(index)) return false;
        _gl.DisableVertexAttribArray(index);
        return true;
    }

    /// <summary>
    /// Releases GPU VAO resources.
    /// </summary>
    /// <remarks>Calls glDeleteVertexArray(). After disposal, this VAO cannot be used.</remarks>
    public void Dispose()
    {
        _gl.DeleteVertexArray(_array);
    }

    /// <summary>
    /// Gets the OpenGL VAO identifier.
    /// </summary>
    /// <remarks>Returns the internal array handle for direct GL operations if needed.</remarks>
    public uint Pointer => _array;
}