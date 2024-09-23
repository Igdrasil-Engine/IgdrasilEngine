using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Math.Matrices;
using IgdrasilEngine.Engine.Math.Vectors;
using Silk.NET.OpenGL;

namespace IgdrasilEngine.Engine.Graphics.Core.Interfaces.OpenGL;

public class GLShader : IShader
{
    private readonly GL _gl;
    private uint _program;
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

    internal GLShader(GL gl, CompiledShaderProgram shaderProgram)
    {
        _gl = gl;
        _program = gl.CreateProgram();
        _gl.ProgramBinary(_program, (GLEnum)shaderProgram.Format, 
            new ReadOnlySpan<byte>(shaderProgram.Binary), (uint)shaderProgram.Binary.Length);
    }

    public void Dispose()
    {
        _gl.DeleteProgram(_program);
    }

    public void Apply()
    {
        _gl.UseProgram(_program);
    }

    public CompiledShaderProgram Export()
    {
        var length = new int[1];
        _gl.GetProgram(_program, ProgramPropertyARB.ProgramBinaryLength, length);

        var binary = new Span<byte>(new byte[length[0]]);
        _gl.GetProgramBinary(_program, out _, out var format, binary);
        return new CompiledShaderProgram(binary.ToArray(), (int)format);
    }

    public uint GetAttributeLocation(string name)
    {
        return (uint) _gl.GetAttribLocation(_program, name);
    }

    private int GetUniformLocation(string name)
    {
        return _gl.GetUniformLocation(_program, name);
    }
    
    public void SetUniform(string name, uint val)
    {
        _gl.Uniform1(GetUniformLocation(name), val);
    }

    public void SetUniform(string name, int val)
    {
        _gl.Uniform1(GetUniformLocation(name), val);
    }

    public void SetUniform(string name, float val)
    {
        _gl.Uniform1(GetUniformLocation(name), val);
    }

    public void SetUniform(string name, double val)
    {
        _gl.Uniform1(GetUniformLocation(name), val);
    }

    public void SetUniform(string name, Vector2 vec)
    {
        _gl.Uniform2(GetUniformLocation(name), vec.X, vec.Y);
    }

    public void SetUniform(string name, Vector2I vec)
    {
        _gl.Uniform2(GetUniformLocation(name), vec.X, vec.Y);
    }

    public void SetUniform(string name, Vector3 vec)
    {
        _gl.Uniform3(GetUniformLocation(name), vec.X, vec.Y, vec.Z);
    }

    public void SetUniform(string name, Vector3I vec)
    {
        _gl.Uniform3(GetUniformLocation(name), vec.X, vec.Y, vec.Z);
    }

    public void SetUniform(string name, Vector4 vec)
    {
        _gl.Uniform4(GetUniformLocation(name), vec.X, vec.Y, vec.Z, vec.W);
    }

    public void SetUniform(string name, Vector4I vec)
    {
        _gl.Uniform4(GetUniformLocation(name), vec.X, vec.Y, vec.Z, vec.W);
    }

    public void SetUniform(string name, Matrix2x2 mtx, bool transpose)
    {
        _gl.UniformMatrix2(GetUniformLocation(name), 1, transpose, mtx);
    }

    public void SetUniform(string name, Matrix2x3 mtx, bool transpose)
    {
        _gl.UniformMatrix2x3(GetUniformLocation(name), 1, transpose, mtx);
    }

    public void SetUniform(string name, Matrix2x4 mtx, bool transpose)
    {
        _gl.UniformMatrix2x4(GetUniformLocation(name), 1, transpose, mtx);
    }

    public void SetUniform(string name, Matrix3x2 mtx, bool transpose)
    {
        _gl.UniformMatrix3x2(GetUniformLocation(name), 1, transpose, mtx);
    }

    public void SetUniform(string name, Matrix3x3 mtx, bool transpose)
    {
        _gl.UniformMatrix3(GetUniformLocation(name), 1, transpose, mtx);
    }

    public void SetUniform(string name, Matrix3x4 mtx, bool transpose)
    {
        _gl.UniformMatrix3x4(GetUniformLocation(name), 1, transpose, mtx);
    }

    public void SetUniform(string name, Matrix4x2 mtx, bool transpose)
    {
        _gl.UniformMatrix4x2(GetUniformLocation(name), 1, transpose, mtx);
    }

    public void SetUniform(string name, Matrix4x3 mtx, bool transpose)
    {
        _gl.UniformMatrix4x3(GetUniformLocation(name), 1, transpose, mtx);
    }

    public void SetUniform(string name, Matrix4x4 mtx, bool transpose)
    {
        _gl.UniformMatrix4(GetUniformLocation(name), 1, transpose, mtx);
    }
}