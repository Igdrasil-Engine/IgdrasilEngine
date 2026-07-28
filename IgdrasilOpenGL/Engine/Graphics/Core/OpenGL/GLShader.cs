using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Graphics.Structures.Shaders;
using IgdrasilEngine.Engine.Mathematics.Matrices;
using IgdrasilEngine.Engine.Mathematics.Vectors;
using Silk.NET.OpenGL;

namespace IgdrasilEngine.Engine.Graphics.Core.OpenGL;

/// <summary>
/// OpenGL shader program wrapper with compilation, linking, and uniform management.
/// </summary>
/// <remarks>
/// GLShader manages GLSL shader compilation from source code or loading from pre-compiled binary format.
/// It handles the complete GPU shader lifecycle: source compilation → linking → binary export for caching.
/// All shader uniforms and attributes are retrievable and modifiable through this interface.
/// 
/// Key responsibilities:
/// - Compile GLSL sources (vertex, fragment, geometry, etc.) from ShaderScript collection
/// - Link compiled shaders into executable GPU program
/// - Cache uniform information on-demand (lazy initialization)
/// - Load pre-compiled shader binaries for fast initialization
/// - Set uniform values for all scalar, vector, and matrix types
/// - Export compiled program to binary format for caching
/// 
/// Lifecycle:
/// 1. Constructor either compiles sources or loads binary
/// 2. Apply() activates shader for rendering
/// 3. SetUniform*() methods update shader constants during rendering
/// 4. Dispose() releases GPU resources
/// </remarks>
internal class GLShader : IShader
{
    /// <summary>
    /// OpenGL API context for executing shader commands.
    /// </summary>
    /// <remarks>Obtained from GLRenderContext and used for all GL operations.</remarks>
    private readonly GL _gl;
    
    /// <summary>
    /// OpenGL shader program object identifier.
    /// </summary>
    /// <remarks>Created via glCreateProgram() and contains all linked shader stages.</remarks>
    private readonly uint _program;
    
    /// <summary>
    /// Cache of uniform variable information (lazy-initialized).
    /// </summary>
    /// <remarks>
    /// Populated on first call to GetUniformsInfo(). Caches active uniforms metadata
    /// including name, type (GLEnum), and array size for introspection and debugging.
    /// </remarks>
    private Dictionary<string, UniformInfo>? _uniformsCache;
    
    /// <summary>
    /// Initializes a shader program by compiling GLSL sources.
    /// </summary>
    /// <param name="gl">OpenGL API context for shader compilation and linking.</param>
    /// <param name="shaders">Collection of shader scripts (vertex, fragment, geometry, etc.). Each contains type and GLSL source code.</param>
    /// <remarks>
    /// Compilation stages:
    /// 1. Create shader object for each type (CreateShader)
    /// 2. Upload GLSL source (ShaderSource)
    /// 3. Compile individual shader (CompileShader), check CompileStatus
    /// 4. Attach all compiled shaders to program
    /// 5. Link complete program (LinkProgram), check LinkStatus
    /// 6. Detach and delete individual shader objects (cleanup)
    /// 
    /// Compilation errors are logged to Console but do not throw exceptions.
    /// Check shader compilation logs externally if shaders don't work as expected.
    /// </remarks>
    internal GLShader(GL gl, IReadOnlyList<ShaderScript> shaders)
    {
        _gl = gl;
        _program = gl.CreateProgram();
        var shaderPtrs = new uint[shaders.Count];
        for (var i = 0; i < shaders.Count; i++)
        {
            var (type, code) = shaders[i];
            shaderPtrs[i] = _gl.CreateShader(type);
            _gl.ShaderSource(shaderPtrs[i], code);
            _gl.CompileShader(shaderPtrs[i]);
            var loadStatus = _gl.GetShader(shaderPtrs[i], ShaderParameterName.CompileStatus);
            if (loadStatus == 0)
            {
                gl.GetShaderInfoLog(shaderPtrs[i], out var info);
                Console.WriteLine(info);
            }

            gl.AttachShader(_program, shaderPtrs[i]);
        }
        gl.LinkProgram(_program);
        var linkStatus = gl.GetProgram(_program, ProgramPropertyARB.LinkStatus);
        if (linkStatus == 0)
        {
            gl.GetShaderInfoLog(_program, out var info);
            Console.WriteLine(info);
        }

        for (var i = 0; i < shaders.Count; i++)
        {
            gl.DetachShader(_program, shaderPtrs[i]);
            gl.DeleteShader(shaderPtrs[i]);
        }
    }

