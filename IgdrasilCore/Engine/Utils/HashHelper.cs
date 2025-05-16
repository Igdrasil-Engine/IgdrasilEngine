using System.Security.Cryptography;
using System.Text;
using IgdrasilEngine.Engine.Utils.Adler;
using IgdrasilEngine.Engine.Utils.CRC;

namespace IgdrasilEngine.Engine.Utils;

public static class HashHelper
{
    
    public static string GenerateSha1(Stream stream) => Convert.ToHexString(SHA1.HashData(stream));
    public static string GenerateSha1(byte[] data) => Convert.ToHexString(SHA1.HashData(data));
    public static string GenerateSha1(string str) => GenerateSha1(Encoding.UTF8.GetBytes(str));

    public static string GenerateSha256(Stream stream) => Convert.ToHexString(SHA256.HashData(stream));
    public static string GenerateSha256(byte[] data) => Convert.ToHexString(SHA256.HashData(data));
    public static string GenerateSha256(string str) => GenerateSha256(Encoding.UTF8.GetBytes(str));

    public static string GenerateSha384(Stream stream) => Convert.ToHexString(SHA384.HashData(stream));
    public static string GenerateSha384(byte[] data) => Convert.ToHexString(SHA384.HashData(data));
    public static string GenerateSha384(string str) => GenerateSha384(Encoding.UTF8.GetBytes(str));

    public static string GenerateSha512(Stream stream) => Convert.ToHexString(SHA512.HashData(stream));
    public static string GenerateSha512(byte[] data) => Convert.ToHexString(SHA512.HashData(data));
    public static string GenerateSha512(string str) => GenerateSha512(Encoding.UTF8.GetBytes(str));

    public static string GenerateMd5(Stream stream) => Convert.ToHexString(MD5.HashData(stream));
    public static string GenerateMd5(byte[] data) => Convert.ToHexString(MD5.HashData(data));
    public static string GenerateMd5(string str) => GenerateMd5(Encoding.UTF8.GetBytes(str));

    public static byte GenerateCrc8(Stream stream) => CRC8.Compute(stream);
    public static byte GenerateCrc8(byte[] data) => CRC8.Compute(data);
    public static byte GenerateCrc8(string str) => GenerateCrc8(Encoding.UTF8.GetBytes(str));

    public static ushort GenerateCrc16(Stream stream) => CRC16.Compute(stream);
    public static ushort GenerateCrc16(byte[] data) => CRC16.Compute(data);
    public static ushort GenerateCrc16(string str) => GenerateCrc16(Encoding.UTF8.GetBytes(str));

    public static uint GenerateCrc32(Stream stream) => CRC32.Compute(stream);
    public static uint GenerateCrc32(byte[] data) => CRC32.Compute(data);
    public static uint GenerateCrc32(string str) => GenerateCrc32(Encoding.UTF8.GetBytes(str));

    public static ushort GenerateAdler16(Stream stream) => Adler16.Compute(stream);
    public static ushort GenerateAdler16(byte[] data) => Adler16.Compute(data);
    public static ushort GenerateAdler16(string str) => GenerateAdler16(Encoding.UTF8.GetBytes(str));
    
    public static uint GenerateAdler32(Stream stream) => Adler32.Compute(stream);
    public static uint GenerateAdler32(byte[] data) => Adler32.Compute(data);
    public static uint GenerateAdler32(string str) => GenerateAdler32(Encoding.UTF8.GetBytes(str));
}