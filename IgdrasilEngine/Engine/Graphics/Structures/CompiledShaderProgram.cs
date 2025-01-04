using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using Silk.NET.Windowing;

namespace IgdrasilEngine.Engine.Graphics.Structures;

public struct CompiledShaderProgram
{
    [SerializableField] internal int Format { get; private set; }
    [SerializableField] internal byte[] Binary { get; private set; }

    public CompiledShaderProgram(Stream stream)
    {
        using var reader = new BinaryReader(stream);
        Format = reader.ReadInt32();
        var len = reader.ReadInt32();
        Binary = reader.ReadBytes(len);
    }
    internal CompiledShaderProgram(byte[] binary, int format)
    {
        Binary = binary;
        Format = format;
    }

    public void Save(Stream stream)
    {
        using var writer = new BinaryWriter(stream);
        writer.Write(Convert.ToInt32(Format));
        writer.Write(Binary.Length);
        writer.Write(Binary);
    }

    public static CompiledShaderProgram Compile(GL gl, IReadOnlyList<ShaderScript> shaders)
    {
        var program = gl.CreateProgram();
        var shaderPtrs = new uint[shaders.Count];
        for (var i = 0; i < shaders.Count; i++)
        {
            var (type, code) = shaders[i];
            shaderPtrs[i] = gl.CreateShader(type);
            gl.ShaderSource(shaderPtrs[i], code);
            gl.CompileShader(shaderPtrs[i]);
            var loadStatus = gl.GetShader(shaderPtrs[i], ShaderParameterName.CompileStatus);
            if (loadStatus == 0)
            {
                gl.GetShaderInfoLog(shaderPtrs[i], out var info);
                Console.WriteLine(info);
            }

            gl.AttachShader(program, shaderPtrs[i]);
        }

        gl.LinkProgram(program);
        var linkStatus = gl.GetProgram(program, ProgramPropertyARB.LinkStatus);
        if (linkStatus == 0)
        {
            gl.GetShaderInfoLog(program, out var info);
            Console.WriteLine(info);
        }

        for (var i = 0; i < shaders.Count; i++)
        {
            gl.DetachShader(program, shaderPtrs[i]);
            gl.DeleteShader(shaderPtrs[i]);
        }
        
        var length = new int[1];
        gl.GetProgram(program, ProgramPropertyARB.ProgramBinaryLength, length);

        var binary = new Span<byte>(new byte[length[0]]);
        gl.GetProgramBinary(program, out _, out var format, binary);
        return new CompiledShaderProgram(binary.ToArray(), (int)format);
    }
}