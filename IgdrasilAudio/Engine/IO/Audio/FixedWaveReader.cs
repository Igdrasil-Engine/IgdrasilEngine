using NAudio.FileFormats.Wav;
using NAudio.Wave;

namespace IgdrasilEngine.Engine.IO.Audio;

public class FixedWaveReader : WaveStream
{
  private readonly WaveFormat _waveFormat;
  private readonly bool _ownInput;
  private readonly long _dataPosition;
  private readonly long _dataChunkLength;
  private readonly object _lockObject = new();
  private Stream _waveStream;

  /// <summary>Supports opening a WAV file</summary>
  /// <remarks>The WAV file format is a real mess, but we will only
  /// support the basic WAV file format which actually covers the vast
  /// majority of WAV files out there. For more WAV file format information
  /// visit www.wotsit.org. If you have a WAV file that can't be read by
  /// this class, email it to the NAudio project and we will probably
  /// fix this reader to support it
  /// </remarks>
  public FixedWaveReader(string waveFile)
    : this(File.OpenRead(waveFile), true)
  {
  }

  /// <summary>Creates a Wave File Reader based on an input stream</summary>
  /// <param name="inputStream">The input stream containing a WAV file including header</param>
  public FixedWaveReader(Stream inputStream)
    : this(inputStream, false)
  {
  }

  private FixedWaveReader(Stream inputStream, bool ownInput)
  {
    _waveStream = inputStream;
    var waveFileChunkReader = new FixedWaveChunkReader();
    try
    {
      waveFileChunkReader.ReadWaveHeader(inputStream);
      _waveFormat = waveFileChunkReader.WaveFormat;
      _dataPosition = waveFileChunkReader.DataChunkPosition;
      _dataChunkLength = waveFileChunkReader.DataChunkLength;
      ExtraChunks = waveFileChunkReader.RiffChunks;
    }
    catch
    {
      if (ownInput)
        inputStream.Dispose();
      throw;
    }
    Position = 0L;
    _ownInput = ownInput;
  }

  /// <summary>
  /// Gets a list of the additional chunks found in this file
  /// </summary>
  public List<RiffChunk> ExtraChunks { get; }

  /// <summary>Gets the data for the specified chunk</summary>
  public byte[] GetChunkData(RiffChunk chunk)
  {
    var position = _waveStream.Position;
    _waveStream.Position = chunk.StreamPosition;
    var buffer = new byte[chunk.Length];
    _waveStream.ReadExactly(buffer, 0, buffer.Length);
    _waveStream.Position = position;
    return buffer;
  }

  /// <summary>
  /// Cleans up the resources associated with this SafeWaveReader
  /// </summary>
  protected override void Dispose(bool disposing)
  {
    if (disposing && _waveStream != null)
    {
      if (_ownInput)
        _waveStream.Dispose();
      _waveStream = null;
    }
    base.Dispose(disposing);
  }

  /// <summary>
  /// <see cref="P:NAudio.Wave.WaveStream.WaveFormat" />
  /// </summary>
  public override WaveFormat WaveFormat => _waveFormat;

  /// <summary>
  /// This is the length of audio data contained in this WAV file, in bytes
  /// (i.e. the byte length of the data chunk, not the length of the WAV file itself)
  /// <see cref="P:NAudio.Wave.WaveStream.WaveFormat" />
  /// </summary>
  public override long Length => _dataChunkLength;

  /// <summary>
  /// Number of Sample Frames  (if possible to calculate)
  /// This currently does not take into account number of channels
  /// Multiply number of channels if you want the total number of samples
  /// </summary>
  public long SampleCount
  {
    get
    {
      if (_waveFormat.Encoding == WaveFormatEncoding.Pcm || _waveFormat.Encoding == WaveFormatEncoding.Extensible || _waveFormat.Encoding == WaveFormatEncoding.IeeeFloat)
        return _dataChunkLength / (long) BlockAlign;
      throw new InvalidOperationException("Sample count is calculated only for the standard encodings");
    }
  }

