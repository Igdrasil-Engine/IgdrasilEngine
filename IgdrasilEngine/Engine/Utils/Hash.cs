using System.Numerics;
using System.Security.Cryptography;
using IgdrasilEngine.Engine.Utils.CRC;

namespace IgdrasilEngine.Engine.Utils;

public static class Hash
{
    public static string GenerateSha1(Stream stream)
    {
        return Convert.ToHexString(SHA1.HashData(stream));
    }
    public static string GenerateSha256(Stream stream)
    {
        return Convert.ToHexString(SHA256.HashData(stream));
    }
    public static string GenerateSha384(Stream stream)
    {
        return Convert.ToHexString(SHA384.HashData(stream));
    }
    public static string GenerateSha512(Stream stream)
    {
        return Convert.ToHexString(SHA512.HashData(stream));
    }
    public static string GenerateMd5(Stream stream)
    {
        return Convert.ToHexString(MD5.HashData(stream));
    }
}