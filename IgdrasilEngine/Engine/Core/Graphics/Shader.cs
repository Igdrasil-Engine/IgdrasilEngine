using OpenTK.Graphics.OpenGL4;

namespace IgdrasilEngine.Engine.Graphics;

public class Shader : IDisposable
{
    private int Handle;
    public Shader((string, ShaderType)[] shaders)
    {
        Handle = GL.CreateProgram();
        var shaderPtrs = new int[shaders.Length];
        for (var i = 0; i < shaders.Length; i++)
        {
            var (path, type) = shaders[i];
            shaderPtrs[i] = LoadShader(path, type, out var loadStatus);
            if (loadStatus == 0)
                Console.WriteLine(GL.GetShaderInfoLog(shaderPtrs[i]));
            GL.AttachShader(Handle, shaderPtrs[i]);
        }
        GL.LinkProgram(Handle);
        GL.GetProgram(Handle, GetProgramParameterName.LinkStatus, out var linkStatus);
        if (linkStatus == 0)
            Console.WriteLine(GL.GetShaderInfoLog(Handle));

        for (var i = 0; i < shaders.Length; i++)
        {
            GL.DetachShader(Handle, shaderPtrs[i]);
            GL.DeleteShader(shaderPtrs[i]);
        }
    }

    private int LoadShader(string path, ShaderType type, out int status)
    {
        var source = File.ReadAllText(path);
        var shader = GL.CreateShader(type);
        GL.ShaderSource(shader, source);
        GL.CompileShader(shader);
        GL.GetShader(shader, ShaderParameter.CompileStatus, out status);
        return shader;
    }
    
    public void Apply()
    {
        GL.UseProgram(Handle);
    }

    public int GetUniformLocation(string name)
    {
        return GL.GetUniformLocation(Handle, name);
    }

    public void Dispose()
    {
        GL.DeleteProgram(Handle);
        GC.SuppressFinalize(this);
    }
}