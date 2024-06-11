using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;

namespace IgdrasilEngine.Engine.Graphics.Structures.Shading;

public class Shader : GameObject, IDisposable
{
    private int Handle;
    public Shader(IReadOnlyList<(string, ShaderType)> shaders)
    {
        Handle = GL.CreateProgram();
        var shaderPtrs = new int[shaders.Count];
        for (var i = 0; i < shaders.Count; i++)
        {
            var (path, type) = shaders[i];
            shaderPtrs[i] = LoadShader(path, type, out var loadStatus);
            if (loadStatus == 0)
            {
                GL.GetShaderInfoLog(shaderPtrs[i], out var info);
                Console.WriteLine(info);
            }

            GL.AttachShader(Handle, shaderPtrs[i]);
        }
        GL.LinkProgram(Handle);
        var linkStatus = GL.GetProgrami(Handle, ProgramProperty.LinkStatus);
        if (linkStatus == 0)
        {
            GL.GetShaderInfoLog(Handle, out var info);
            Console.WriteLine(info);
        }

        for (var i = 0; i < shaders.Count; i++)
        {
            GL.DetachShader(Handle, shaderPtrs[i]);
            GL.DeleteShader(shaderPtrs[i]);
        }
    }
    private static int LoadShader(string shaderCode, ShaderType type, out int status)
    {
        var shader = GL.CreateShader(type);
        GL.ShaderSource(shader, shaderCode);
        GL.CompileShader(shader);
        status = GL.GetShaderi(shader, ShaderParameterName.CompileStatus);
        return shader;
    }
    
    public void Apply()
    {
        GL.UseProgram(Handle);
    }
    public uint GetAttributeLocation(string name)
    {
        return (uint) GL.GetAttribLocation(Handle, name);
    }

    public void Dispose()
    {
        GL.DeleteProgram(Handle);
        GC.SuppressFinalize(this);
    }
    


    private int GetUniformLocation(string name)
    {
        return GL.GetUniformLocation(Handle, name);
    }
    public void SetUniform(string name, uint val)
    {
        GL.Uniform1ui(GetUniformLocation(name), val);
    }
    public void SetUniform(string name, int val)
    {
        GL.Uniform1i(GetUniformLocation(name), val);
    }
    public void SetUniform(string name, float val)
    {
        GL.Uniform1f(GetUniformLocation(name), val);
    }
    public void SetUniform(string name, double val)
    {
        GL.Uniform1d(GetUniformLocation(name), val);
    }
    
    public void SetUniform(string name, Vector2 vec)
    {
        GL.Uniform2f(GetUniformLocation(name), 1, vec);
    }
    public void SetUniform(string name, Vector2i vec)
    {
        GL.Uniform2i(GetUniformLocation(name), 1, vec);
    }
    
    public void SetUniform(string name, Vector3 vec)
    {
        GL.Uniform3f(GetUniformLocation(name), 1, vec);
    }
    public void SetUniform(string name, Vector3i vec)
    {
        GL.Uniform3i(GetUniformLocation(name), 1, vec);
    }
    
    public void SetUniform(string name, Vector4 vec)
    {
        GL.Uniform4f(GetUniformLocation(name), 1, vec);
    }
    public void SetUniform(string name, Vector4i vec)
    {
        GL.Uniform4i(GetUniformLocation(name), 1, vec);
    }
    public void SetUniform(string name, Color4<Rgba> vec)
    {
        GL.Uniform4f(GetUniformLocation(name), vec.X, vec.Y, vec.Z, vec.W);
    }
    public void SetUniform(string name, Quaternion vec)
    {
        GL.Uniform4f(GetUniformLocation(name), vec.X, vec.Y, vec.Z, vec.W);
    }
    
    public void SetUniform(string name, Matrix2 mtx, bool transpose)
    {
        GL.UniformMatrix2f(GetUniformLocation(name), 1, transpose, in mtx);
    }
    public void SetUniform(string name, Matrix2x3 mtx, bool transpose)
    {
        GL.UniformMatrix2x3f(GetUniformLocation(name), 1, transpose, in mtx);
    }
    public void SetUniform(string name, Matrix3x2 mtx, bool transpose)
    {
        GL.UniformMatrix3x2f(GetUniformLocation(name), 1, transpose, in mtx);
    }
    public void SetUniform(string name, Matrix2x4 mtx, bool transpose)
    {
        GL.UniformMatrix2x4f(GetUniformLocation(name), 1, transpose, in mtx);
    }
    public void SetUniform(string name, Matrix4x2 mtx, bool transpose)
    {
        GL.UniformMatrix4x2f(GetUniformLocation(name), 1, transpose, in mtx);
    }
    public void SetUniform(string name, Matrix3 mtx, bool transpose)
    {
        GL.UniformMatrix3f(GetUniformLocation(name), 1, transpose, in mtx);
    }
    public void SetUniform(string name, Matrix3x4 mtx, bool transpose)
    {
        GL.UniformMatrix3x4f(GetUniformLocation(name), 1, transpose, in mtx);
    }
    public void SetUniform(string name, Matrix4x3 mtx, bool transpose)
    {
        GL.UniformMatrix4x3f(GetUniformLocation(name), 1, transpose, in mtx);
    }
    public void SetUniform(string name, Matrix4 mtx, bool transpose)
    {
        GL.UniformMatrix4f(GetUniformLocation(name), 1, transpose, in mtx);
    }
}