  /// <summary>
  /// Position in the WAV data chunk.
  /// <see cref="P:System.IO.Stream.Position" />
  /// </summary>
  public sealed override long Position
  {
    get => _waveStream.Position - _dataPosition;
    set
    {
      lock (_lockObject)
      {
        value = System.Math.Min(value, Length);
        value -= value % (long) _waveFormat.BlockAlign;
        _waveStream.Position = value + _dataPosition;
      }
    }
  }

  /// <summary>
  /// Reads bytes from the Wave File
  /// <see cref="M:System.IO.Stream.Read(System.Byte[],System.Int32,System.Int32)" />
  /// </summary>
  public override int Read(byte[] array, int offset, int count)
  {
    if (count % _waveFormat.BlockAlign != 0)
      throw new ArgumentException($"Must read complete blocks: requested {count}, block align is {WaveFormat.BlockAlign}");
    lock (_lockObject)
    {
      if (Position + (long) count > _dataChunkLength)
        count = (int) (_dataChunkLength - Position);
      return _waveStream.Read(array, offset, count);
    }
  }

  /// <summary>
  /// Attempts to read the next sample or group of samples as floating point normalised into the range -1.0f to 1.0f
  /// </summary>
  /// <returns>An array of samples, 1 for mono, 2 for stereo etc. Null indicates end of file reached
  /// </returns>
  public float[] ReadNextSampleFrame()
  {
    switch (_waveFormat.Encoding)
    {
      case WaveFormatEncoding.Pcm:
      case WaveFormatEncoding.IeeeFloat:
      case WaveFormatEncoding.Extensible:
        var numArray = new float[_waveFormat.Channels];
        var count = _waveFormat.Channels * (_waveFormat.BitsPerSample / 8);
        var buffer = new byte[count];
        var num = Read(buffer, 0, count);
        if (num == 0)
          return (float[]) null;
        if (num < count)
          throw new InvalidDataException("Unexpected end of file");
        var startIndex = 0;
        for (var index = 0; index < _waveFormat.Channels; ++index)
        {
          if (_waveFormat.BitsPerSample == 16 /*0x10*/)
          {
            numArray[index] = (float) BitConverter.ToInt16(buffer, startIndex) / 32768f;
            startIndex += 2;
          }
          else if (_waveFormat.BitsPerSample == 24)
          {
            numArray[index] = (float) ((int) (sbyte) buffer[startIndex + 2] << 16 /*0x10*/ | (int) buffer[startIndex + 1] << 8 | (int) buffer[startIndex]) / 8388608f;
            startIndex += 3;
          }
          else if (_waveFormat.BitsPerSample == 32 /*0x20*/ && _waveFormat.Encoding == WaveFormatEncoding.IeeeFloat)
          {
            numArray[index] = BitConverter.ToSingle(buffer, startIndex);
            startIndex += 4;
          }
          else
          {
            if (_waveFormat.BitsPerSample != 32 /*0x20*/)
              throw new InvalidOperationException("Unsupported bit depth");
            numArray[index] = (float) BitConverter.ToInt32(buffer, startIndex) / (float) int.MaxValue;
            startIndex += 4;
          }
        }
        return numArray;
      default:
        throw new InvalidOperationException("Only 16, 24 or 32 bit PCM or IEEE float audio data supported");
    }
  }

  /// <summary>
  /// Attempts to read a sample into a float. n.b. only applicable for uncompressed formats
  /// Will normalise the value read into the range -1.0f to 1.0f if it comes from a PCM encoding
  /// </summary>
  /// <returns>False if the end of the WAV data chunk was reached</returns>
  [Obsolete("Use ReadNextSampleFrame instead (this version does not support stereo properly)")]
  public bool TryReadFloat(out float sampleValue)
  {
    var numArray = ReadNextSampleFrame();
    sampleValue = numArray != null ? numArray[0] : 0.0f;
    return numArray != null;
  }
}