    /// <summary>
    /// Initializes a shader program from pre-compiled binary.
    /// </summary>
    /// <param name="gl">OpenGL API context for program creation and binary loading.</param>
    /// <param name="shaderProgram">Pre-compiled shader binary with format identifier. Use Export() to create binaries for caching.</param>
    /// <remarks>
    /// Fast initialization path avoiding GLSL compilation overhead. Ideal for cached shaders after first compilation.
    /// Binary format is GPU/driver dependent and stored in CompiledShaderProgram.Format.
    /// </remarks>
    internal GLShader(GL gl, CompiledShaderProgram shaderProgram)
    {
        _gl = gl;
        _program = gl.CreateProgram();
        _gl.ProgramBinary(_program, (GLEnum)shaderProgram.Format, 
            new ReadOnlySpan<byte>(shaderProgram.Binary), (uint)shaderProgram.Binary.Length);
    }

    /// <summary>
    /// Releases GPU shader program resources.
    /// </summary>
    /// <remarks>Calls glDeleteProgram(). After disposal, this shader cannot be used.</remarks>
    public void Dispose() => _gl.DeleteProgram(_program);

    /// <summary>
    /// Activates this shader program for subsequent rendering operations.
    /// </summary>
    /// <remarks>Calls glUseProgram(). Subsequent Draw* calls use this shader.</remarks>
    public void Apply() => _gl.UseProgram(_program);

    /// <summary>
    /// Exports compiled shader program to binary format for caching.
    /// </summary>
    /// <returns>CompiledShaderProgram with binary data and GPU format identifier.</returns>
    /// <remarks>
    /// Retrieves binary representation from GPU (glGetProgramBinary). 
    /// Store returned binary with shader source as key for fast future loading.
    /// Binary format is device-specific and may vary across GPU drivers.
    /// </remarks>
    public CompiledShaderProgram Export()
    {
        var length = new int[1];
        _gl.GetProgram(_program, ProgramPropertyARB.ProgramBinaryLength, length);

        var binary = new Span<byte>(new byte[length[0]]);
        _gl.GetProgramBinary(_program, out _, out var format, binary);
        return new CompiledShaderProgram(binary.ToArray(), (int)format);
    }


    private int GetUniformLocation(string name) => _gl.GetUniformLocation(_program, name);

    /// <summary>
    /// Retrieves metadata for all active uniform variables in this shader program.
    /// </summary>
    /// <returns>Dictionary mapping uniform names to UniformInfo (type and array size).</returns>
    /// <remarks>
    /// Results are cached after first call (lazy initialization).
    /// Queries GPU for active uniforms, filters out unused uniforms optimized away by driver.
    /// Use for shader introspection, debugging, or dynamic uniform setup.
    /// </remarks>
    public IReadOnlyDictionary<string, UniformInfo> GetUniformsInfo()
    {
        if (_uniformsCache != null)
            return _uniformsCache;

        _uniformsCache = new Dictionary<string, UniformInfo>();
        
        _gl.GetProgram(_program, ProgramPropertyARB.ActiveUniforms, out int uniformCount);
        _gl.GetProgram(_program, ProgramPropertyARB.ActiveUniformMaxLength, out int maxNameLength);

        for (int i = 0; i < uniformCount; i++)
        {
            _gl.GetActiveUniform(_program, (uint)i, (uint)maxNameLength, out uint actualLength, out int size, out GLEnum type, out string name);
            _uniformsCache[name] = new UniformInfo(name, type, size);
        }

        return _uniformsCache;
    }

