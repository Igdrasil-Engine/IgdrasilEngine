using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using IgdrasilEngine.Engine.Utils.CRC;

namespace IgdrasilEngine.Engine.Utils;

public static class Hash
{
    public static string GenerateSha1(Stream stream)
    {
        return Convert.ToHexString(SHA1.HashData(stream));
    }
    public static string GenerateSha1(byte[] data)
    {
        return Convert.ToHexString(SHA1.HashData(data));
    }
    public static string GenerateSha1(string str)
    {
        return GenerateSha1(Encoding.UTF8.GetBytes(str));
    }
    
    public static string GenerateSha256(Stream stream)
    {
        return Convert.ToHexString(SHA256.HashData(stream));
    }
    public static string GenerateSha256(byte[] data)
    {
        return Convert.ToHexString(SHA256.HashData(data));
    }
    public static string GenerateSha256(string str)
    {
        return GenerateSha256(Encoding.UTF8.GetBytes(str));
    }
    
    public static string GenerateSha384(Stream stream)
    {
        return Convert.ToHexString(SHA384.HashData(stream));
    }
    public static string GenerateSha384(byte[] data)
    {
        return Convert.ToHexString(SHA384.HashData(data));
    }
    public static string GenerateSha384(string str)
    {
        return GenerateSha384(Encoding.UTF8.GetBytes(str));
    }
    
    public static string GenerateSha512(Stream stream)
    {
        return Convert.ToHexString(SHA512.HashData(stream));
    }
    public static string GenerateSha512(byte[] data)
    {
        return Convert.ToHexString(SHA512.HashData(data));
    }
    public static string GenerateSha512(string str)
    {
        return GenerateSha512(Encoding.UTF8.GetBytes(str));
    }
    
    public static string GenerateMd5(Stream stream)
    {
        return Convert.ToHexString(MD5.HashData(stream));
    }
    public static string GenerateMd5(byte[] data)
    {
        return Convert.ToHexString(MD5.HashData(data));
    }
    public static string GenerateMd5(string str)
    {
        return GenerateMd5(Encoding.UTF8.GetBytes(str));
    }
    
    public static byte GenerateCrc8(Stream stream)
    {
        return CRC8.Compute(stream);
    }
    public static byte GenerateCrc8(byte[] data)
    {
        return CRC8.Compute(data);
    }
    public static byte GenerateCrc8(string str)
    {
        return GenerateCrc8(Encoding.UTF8.GetBytes(str));
    }
    
    public static ushort GenerateCrc16(Stream stream)
    {
        return CRC16.Compute(stream);
    }
    public static ushort GenerateCrc16(byte[] data)
    {
        return CRC16.Compute(data);
    }
    public static ushort GenerateCrc16(string str)
    {
        return GenerateCrc16(Encoding.UTF8.GetBytes(str));
    }
    
    public static uint GenerateCrc32(Stream stream)
    {
        return CRC32.Compute(stream);
    }
    public static uint GenerateCrc32(byte[] data)
    {
        return CRC32.Compute(data);
    }
    public static uint GenerateCrc32(string str)
    {
        return GenerateCrc32(Encoding.UTF8.GetBytes(str));
    }
}