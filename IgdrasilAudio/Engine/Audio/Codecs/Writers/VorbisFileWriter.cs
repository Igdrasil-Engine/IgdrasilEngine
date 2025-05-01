namespace IgdrasilEngine.Engine.Audio.Codecs.Writers;

public class VorbisFileWriter : Stream
{
    public override int Read(byte[] buffer, int offset, int count) => 
        throw new InvalidOperationException("Cannot set length of a Mp3FileWriter");

    public override long Seek(long offset, SeekOrigin origin) => 
        throw new InvalidOperationException("Cannot set length of a Mp3FileWriter");

    public override void SetLength(long value) => 
        throw new InvalidOperationException("Cannot set length of a Mp3FileWriter");

    public override void Write(byte[] buffer, int offset, int count)
    {
        throw new NotImplementedException();
    }
    
    public override void Flush()
    {
        throw new NotImplementedException();
    }

    public override bool CanRead => false;
    public override bool CanSeek => false;
    public override bool CanWrite => true;
    public override long Length { get; }
    public override long Position { get; set; }
}