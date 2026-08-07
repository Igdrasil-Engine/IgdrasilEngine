namespace IgdrasilEngine.Engine.Utils.Compression
{
    /// <summary>
    /// Методы сжатия данных
    /// </summary>
    public enum CompressionMethod
    {
        None = 0,
        Deflate,
        GZip,
        Brotli,
        ZLib,
        LZMA,
        LZHAM
    }
}