    /// <summary>
    /// Retrieves the vertex attribute location by name.
    /// </summary>
    /// <param name="name">Attribute variable name as declared in GLSL vertex shader.</param>
    /// <returns>OpenGL attribute location index (0-15 typical).</returns>
    /// <remarks>Used when configuring vertex buffer attributes with GLVertexAttributes.AddAttribute().</remarks>
    public uint GetAttributeLocation(string name) => (uint) _gl.GetAttribLocation(_program, name);

    /// <summary>
    /// Sets unsigned integer uniform value.
    /// </summary>
    /// <param name="name">Uniform variable name.</param>
    /// <param name="val">Unsigned integer value.</param>
    /// <remarks>Calls glUniform1ui(). Shader must be active (Apply() called) for changes to take effect.</remarks>
    public void SetUniform(string name, uint val) => _gl.Uniform1(GetUniformLocation(name), val);

    /// <summary>
    /// Sets signed integer uniform value.
    /// </summary>
    /// <param name="name">Uniform variable name.</param>
    /// <param name="val">Signed integer value.</param>
    /// <remarks>Calls glUniform1i(). Shader must be active for changes to take effect.</remarks>
    public void SetUniform(string name, int val) => _gl.Uniform1(GetUniformLocation(name), val);

    /// <summary>
    /// Sets single-precision floating point uniform value.
    /// </summary>
    /// <param name="name">Uniform variable name.</param>
    /// <param name="val">Float value.</param>
    /// <remarks>Calls glUniform1f(). Shader must be active for changes to take effect.</remarks>
    public void SetUniform(string name, float val) => _gl.Uniform1(GetUniformLocation(name), val);

    /// <summary>
    /// Sets double-precision floating point uniform value.
    /// </summary>
    /// <param name="name">Uniform variable name.</param>
    /// <param name="val">Double value.</param>
    /// <remarks>Calls glUniform1d(). Shader must be active for changes to take effect.</remarks>
    public void SetUniform(string name, double val) => _gl.Uniform1(GetUniformLocation(name), val);

    /// <summary>
    /// Sets 2D float vector uniform value.
    /// </summary>
    /// <param name="name">Uniform variable name.</param>
    /// <param name="vec">Vector value with X and Y components.</param>
    /// <remarks>Calls glUniform2f().</remarks>
    public void SetUniform(string name, FVector2 vec) => 
        _gl.Uniform2(GetUniformLocation(name), vec.X, vec.Y);

    /// <summary>
    /// Sets 2D integer vector uniform value.
    /// </summary>
    /// <param name="name">Uniform variable name.</param>
    /// <param name="vec">Vector value with X and Y components.</param>
    /// <remarks>Calls glUniform2i().</remarks>
    public void SetUniform(string name, IVector2 vec) => 
        _gl.Uniform2(GetUniformLocation(name), vec.X, vec.Y);

    /// <summary>
    /// Sets 3D float vector uniform value.
    /// </summary>
    /// <param name="name">Uniform variable name.</param>
    /// <param name="vec">Vector value with X, Y, and Z components.</param>
    /// <remarks>Calls glUniform3f().</remarks>
    public void SetUniform(string name, FVector3 vec) => 
        _gl.Uniform3(GetUniformLocation(name), vec.X, vec.Y, vec.Z);

    /// <summary>
    /// Sets 3D integer vector uniform value.
    /// </summary>
    /// <param name="name">Uniform variable name.</param>
    /// <param name="vec">Vector value with X, Y, and Z components.</param>
    /// <remarks>Calls glUniform3i().</remarks>
    public void SetUniform(string name, IVector3 vec) => 
        _gl.Uniform3(GetUniformLocation(name), vec.X, vec.Y, vec.Z);

    /// <summary>
    /// Sets 4D float vector uniform value (often used for colors with alpha).
    /// </summary>
    /// <param name="name">Uniform variable name.</param>
    /// <param name="vec">Vector value with X, Y, Z, and W components.</param>
    /// <remarks>Calls glUniform4f().</remarks>
    public void SetUniform(string name, FVector4 vec) => 
        _gl.Uniform4(GetUniformLocation(name), vec.X, vec.Y, vec.Z, vec.W);

