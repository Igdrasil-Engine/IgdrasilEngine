using OpenTK.Graphics.OpenGL;

namespace IgdrasilEngine.Engine.Graphics.Structures;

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
                Console.WriteLine(GL.GetShaderInfoLog(shaderPtrs[i]));
            GL.AttachShader(Handle, shaderPtrs[i]);
        }
        GL.LinkProgram(Handle);
        GL.GetProgram(Handle, GetProgramParameterName.LinkStatus, out var linkStatus);
        if (linkStatus == 0)
            Console.WriteLine(GL.GetShaderInfoLog(Handle));

        for (var i = 0; i < shaders.Count; i++)
        {
            GL.DetachShader(Handle, shaderPtrs[i]);
            GL.DeleteShader(shaderPtrs[i]);
        }
    }

    private static int LoadShader(string path, ShaderType type, out int status)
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
    public int GetAttributeLocation(string name)
    {
        return GL.GetAttribLocation(Handle, name);
    }

    public void Dispose()
    {
        GL.DeleteProgram(Handle);
        GC.SuppressFinalize(this);
    }
}