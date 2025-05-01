using System.Text;
using IgdrasilEngine.Engine.Utils;
using NAudio.Wave;

namespace IgdrasilEngine.Engine.Audio.Codecs.Readers;

public class FlacReader : WaveStream, ISampleProvider, IWaveProvider
{
    private const uint Header = 0x664C6143;
    private ushort _minBlockSize;
    private ushort _maxBlockSize;
    private uint _minFrameSize;
    private uint _maxFrameSize;
    private uint _sampleRate;
    private byte _channels;
    private byte _bitDepth;
    private ulong _sampleCount;
    private byte[] _checkSum;
    private (ulong, ulong, ushort)[] _seekTable;
    private readonly Dictionary<string, string> _fields = new();
    
    public string Vendor { get; private set; } = "Unknown";
    public IReadOnlyDictionary<string, string> Fields => _fields;
    
    public FlacReader(Stream inStream, bool leaveOpen = true)
    {
        using var reader = new BinaryReaderWithEndians(inStream, Encoding.UTF8, leaveOpen);
        if (reader.ReadUInt32BE() != Header)
            throw new InvalidDataException("Stream is not a FLAC audio file!");
        uint block;
        do
        {
            block = reader.ReadUInt32BE();
            var len = block & 0b_11111111_11111111_11111111;
            var type = (block & 0b_1111111_00000000_00000000_00000000) >>> 24;
            switch (type)
            {
                case 0: // Stream info
                {
                    _minBlockSize = reader.ReadUInt16BE();
                    _maxBlockSize = reader.ReadUInt16BE();
                    _minFrameSize = BitConverter.ToUInt32(reader.ReadBytesBE(3).Append<byte>(0).ToArray());
                    _maxFrameSize = BitConverter.ToUInt32(reader.ReadBytesBE(3).Append<byte>(0).ToArray());
                    var bits = reader.ReadUInt64BE();
                    _sampleRate = (uint)((bits & 0xFF_FF_F0_00_00_00_00_00) >> 44);
                    _channels = (byte)((bits & 0xE_00_00_00_00_00) >> 41);
                    _bitDepth = (byte)((bits & 0x1_F0_00_00_00_00) >> 36);
                    _sampleCount = bits & 0xF_FF_FF_FF_FF;
                    _checkSum = reader.ReadBytes(16);
                    break;
                }
                case 1: // Padding
                {
                    reader.BaseStream.Seek(len, SeekOrigin.Current);
                    break;
                }
                case 3: // Seek Table
                {
                    _seekTable = new (ulong, ulong, ushort)[len / 18];
                    for (var i = 0; i < _seekTable.Length; i++)
                        _seekTable[i] = (
                            reader.ReadUInt64BE(), 
                            reader.ReadUInt64BE(), 
                            reader.ReadUInt16BE()
                        );
                    break;
                }
                case 4: // Vorbis comment
                {
                    Vendor = Encoding.UTF8.GetString(reader.ReadBytes(reader.ReadInt32()));
                    var fieldCount = reader.ReadUInt32();
                    for (var i = 0; i < fieldCount; i++)
                    {
                        var field = Encoding.UTF8.GetString(reader.ReadBytes(reader.ReadInt32()));
                        var idx = field.IndexOf('=');
                        _fields.Add(field[..idx], idx == -1 ? "true" : field[(idx + 1)..]);
                    }
                    break;
                }
                case 127:
                    throw new FormatException("Forbidden!");
                case 2: // Application
                case 5: // Cuesheet
                case 6: // Picture
                default:
                {
                    reader.BaseStream.Seek(len, SeekOrigin.Current);
                    break;
                }
            }
        } while ((block & 0x80000000) == 0);
    }

    private void DecodeAudioFrame(BinaryReaderWithEndians reader)
    {
        // Header
        var bits = reader.ReadUInt16BE();
        if ((bits & 0xFF_F8) != 0xFF_F8)
            throw new FormatException("Audio frame desynchronized!");
        var blockingStrategy = (bits & 1) == 1;
        bits = reader.ReadByte();
        var blockBitCount = bits & 0xF0;
        var sampleRate = bits & 0xF;
        bits = reader.ReadByte();
        var stereoSide = bits & 0xF;
        var bitDepth = bits & 0xE;
        var mandatory = bits & 1;
        var frameNumber = reader.ReadByte();
        var blockSize = reader.ReadByte();
        var frameHeader = reader.ReadByte();
        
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