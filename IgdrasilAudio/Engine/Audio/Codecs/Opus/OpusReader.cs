using NAudio.Wave;

namespace IgdrasilEngine.Engine.Audio.Codecs.Readers;

public class OpusReader : WaveStream, ISampleProvider, IWaveProvider
{
    private static int ilog(int n) => int.Log2(n);
    
    
    public OpusReader(Stream inStream)
    {
        throw new NotImplementedException();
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