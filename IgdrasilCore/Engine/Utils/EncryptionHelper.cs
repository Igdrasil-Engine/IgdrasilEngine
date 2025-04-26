using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;

namespace IgdrasilEngine.Engine.Utils;

public static class EncryptionHelper
{
    private static readonly byte[] KeySalt = [53, 54, 44, 146, 235, 179, 131, 9];
    private static readonly byte[] IVSalt = [254, 86, 189, 200, 236, 55, 44, 188];
    public static byte[] AesCreateKey(string word, [Range(16, 32)] int keyBytes = 32) => AesCreateSequence(word, KeySalt, keyBytes);
    public static byte[] AesCreateIV(string word, [Range(16, 32)] int keyBytes = 32) => AesCreateSequence(word, IVSalt, keyBytes);
    private static byte[] AesCreateSequence(string word, byte[] salt, [Range(16, 32)] int keyBytes = 32)
    {
        const int iterations = 300;
        using var keyGenerator = new Rfc2898DeriveBytes(word, salt, iterations, HashAlgorithmName.SHA512);
        return keyGenerator.GetBytes(keyBytes);
    }
    public static byte[] AesGenerateKey([Range(16, 32)] int keyBytes = 32)
    {
        using var aes = Aes.Create();
        aes.KeySize = keyBytes << 3;
        aes.GenerateKey();
        return aes.Key;
    }
    public static byte[] AesGenerateIV([Range(16, 32)] int keyBytes = 32)
    {
        using var aes = Aes.Create();
        aes.KeySize = keyBytes << 3;
        aes.GenerateIV();
        return aes.IV;
    }
    public static Stream AesEncrypt(Stream data, byte[] key, byte[] iv)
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
    public static byte[] AesEncrypt(byte[] data, byte[] key, byte[] iv)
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

    public static Stream AesDecrypt(Stream data, byte[] key, byte[] iv)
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
    public static byte[] AesDecrypt(byte[] data, byte[] key, byte[] iv)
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


    public static void RsaGenerateKeys(out byte[] privateKey, out byte[] publicKey, [Range(64, 2048)] int keySize = 512)
    {
        using var rsa = RSA.Create(keySize << 3);
        privateKey = rsa.ExportRSAPrivateKey();
        publicKey = rsa.ExportRSAPublicKey();
    }
    public static byte[] RsaEncrypt(byte[] data, byte[] publicKey, RSAEncryptionPadding padding, [Range(64, 2048)] int keySize = 512)
    {
        using var rsa = RSA.Create(keySize << 3);
        rsa.ImportRSAPublicKey(publicKey, out _);
        return rsa.Encrypt(data, padding);
    }
    public static byte[] RsaDecrypt(byte[] data, byte[] privateKey, RSAEncryptionPadding padding, [Range(64, 2048)] int keySize = 512)
    {
        using var rsa = RSA.Create(keySize << 3);
        rsa.ImportRSAPrivateKey(privateKey, out _);
        return rsa.Decrypt(data, padding);
    }
    
    
    private static byte[] PerformCryptography(byte[] data, ICryptoTransform cryptoTransform)
    {
        using var ms = new MemoryStream();
        using var cryptoStream = new CryptoStream(ms, cryptoTransform, CryptoStreamMode.Write);
        cryptoStream.Write(data, 0, data.Length);
        cryptoStream.FlushFinalBlock();
        return ms.ToArray();
    }
    private static Stream PerformCryptography(Stream data, ICryptoTransform cryptoTransform)
    {
        var ms = new MemoryStream();
        using var cryptoStream = new CryptoStream(ms, cryptoTransform, CryptoStreamMode.Write, true);
        data.CopyTo(cryptoStream);
        cryptoStream.FlushFinalBlock();
        return ms;
    }
}