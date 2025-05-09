using System.Text;
using IgdrasilEngine.Engine.Utils;
using NAudio.Wave;

namespace IgdrasilEngine.Engine.Audio.Codecs.NAC;

public class NacReader : WaveStream, ISampleProvider, IWaveProvider
{
    public NacReader(Stream inStream, bool leaveOpen = true)
    {
        using var reader = new BinaryReader(inStream, Encoding.UTF8, leaveOpen);
        // TODO: Fourier coded frames with compensation
    }
    
    public override int Read(byte[] buffer, int offset, int count)
    {
        throw new NotImplementedException();
    }

    public int Read(float[] buffer, int offset, int count)
    {
        throw new NotImplementedException();
    }


    public override WaveFormat WaveFormat { get; }
    public override long Length { get; }
    public override long Position { get; set; }
}