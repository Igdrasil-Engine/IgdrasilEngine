using IgdrasilEngine.Engine.Audio;
using NAudio.FileFormats.Wav;
using NAudio.Utils;
using NAudio.Wave;

namespace IgdrasilEngine.Engine.IO.Audio;

public class FixedWaveChunkReader
{
     private WaveFormat _waveFormat;
  private long _dataChunkPosition;
  private long _dataChunkLength;
  private List<RiffChunk> _riffChunks;
  private readonly bool _strictMode;
  private bool _isRf64;
  private readonly bool _storeAllChunks;
  private long _riffSize;

  public FixedWaveChunkReader()
  {
    _storeAllChunks = true;
    _strictMode = false;
  }

  public void ReadWaveHeader(Stream stream)
  {
    _dataChunkPosition = -1L;
    _waveFormat = null;
    _riffChunks = [];
    _dataChunkLength = 0L;
    var binaryReader = new BinaryReader(stream);
    ReadRiffHeader(binaryReader);
    _riffSize = binaryReader.ReadUInt32();
    if (binaryReader.ReadInt32() != ChunkIdentifier.ChunkIdentifierToInt32("WAVE"))
      throw new FormatException("Not a WAVE file - no WAVE header");
    if (_isRf64)
      ReadDs64Chunk(binaryReader);
    var int321 = ChunkIdentifier.ChunkIdentifierToInt32("data");
    var int322 = ChunkIdentifier.ChunkIdentifierToInt32("fmt ");
    var num1 = System.Math.Min(_riffSize + 8L, stream.Length);
    while (stream.Position <= num1 - 8L)
    {
      var chunkIdentifier = binaryReader.ReadInt32();
      var num2 = binaryReader.ReadUInt32();
      if (chunkIdentifier == int321)
      {
        _dataChunkPosition = stream.Position;
        if (num2 is 0 or uint.MaxValue)
        { 
          num2 = (uint)(num1 - _dataChunkPosition);
          AudioSystem.Logger.Warning("Audio file without data chunk size!");
        }
        if (!_isRf64)
          _dataChunkLength = num2;
        stream.Position += num2;
      }
      else if (chunkIdentifier == int322)
      {
        _waveFormat = num2 <= int.MaxValue ? WaveFormat.FromFormatChunk(binaryReader, (int) num2) : throw new InvalidDataException($"Format chunk length must be between 0 and {int.MaxValue}.");
      }
      else
      {
        if (num2 > stream.Length - stream.Position)
        {
          if (!_strictMode) break;
          break;
        }
        if (_storeAllChunks)
        {
          if (num2 > int.MaxValue)
            throw new InvalidDataException($"RiffChunk chunk length must be between 0 and {int.MaxValue}.");
          _riffChunks.Add(GetRiffChunk(stream, chunkIdentifier, (int) num2));
        }
        stream.Position += num2;
      }
      if (num2 % 2U != 0U && binaryReader.PeekChar() == 0)
        ++stream.Position;
    }
    if (_waveFormat == null)
      throw new FormatException("Invalid WAV file - No fmt chunk found");
    if (_dataChunkPosition == -1L)
      throw new FormatException("Invalid WAV file - No data chunk found");
  }

  /// <summary>http://tech.ebu.ch/docs/tech/tech3306-2009.pdf</summary>
  private void ReadDs64Chunk(BinaryReader reader)
  {
    var int32 = ChunkIdentifier.ChunkIdentifierToInt32("ds64");
    var num = reader.ReadInt32() == int32 ? reader.ReadInt32() : throw new FormatException("Invalid RF64 WAV file - No ds64 chunk found");
    _riffSize = reader.ReadInt64();
    _dataChunkLength = reader.ReadInt64();
    reader.ReadInt64();
    reader.ReadBytes(num - 24);
  }

  private static RiffChunk GetRiffChunk(Stream stream, int chunkIdentifier, int chunkLength)
  {
    return new RiffChunk(chunkIdentifier, chunkLength, stream.Position);
  }

  private void ReadRiffHeader(BinaryReader br)
  {
    var num = br.ReadInt32();
    if (num == ChunkIdentifier.ChunkIdentifierToInt32("RF64"))
      _isRf64 = true;
    else if (num != ChunkIdentifier.ChunkIdentifierToInt32("RIFF"))
      throw new FormatException("Not a WAVE file - no RIFF header");
  }

  /// <summary>WaveFormat</summary>
  public WaveFormat WaveFormat => _waveFormat;

  /// <summary>Data Chunk Position</summary>
  public long DataChunkPosition => _dataChunkPosition;

  /// <summary>Data Chunk Length</summary>
  public long DataChunkLength => _dataChunkLength;

  /// <summary>Riff Chunks</summary>
  public List<RiffChunk> RiffChunks => _riffChunks;
}