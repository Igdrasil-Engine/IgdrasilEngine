using IgdrasilEngine.Engine.Attributes;
using Silk.NET.OpenGL;

namespace IgdrasilEngine.Engine.Graphics.Structures.Shaders;
/// <summary>
/// Скомпилированная программа шейдера
/// </summary>
public struct CompiledShaderProgram
{
    /// <summary>
    /// Формат скомпилированного шейдера
    /// </summary>
    [SerializableField] public int Format { get; private set; }
    /// <summary>
    /// Бинарные данные скомпилированного шейдера
    /// </summary>
    [SerializableField] public byte[] Binary { get; private set; }

    /// <summary>
    /// Инициализирует скомпилированную программу шейдера из потока
    /// </summary>
    /// <param name="stream">Поток для чтения данных</param>
    public CompiledShaderProgram(Stream stream)
    {
        using var reader = new BinaryReader(stream);
        Format = reader.ReadInt32();
        var len = reader.ReadInt32();
        Binary = reader.ReadBytes(len);
    }
    /// <summary>
    /// Инициализирует скомпилированную программу шейдера из бинарных данных
    /// </summary>
    /// <param name="binary">Бинарные данные скомпилированного шейдера</param>
    /// <param name="format">Формат скомпилированного шейдера</param>
    public CompiledShaderProgram(byte[] binary, int format)
    {
        Binary = binary;
        Format = format;
    }
    /// <summary>
    /// Сохраняет скомпилированную программу шейдера в поток
    /// </summary>
    /// <param name="stream">Поток для записи данных</param>
    public void Save(Stream stream)
    {
        using var writer = new BinaryWriter(stream);
        writer.Write(Convert.ToInt32(Format));
        writer.Write(Binary.Length);
        writer.Write(Binary);
    }
    /// <summary>
    /// Компилирует шейдерную программу из заданных шейдеров
    /// </summary>
    /// <param name="gl">Объект OpenGL для выполнения операций</param>
    /// <param name="shaders">Список шейдеров для компиляции</param>
    /// <returns>Скомпилированная программа шейдера</returns>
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
            gl.GetProgramInfoLog(program, out var info);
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