    /// <summary>
    /// Sets 4D integer vector uniform value.
    /// </summary>
    /// <param name="name">Uniform variable name.</param>
    /// <param name="vec">Vector value with X, Y, Z, and W components.</param>
    /// <remarks>Calls glUniform4i().</remarks>
    public void SetUniform(string name, IVector4 vec) => 
        _gl.Uniform4(GetUniformLocation(name), vec.X, vec.Y, vec.Z, vec.W);

    /// <summary>
    /// Sets 2x2 float matrix uniform value.
    /// </summary>
    /// <param name="name">Uniform variable name.</param>
    /// <param name="mtx">Matrix value.</param>
    /// <param name="transpose">If true, transposes matrix before sending to GPU.</param>
    /// <remarks>Calls glUniformMatrix2fv().</remarks>
    public void SetUniform(string name, FMatrix2x2 mtx, bool transpose) => 
        _gl.UniformMatrix2(GetUniformLocation(name), 1, transpose, mtx);

    /// <summary>
    /// Sets 2x3 float matrix uniform value.
    /// </summary>
    public void SetUniform(string name, FMatrix2x3 mtx, bool transpose) => 
        _gl.UniformMatrix2x3(GetUniformLocation(name), 1, transpose, mtx);

    /// <summary>
    /// Sets 2x4 float matrix uniform value.
    /// </summary>
    public void SetUniform(string name, FMatrix2x4 mtx, bool transpose) => 
        _gl.UniformMatrix2x4(GetUniformLocation(name), 1, transpose, mtx);

    /// <summary>
    /// Sets 3x2 float matrix uniform value.
    /// </summary>
    public void SetUniform(string name, FMatrix3x2 mtx, bool transpose) => 
        _gl.UniformMatrix3x2(GetUniformLocation(name), 1, transpose, mtx);

    /// <summary>
    /// Sets 3x3 float matrix uniform value (common for 2D transformations).
    /// </summary>
    /// <param name="name">Uniform variable name.</param>
    /// <param name="mtx">Matrix value.</param>
    /// <param name="transpose">If true, transposes matrix before sending to GPU.</param>
    /// <remarks>Calls glUniformMatrix3fv().</remarks>
    public void SetUniform(string name, FMatrix3x3 mtx, bool transpose) => 
        _gl.UniformMatrix3(GetUniformLocation(name), 1, transpose, mtx);

    /// <summary>
    /// Sets 3x4 float matrix uniform value.
    /// </summary>
    public void SetUniform(string name, FMatrix3x4 mtx, bool transpose) => 
        _gl.UniformMatrix3x4(GetUniformLocation(name), 1, transpose, mtx);

    /// <summary>
    /// Sets 4x2 float matrix uniform value.
    /// </summary>
    public void SetUniform(string name, FMatrix4x2 mtx, bool transpose) => 
        _gl.UniformMatrix4x2(GetUniformLocation(name), 1, transpose, mtx);

    /// <summary>
    /// Sets 4x3 float matrix uniform value.
    /// </summary>
    public void SetUniform(string name, FMatrix4x3 mtx, bool transpose) => 
        _gl.UniformMatrix4x3(GetUniformLocation(name), 1, transpose, mtx);

    /// <summary>
    /// Sets 4x4 float matrix uniform value (standard for 3D transformations).
    /// </summary>
    /// <param name="name">Uniform variable name.</param>
    /// <param name="mtx">Matrix value (model, view, or projection matrix).</param>
    /// <param name="transpose">If true, transposes matrix before sending to GPU.</param>
    /// <remarks>Calls glUniformMatrix4fv(). Most common matrix uniform for 3D rendering.</remarks>
    public void SetUniform(string name, FMatrix4x4 mtx, bool transpose) => 
        _gl.UniformMatrix4(GetUniformLocation(name), 1, transpose, mtx);

    /// <summary>
    /// Gets the underlying OpenGL program ID.
    /// </summary>
    uint IPointable<uint>.Pointer => _program;
}