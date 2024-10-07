using System.Security.Cryptography;

namespace IgdrasilEngine.Engine.Utils;

public static class Encryption
{
    private static readonly byte[] KeySalt = { 53, 54, 44, 146, 235, 179, 131, 9 };
    private static readonly byte[] IVSalt = { 254, 86, 189, 200, 236, 55, 44, 188 };
    public static byte[] CreateKey(string word, int keyBytes = 32) => CreateSequence(word, KeySalt, keyBytes);
    public static byte[] CreateIV(string word, int keyBytes = 32) => CreateSequence(word, IVSalt, keyBytes);
    private static byte[] CreateSequence(string word, byte[] salt, int keyBytes = 32)
    {
        const int iterations = 300;
        using var keyGenerator = new Rfc2898DeriveBytes(word, salt, iterations, HashAlgorithmName.SHA512);
        return keyGenerator.GetBytes(keyBytes);
    }
    
    public static byte[] GenerateKey(int keyBytes = 32)
    {
        using var aes = Aes.Create();
        aes.KeySize = keyBytes << 3;
        aes.GenerateKey();
        return aes.Key;
    }
    public static byte[] GenerateIV()
    {
        using var aes = Aes.Create();
        aes.GenerateIV();
        return aes.IV;
    }
    public static byte[] Encrypt(byte[] data, byte[] key, byte[] iv)
    {
        using var aes = Aes.Create();
        aes.KeySize = key.Length << 3;
        aes.BlockSize = 128;
        aes.Padding = PaddingMode.Zeros;

        aes.Key = key;
        aes.IV = iv;

        using var encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
        return PerformCryptography(data, encryptor);
    }

    public static byte[] Decrypt(byte[] data, byte[] key, byte[] iv)
    {
        using var aes = Aes.Create();
        aes.KeySize = key.Length << 3;
        aes.BlockSize = 128;
        aes.Padding = PaddingMode.Zeros;

        aes.Key = key;
        aes.IV = iv;

        using var decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
        return PerformCryptography(data, decryptor);
    }

    private static byte[] PerformCryptography(byte[] data, ICryptoTransform cryptoTransform)
    {
        using var ms = new MemoryStream();
        using var cryptoStream = new CryptoStream(ms, cryptoTransform, CryptoStreamMode.Write);
        cryptoStream.Write(data, 0, data.Length);
        cryptoStream.FlushFinalBlock();

        return ms.ToArray();
    }
}