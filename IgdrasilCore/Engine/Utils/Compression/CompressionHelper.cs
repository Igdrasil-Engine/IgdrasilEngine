using System.IO.Compression;
using LzhamWrapper;
using LzhamWrapper.Enums;
using LzhamWrapper.Parameters;
using CompressionLevel = System.IO.Compression.CompressionLevel;

namespace IgdrasilEngine.Engine.Utils.Compression
{
    /// <summary>
    /// Утилиты для сжатия и распаковки данных с поддержкой различных алгоритмов
    /// </summary>
    public static class CompressionHelper
    {
        /// <summary>
        /// Сжимает данные с помощью Deflate алгоритма
        /// </summary>
        /// <param name="data">Поток данных для сжатия</param>
        /// <param name="level">Уровень сжатия</param>
        /// <returns>Поток сжатых данных</returns>
        public static Stream DeflateCompress(Stream data, CompressionLevel level)
        {
            var output = new MemoryStream();
            using (var deflate = new DeflateStream(output, level, true))
                data.CopyTo(deflate);
            output.Seek(0, SeekOrigin.Begin);
            return output;
        }
        /// <summary>
        /// Сжимает данные с помощью Deflate алгоритма
        /// </summary>
        /// <param name="data">Массив байтов для сжатия</param>
        /// <param name="level">Уровень сжатия</param>
        /// <returns>Массив сжатых байтов</returns>
        public static byte[] DeflateCompress(byte[] data, CompressionLevel level)
        {
            var output = new MemoryStream();
            using (var deflate = new DeflateStream(output, level))
                deflate.Write(data, 0, data.Length);
            return output.ToArray();
        }
        /// <summary>
        /// Асинхронно сжимает данные с помощью Deflate алгоритма
        /// </summary>
        /// <param name="data">Поток данных для сжатия</param>
        /// <param name="level">Уровень сжатия</param>
        /// <returns>Поток сжатых данных</returns>
        public static async Task<Stream> DeflateCompressAsync(Stream data, CompressionLevel level)
        {
            var output = new MemoryStream();
            await using (var deflate = new DeflateStream(output, level, true))
                await data.CopyToAsync(deflate);
            output.Seek(0, SeekOrigin.Begin);
            return output;
        }
        /// <summary>
        /// Асинхронно сжимает данные с помощью Deflate алгоритма
        /// </summary>
        /// <param name="data">Массив байтов для сжатия</param>
        /// <param name="level">Уровень сжатия</param>
        /// <returns>Массив сжатых байтов</returns>
        public static async Task<byte[]> DeflateCompressAsync(byte[] data, CompressionLevel level)
        {
            var output = new MemoryStream();
            await using (var deflate = new DeflateStream(output, level))
                await deflate.WriteAsync(data);
            return output.ToArray();
        }
        /// <summary>
        /// Распаковывает данные с помощью Deflate алгоритма
        /// </summary>
        /// <param name="data">Поток сжатых данных</param>
        /// <returns>Поток распакованных данных</returns>
        public static Stream DeflateDecompress(Stream data)
        {
            var output = new MemoryStream();
            using (var deflate = new DeflateStream(data, CompressionMode.Decompress, true))
                deflate.CopyTo(output);
            output.Seek(0, SeekOrigin.Begin);
            return output;
        }
        /// <summary>
        /// Распаковывает данные с помощью Deflate алгоритма
        /// </summary>
        /// <param name="data">Массив сжатых байтов</param>
        /// <returns>Массив распакованных байтов</returns>
        public static byte[] DeflateDecompress(byte[] data)
        {
            var input = new MemoryStream(data);
            var output = new MemoryStream();
            using (var deflate = new DeflateStream(input, CompressionMode.Decompress))
                deflate.CopyTo(output);
        
            return output.ToArray();
        }
        /// <summary>
        /// Асинхронно распаковывает данные с помощью Deflate алгоритма
        /// </summary>
        /// <param name="data">Поток сжатых данных</param>
        /// <returns>Поток распакованных данных</returns>
        public static async Task<Stream> DeflateDecompressAsync(Stream data)
        {
            var output = new MemoryStream();
            await using (var deflate = new DeflateStream(data, CompressionMode.Decompress, true))
                await deflate.CopyToAsync(output);
            output.Seek(0, SeekOrigin.Begin);
            return output;
        }
        /// <summary>
        /// Асинхронно распаковывает данные с помощью Deflate алгоритма
        /// </summary>
        /// <param name="data">Массив сжатых байтов</param>
        /// <returns>Массив распакованных байтов</returns>
        public static async Task<byte[]> DeflateDecompressAsync(byte[] data)
        {
            var input = new MemoryStream(data);
            var output = new MemoryStream();
            await using (var deflate = new DeflateStream(input, CompressionMode.Decompress))
                await deflate.CopyToAsync(output);
        
            return output.ToArray();
        }
    
        /// <summary>
        /// Сжимает данные с помощью GZip алгоритма
        /// </summary>
        /// <param name="data">Поток данных для сжатия</param>
        /// <param name="level">Уровень сжатия</param>
        /// <returns>Поток сжатых данных</returns>
        public static Stream GZipCompress(Stream data, CompressionLevel level)
        {
            var output = new MemoryStream();
            using (var deflate = new GZipStream(output, level, true))
                data.CopyTo(deflate);
            output.Seek(0, SeekOrigin.Begin);
            return output;
        }
        /// <summary>
        /// Сжимает данные с помощью GZip алгоритма
        /// </summary>
        /// <param name="data">Массив байтов для сжатия</param>
        /// <param name="level">Уровень сжатия</param>
        /// <returns>Массив сжатых байтов</returns>
        public static byte[] GZipCompress(byte[] data, CompressionLevel level)
        {
            var output = new MemoryStream();
            using (var deflate = new GZipStream(output, level))
                deflate.Write(data, 0, data.Length);
            return output.ToArray();
        }
        /// <summary>
        /// Асинхронно сжимает данные с помощью GZip алгоритма
        /// </summary>
        /// <param name="data">Поток данных для сжатия</param>
        /// <param name="level">Уровень сжатия</param>
        /// <returns>Поток сжатых данных</returns>
        public static async Task<Stream> GZipCompressAsync(Stream data, CompressionLevel level)
        {
            var output = new MemoryStream();
            await using (var deflate = new GZipStream(output, level, true))
                await deflate.CopyToAsync(data);
            output.Seek(0, SeekOrigin.Begin);
            return output;
        }
        /// <summary>
        /// Асинхронно сжимает данные с помощью GZip алгоритма
        /// </summary>
        /// <param name="data">Массив байтов для сжатия</param>
        /// <param name="level">Уровень сжатия</param>
        /// <returns>Массив сжатых байтов</returns>
        public static async Task<byte[]> GZipCompressAsync(byte[] data, CompressionLevel level)
        {
            var output = new MemoryStream();
            await using (var deflate = new GZipStream(output, level))
                await deflate.WriteAsync(data);
            return output.ToArray();
        }
        /// <summary>
        /// Распаковывает данные с помощью GZip алгоритма
        /// </summary>
        /// <param name="data">Поток сжатых данных</param>
        /// <returns>Поток распакованных данных</returns>
        public static Stream GZipDecompress(Stream data)
        {
            var output = new MemoryStream();
            using (var deflate = new GZipStream(data, CompressionMode.Decompress, true))
                deflate.CopyTo(output);
            output.Seek(0, SeekOrigin.Begin);
            return output;
        }
        /// <summary>
        /// Распаковывает данные с помощью GZip алгоритма
        /// </summary>
        /// <param name="data">Массив сжатых байтов</param>
        /// <returns>Массив распакованных байтов</returns>
        public static byte[] GZipDecompress(byte[] data)
        {
            var input = new MemoryStream(data);
            var output = new MemoryStream();
            using (var deflate = new GZipStream(input, CompressionMode.Decompress))
                deflate.CopyTo(output);
        
            return output.ToArray();
        }
        /// <summary>
        /// Асинхронно распаковывает данные с помощью GZip алгоритма
        /// </summary>
        /// <param name="data">Массив сжатых байтов</param>
        /// <returns>Массив распакованных байтов</returns>
        public static async Task<byte[]> GZipDecompressAsync(byte[] data)
        {
            var input = new MemoryStream(data);
            var output = new MemoryStream();
            await using (var deflate = new GZipStream(input, CompressionMode.Decompress))
                await deflate.CopyToAsync(output);
        
            return output.ToArray();
        }
        /// <summary>
        /// Асинхронно распаковывает данные с помощью GZip алгоритма
        /// </summary>
        /// <param name="data">Поток сжатых данных</param>
        /// <returns>Поток распакованных данных</returns>
        public static async Task<Stream> GZipDecompressAsync(Stream data)
        {
            var output = new MemoryStream();
            await using (var deflate = new GZipStream(data, CompressionMode.Decompress, true))
                await deflate.CopyToAsync(output);
        
            output.Seek(0, SeekOrigin.Begin);
            return output;

        }

        /// <summary>
        /// Сжимает данные с помощью Brotli алгоритма
        /// </summary>
        /// <param name="data">Поток данных для сжатия</param>
        /// <param name="level">Уровень сжатия</param>
        /// <returns>Поток сжатых данных</returns>
        public static Stream BrotliCompress(Stream data, CompressionLevel level)
        {
            var output = new MemoryStream();
            using (var deflate = new BrotliStream(output, level, true))
                data.CopyTo(deflate);
            output.Seek(0, SeekOrigin.Begin);
            return output;
        }  
        /// <summary>
        /// Сжимает данные с помощью Brotli алгоритма
        /// </summary>
        /// <param name="data">Массив байтов для сжатия</param>
        /// <param name="level">Уровень сжатия</param>
        /// <returns>Массив сжатых байтов</returns>
        public static byte[] BrotliCompress(byte[] data, CompressionLevel level)
        {
            var output = new MemoryStream();
            using (var deflate = new BrotliStream(output, level))
                deflate.Write(data, 0, data.Length);
            return output.ToArray();
        }  
        /// <summary>
        /// Асинхронно сжимает данные с помощью Brotli алгоритма
        /// </summary>
        /// <param name="data">Поток данных для сжатия</param>
        /// <param name="level">Уровень сжатия</param>
        /// <returns>Поток сжатых данных</returns>
        public static async Task<Stream> BrotliCompressAsync(Stream data, CompressionLevel level)
        {
            var output = new MemoryStream();
            await using (var deflate = new BrotliStream(output, level, true))
                await data.CopyToAsync(deflate);
            output.Seek(0, SeekOrigin.Begin);
            return output;
        }
        /// <summary>
        /// Асинхронно сжимает данные с помощью Brotli алгоритма
        /// </summary>
        /// <param name="data">Массив байтов для сжатия</param>
        /// <param name="level">Уровень сжатия</param>
        /// <returns>Массив сжатых байтов</returns>
        public static async Task<byte[]> BrotliCompressAsync(byte[] data, CompressionLevel level)
        {
            var output = new MemoryStream();
            await using (var deflate = new BrotliStream(output, level))
                await deflate.WriteAsync(data);
            return output.ToArray();
        }
        /// <summary>
        /// Распаковывает данные с помощью Brotli алгоритма
        /// </summary>
        /// <param name="data">Поток сжатых данных</param>
        /// <returns>Поток распакованных данных</returns>
        public static Stream BrotliDecompress(Stream data)
        {
            var output = new MemoryStream();
            using (var deflate = new BrotliStream(data, CompressionMode.Decompress, true))
                deflate.CopyTo(output);
            output.Seek(0, SeekOrigin.Begin);
            return output;
        }
        /// <summary>
        /// Распаковывает данные с помощью Brotli алгоритма
        /// </summary>
        /// <param name="data">Массив сжатых байтов</param>
        /// <returns>Массив распакованных байтов</returns>
        public static byte[] BrotliDecompress(byte[] data)
        {
            var input = new MemoryStream(data);
            var output = new MemoryStream();
            using (var deflate = new BrotliStream(input, CompressionMode.Decompress))
                deflate.CopyTo(output);
        
            return output.ToArray();
        }
        /// <summary>
        /// Асинхронно распаковывает данные с помощью Brotli алгоритма
        /// </summary>
        /// <param name="data">Поток сжатых данных</param>
        /// <returns>Поток распакованных данных</returns>
        public static async Task<Stream> BrotliDecompressAsync(Stream data)
        {
            var output = new MemoryStream();
            await using (var deflate = new BrotliStream(data, CompressionMode.Decompress, true))
                await deflate.CopyToAsync(output);
            output.Seek(0, SeekOrigin.Begin);
            return output;
        }
        /// <summary>
        /// Асинхронно распаковывает данные с помощью Brotli алгоритма
        /// </summary>
        /// <param name="data">Массив сжатых байтов</param>
        /// <returns>Массив распакованных байтов</returns>
        public static async Task<byte[]> BrotliDecompressAsync(byte[] data)
        {
            var input = new MemoryStream(data);
            var output = new MemoryStream();
            await using (var deflate = new BrotliStream(input, CompressionMode.Decompress))
                await deflate.CopyToAsync(output);
        
            return output.ToArray();
        }
    
        /// <summary>
        /// Сжимает данные с помощью ZLib алгоритма
        /// </summary>
        /// <param name="data">Поток данных для сжатия</param>
        /// <param name="level">Уровень сжатия</param>
        /// <returns>Поток сжатых данных</returns>
        public static Stream ZLibCompress(Stream data, CompressionLevel level)
        {
            var output = new MemoryStream();
            using (var deflate = new ZLibStream(output, level, true))
                data.CopyTo(deflate);
            output.Seek(0, SeekOrigin.Begin);
            return output;
        }  
        /// <summary>
        /// Сжимает данные с помощью ZLib алгоритма
        /// </summary>
        /// <param name="data">Массив байтов для сжатия</param>
        /// <param name="level">Уровень сжатия</param>
        /// <returns>Массив сжатых байтов</returns>
        public static byte[] ZLibCompress(byte[] data, CompressionLevel level)
        {
            var output = new MemoryStream();
            using (var deflate = new ZLibStream(output, level))
                deflate.Write(data, 0, data.Length);
            return output.ToArray();
        }  
        /// <summary>
        /// Асинхронно сжимает данные с помощью ZLib алгоритма
        /// </summary>
        /// <param name="data">Поток данных для сжатия</param>
        /// <param name="level">Уровень сжатия</param>
        /// <returns>Поток сжатых данных</returns>
        public static async Task<Stream> ZLibCompressAsync(Stream data, CompressionLevel level)
        {
            var output = new MemoryStream();
            await using (var deflate = new ZLibStream(output, level, true))
                await data.CopyToAsync(deflate);
            output.Seek(0, SeekOrigin.Begin);
            return output;
        }
        /// <summary>
        /// Асинхронно сжимает данные с помощью ZLib алгоритма
        /// </summary>
        /// <param name="data">Массив байтов для сжатия</param>
        /// <param name="level">Уровень сжатия</param>
        /// <returns>Массив сжатых байтов</returns>
        public static async Task<byte[]> ZLibCompressAsync(byte[] data, CompressionLevel level)
        {
            var output = new MemoryStream();
            await using (var deflate = new ZLibStream(output, level))
                await deflate.WriteAsync(data);
            return output.ToArray();
        }
        /// <summary>
        /// Распаковывает данные с помощью ZLib алгоритма
        /// </summary>
        /// <param name="data">Поток сжатых данных</param>
        /// <returns>Поток распакованных данных</returns>
        public static Stream ZLibDecompress(Stream data)
        {
            var output = new MemoryStream();
            using (var deflate = new ZLibStream(data, CompressionMode.Decompress, true))
                deflate.CopyTo(output);
            output.Seek(0, SeekOrigin.Begin);
            return output;
        }
        /// <summary>
        /// Распаковывает данные с помощью ZLib алгоритма
        /// </summary>
        /// <param name="data">Массив сжатых байтов</param>
        /// <returns>Массив распакованных байтов</returns>
        public static byte[] ZLibDecompress(byte[] data)
        {
            var input = new MemoryStream(data);
            var output = new MemoryStream();
            using (var deflate = new ZLibStream(input, CompressionMode.Decompress))
                deflate.CopyTo(output);
        
            return output.ToArray();
        }
        /// <summary>
        /// Асинхронно распаковывает данные с помощью ZLib алгоритма
        /// </summary>
        /// <param name="data">Поток сжатых данных</param>
        /// <returns>Поток распакованных данных</returns>
        public static async Task<Stream> ZLibDecompressAsync(Stream data)
        {
            var output = new MemoryStream();
            await using (var deflate = new ZLibStream(data, CompressionMode.Decompress, true))
                await deflate.CopyToAsync(output);
            output.Seek(0, SeekOrigin.Begin);
            return output;
        }
        /// <summary>
        /// Асинхронно распаковывает данные с помощью ZLib алгоритма
        /// </summary>
        /// <param name="data">Массив сжатых байтов</param>
        /// <returns>Массив распакованных байтов</returns>
        public static async Task<byte[]> ZLibDecompressAsync(byte[] data)
        {
            var input = new MemoryStream(data);
            var output = new MemoryStream();
            await using (var deflate = new ZLibStream(input, CompressionMode.Decompress))
                await deflate.CopyToAsync(output);
        
            return output.ToArray();
        }
        /// <summary>
        /// Сжимает данные с помощью LZMA алгоритма
        /// </summary>
        /// <param name="data">Поток данных для сжатия</param>
        /// <param name="level">Уровень сжатия</param>
        /// <returns>Поток сжатых данных</returns>
        public static Stream LzmaCompress(Stream data, CompressionLevel level) => LzmaHelper.Compress(data, level);
        /// <summary>
        /// Сжимает данные с помощью LZMA алгоритма
        /// </summary>
        /// <param name="data">Массив байтов для сжатия</param>
        /// <param name="level">Уровень сжатия</param>
        /// <returns>Массив сжатых байтов</returns>
        public static byte[] LzmaCompress(byte[] data, CompressionLevel level) => LzmaHelper.Compress(data, level);
        /// <summary>
        /// Асинхронно сжимает данные с помощью LZMA алгоритма
        /// </summary>
        /// <param name="data">Поток данных для сжатия</param>
        /// <param name="level">Уровень сжатия</param>
        /// <returns>Поток сжатых данных</returns>
        public static async Task<Stream> LzmaCompressAsync(Stream data, CompressionLevel level) => 
            await Task.Run(() => LzmaCompress(data, level));
        /// <summary>
        /// Асинхронно сжимает данные с помощью LZMA алгоритма
        /// </summary>
        /// <param name="data">Массив байтов для сжатия</param>
        /// <param name="level">Уровень сжатия</param>
        /// <returns>Массив сжатых байтов</returns>
        public static async Task<byte[]> LzmaCompressAsync(byte[] data, CompressionLevel level) => 
            await Task.Run(() => LzmaCompress(data, level));
        /// <summary>
        /// Распаковывает данные с помощью LZMA алгоритма
        /// </summary>
        /// <param name="data">Поток сжатых данных</param>
        /// <returns>Поток распакованных данных</returns>
        public static Stream LzmaDecompress(Stream data) => LzmaHelper.Decompress(data);
        /// <summary>
        /// Распаковывает данные с помощью LZMA алгоритма
        /// </summary>
        /// <param name="data">Массив сжатых байтов</param>
        /// <returns>Массив распакованных байтов</returns>
        public static byte[] LzmaDecompress(byte[] data) => LzmaHelper.Decompress(data);
        /// <summary>
        /// Асинхронно распаковывает данные с помощью LZMA алгоритма
        /// </summary>
        /// <param name="data">Поток сжатых данных</param>
        /// <returns>Поток распакованных данных</returns>
        public static async Task<Stream> LzmaDecompressAsync(Stream data) => 
            await Task.Run(() => LzmaDecompress(data));
        /// <summary>
        /// Асинхронно распаковывает данные с помощью LZMA алгоритма
        /// </summary>
        /// <param name="data">Массив сжатых байтов</param>
        /// <returns>Массив распакованных байтов</returns>
        public static async Task<byte[]> LzmaDecompressAsync(byte[] data) => 
            await Task.Run(() => LzmaDecompress(data));
        /// <summary>
        /// Получает параметры сжатия LZHAM по уровню сжатия
        /// </summary>
        /// <param name="level">Уровень сжатия</param>
        /// <returns>Параметры сжатия</returns>
        /// <exception cref="ArgumentOutOfRangeException">Выбрано недопустимое значение уровня сжатия</exception>
        private static CompressionParameters GetCompressionParameters(CompressionLevel level) => new()
        {
            HelperThreads = 8,
            DictionarySize = 26,
            UpdateRate = TableUpdateRate.Default,
            Level = level switch
            {
                CompressionLevel.Optimal => LzhamWrapper.Enums.CompressionLevel.Default,
                CompressionLevel.Fastest => LzhamWrapper.Enums.CompressionLevel.Faster,
                CompressionLevel.NoCompression => LzhamWrapper.Enums.CompressionLevel.Fastest,
                CompressionLevel.SmallestSize => LzhamWrapper.Enums.CompressionLevel.Uber,
                _ => throw new ArgumentOutOfRangeException(nameof(level), level, null)
            },
        
        };
        /// <summary>
        /// Параметры распаковки LZHAM
        /// </summary>
        private static DecompressionParameters DecompressionParameters => new()
        {
            DictionarySize = 26,
            UpdateRate = TableUpdateRate.Default
        };
        /// <summary>
        /// Сжимает данные с помощью LZHAM алгоритма
        /// </summary>
        /// <param name="data">Поток данных для сжатия</param>
        /// <param name="level">Уровень сжатия</param>
        /// <returns>Поток сжатых данных</returns>
        public static Stream LzhamCompress(Stream data, CompressionLevel level)
        {
            var output = new MemoryStream();
            using (var deflate = new LzhamStream(output, GetCompressionParameters(level), true))
                data.CopyTo(deflate);
            output.Seek(0, SeekOrigin.Begin);
            return output;
        }  
        /// <summary>
        /// Сжимает данные с помощью LZHAM алгоритма
        /// </summary>
        /// <param name="data">Массив байтов для сжатия</param>
        /// <param name="level">Уровень сжатия</param>
        /// <returns>Массив сжатых байтов</returns>
        public static byte[] LzhamCompress(byte[] data, CompressionLevel level)
        {
            var output = new MemoryStream();
            using (var deflate = new LzhamStream(output, GetCompressionParameters(level)))
                deflate.Write(data, 0, data.Length);
            return output.ToArray();
        }  
        /// <summary>
        /// Асинхронно сжимает данные с помощью LZHAM алгоритма
        /// </summary>
        /// <param name="data">Поток данных для сжатия</param>
        /// <param name="level">Уровень сжатия</param>
        /// <returns>Поток сжатых данных</returns>
        public static async Task<Stream> LzhamCompressAsync(Stream data, CompressionLevel level)
        {
            var output = new MemoryStream();
            await using (var deflate = new LzhamStream(output, GetCompressionParameters(level), true))
                await data.CopyToAsync(deflate);
            output.Seek(0, SeekOrigin.Begin);
            return output;
        }
        /// <summary>
        /// Асинхронно сжимает данные с помощью LZHAM алгоритма
        /// </summary>
        /// <param name="data">Массив байтов для сжатия</param>
        /// <param name="level">Уровень сжатия</param>
        /// <returns>Массив сжатых байтов</returns>
        public static async Task<byte[]> LzhamCompressAsync(byte[] data, CompressionLevel level)
        {
            var output = new MemoryStream();
            await using (var deflate = new LzhamStream(output, GetCompressionParameters(level)))
                await deflate.WriteAsync(data);
            return output.ToArray();
        }
        /// <summary>
        /// Распаковывает данные с помощью LZHAM алгоритма
        /// </summary>
        /// <param name="data">Поток сжатых данных</param>
        /// <returns>Поток распакованных данных</returns>
        public static Stream LzhamDecompress(Stream data)
        {
            var output = new MemoryStream();
            using (var deflate = new LzhamStream(data, DecompressionParameters, true))
                deflate.CopyTo(output);
            output.Seek(0, SeekOrigin.Begin);
            return output;
        }
        /// <summary>
        /// Распаковывает данные с помощью LZHAM алгоритма
        /// </summary>
        /// <param name="data">Массив сжатых байтов</param>
        /// <returns>Массив распакованных байтов</returns>
        public static byte[] LzhamDecompress(byte[] data)
        {
            var input = new MemoryStream(data);
            var output = new MemoryStream();
            using (var deflate = new LzhamStream(input, DecompressionParameters))
                deflate.CopyTo(output);
        
            return output.ToArray();
        }
        /// <summary>
        /// Асинхронно распаковывает данные с помощью LZHAM алгоритма
        /// </summary>
        /// <param name="data">Поток сжатых данных</param>
        /// <returns>Поток распакованных данных</returns>
        public static async Task<Stream> LzhamDecompressAsync(Stream data)
        {
            var output = new MemoryStream();
            await using (var deflate = new LzhamStream(data, DecompressionParameters, true))
                await deflate.CopyToAsync(output);
            output.Seek(0, SeekOrigin.Begin);
            return output;
        }
        /// <summary>
        /// Асинхронно распаковывает данные с помощью LZHAM алгоритма
        /// </summary>
        /// <param name="data">Массив сжатых байтов</param>
        /// <returns>Массив распакованных байтов</returns>
        public static async Task<byte[]> LzhamDecompressAsync(byte[] data)
        {
            var input = new MemoryStream(data);
            var output = new MemoryStream();
            await using (var deflate = new LzhamStream(input, DecompressionParameters))
                await deflate.CopyToAsync(output);
        
            return output.ToArray();
        }
    
        /// <summary>
        /// Сжимает данные с помощью выбранного алгоритма сжатия
        /// </summary>
        /// <param name="data">Поток сжатых данных</param>
        /// <param name="level">Уровень сжатия</param>
        /// <param name="method">Метод сжатия</param>
        /// <returns>Поток сжатых данных</returns>
        /// <exception cref="ArgumentOutOfRangeException">Выбрасвается, если выбран неизвестный метод сжатия</exception>
        public static Stream Compress(Stream data, CompressionLevel level, CompressionMethod method = CompressionMethod.Deflate)
        {
            return method switch
            {
                CompressionMethod.Deflate => DeflateCompress(data, level),
                CompressionMethod.GZip => GZipCompress(data, level),
                CompressionMethod.Brotli => BrotliCompress(data, level),
                CompressionMethod.ZLib => ZLibCompress(data, level),
                CompressionMethod.LZMA => LzmaCompress(data, level),
                CompressionMethod.LZHAM => LzhamCompress(data, level),
                CompressionMethod.None => data,
                _ => throw new ArgumentOutOfRangeException(nameof(method), method, null)
            };
        }
        /// <summary>
        /// Сжимает данные с помощью выбранного алгоритма сжатия
        /// </summary>
        /// <param name="data">Массив сжатых байтов</param>
        /// <param name="level">Уровень сжатия</param>
        /// <param name="method">Метод сжатия</param>
        /// <returns>Массив сжатых байтов</returns>
        /// <exception cref="ArgumentOutOfRangeException">Выбрасвается, если выбран неизвестный метод сжатия</exception>
        public static byte[] Compress(byte[] data, CompressionLevel level, CompressionMethod method = CompressionMethod.Deflate)
        {
            return method switch
            {
                CompressionMethod.Deflate => DeflateCompress(data, level),
                CompressionMethod.GZip => GZipCompress(data, level),
                CompressionMethod.Brotli => BrotliCompress(data, level),
                CompressionMethod.ZLib => ZLibCompress(data, level),
                CompressionMethod.LZMA => LzmaCompress(data, level),
                CompressionMethod.LZHAM => LzhamCompress(data, level),
                CompressionMethod.None => data,
                _ => throw new ArgumentOutOfRangeException(nameof(method), method, null)
            };
        }
        /// <summary>
        /// Асинхронно сжимает данные с помощью выбранного алгоритма сжатия
        /// </summary>
        /// <param name="data">Поток сжатых данных</param>
        /// <param name="level">Уровень сжатия</param>
        /// <param name="method">Метод сжатия</param>
        /// <returns>Поток сжатых данных</returns>
        /// <exception cref="ArgumentOutOfRangeException">Выбрасвается, если выбран неизвестный метод сжатия</exception>
        public static async Task<Stream> CompressAsync(Stream data, CompressionLevel level, CompressionMethod method = CompressionMethod.Deflate)
        {
            return method switch
            {
                CompressionMethod.Deflate => await DeflateCompressAsync(data, level),
                CompressionMethod.GZip => await GZipCompressAsync(data, level),
                CompressionMethod.Brotli => await BrotliCompressAsync(data, level),
                CompressionMethod.ZLib => await ZLibCompressAsync(data, level),
                CompressionMethod.LZMA => await LzmaCompressAsync(data, level),
                CompressionMethod.LZHAM => await LzhamCompressAsync(data, level),
                CompressionMethod.None => data,
                _ => throw new ArgumentOutOfRangeException(nameof(method), method, null)
            };
        }
        /// <summary>
        /// Асинхронно сжимает данные с помощью выбранного алгоритма сжатия
        /// </summary>
        /// <param name="data">Массив сжатых байтов</param>
        /// <param name="level">Уровень сжатия</param>
        /// <param name="method">Метод сжатия</param>
        /// <returns>Массив сжатых байтов</returns>
        /// <exception cref="ArgumentOutOfRangeException">Выбрасвается, если выбран неизвестный метод сжатия</exception>
        public static async Task<byte[]> CompressAsync(byte[] data, CompressionLevel level, CompressionMethod method = CompressionMethod.Deflate)
        {
            return method switch
            {
                CompressionMethod.Deflate => await DeflateCompressAsync(data, level),
                CompressionMethod.GZip => await GZipCompressAsync(data, level),
                CompressionMethod.Brotli => await BrotliCompressAsync(data, level),
                CompressionMethod.ZLib => await ZLibCompressAsync(data, level),
                CompressionMethod.LZMA => await LzmaCompressAsync(data, level),
                CompressionMethod.LZHAM => await LzhamCompressAsync(data, level),
                CompressionMethod.None => data,
                _ => throw new ArgumentOutOfRangeException(nameof(method), method, null)
            };
        }
        /// <summary>
        /// Распаковывает данные с помощью выбранного алгоритма сжатия
        /// </summary>
        /// <param name="data">Поток сжатых данных</param>
        /// <param name="method">Метод сжатия</param>
        /// <returns>Поток распакованных данных</returns>
        /// <exception cref="ArgumentOutOfRangeException">Выбрасвается, если выбран неизвестный метод сжатия</exception>
        public static Stream Decompress(Stream data, CompressionMethod method = CompressionMethod.Deflate)
        {
            return method switch
            {
                CompressionMethod.Deflate => DeflateDecompress(data),
                CompressionMethod.GZip => GZipDecompress(data),
                CompressionMethod.Brotli => BrotliDecompress(data),
                CompressionMethod.ZLib => ZLibDecompress(data),
                CompressionMethod.LZMA => LzmaDecompress(data),
                CompressionMethod.LZHAM => LzhamDecompress(data),
                CompressionMethod.None => data,
                _ => throw new ArgumentOutOfRangeException(nameof(method), method, null)
            };
        }
        /// <summary>
        /// Распаковывает данные с помощью выбранного алгоритма сжатия
        /// </summary>
        /// <param name="data">Массив сжатых байтов</param>
        /// <param name="method">Метод сжатия</param>
        /// <returns>Массив распакованных байтов</returns>
        /// <exception cref="ArgumentOutOfRangeException">Выбрасвается, если выбран неизвестный метод сжатия</exception>
        public static byte[] Decompress(byte[] data, CompressionMethod method = CompressionMethod.Deflate)
        {
            return method switch
            {
                CompressionMethod.Deflate => DeflateDecompress(data),
                CompressionMethod.GZip => GZipDecompress(data),
                CompressionMethod.Brotli => BrotliDecompress(data),
                CompressionMethod.ZLib => ZLibDecompress(data),
                CompressionMethod.LZMA => LzmaDecompress(data),
                CompressionMethod.LZHAM => LzhamDecompress(data),
                CompressionMethod.None => data,
                _ => throw new ArgumentOutOfRangeException(nameof(method), method, null)
            };
        }
        /// <summary>
        /// Асинхронно распаковывает данные с помощью выбранного алгоритма сжатия
        /// </summary>
        /// <param name="data">Поток сжатых данных</param>
        /// <param name="method">Метод сжатия</param>
        /// <returns>Поток распакованных данных</returns>
        /// <exception cref="ArgumentOutOfRangeException">Выбрасвается, если выбран неизвестный метод сжатия</exception>
        public static async Task<Stream> DecompressAsync(Stream data, CompressionMethod method = CompressionMethod.Deflate)
        {
            return method switch
            {
                CompressionMethod.Deflate => await DeflateDecompressAsync(data),
                CompressionMethod.GZip => await GZipDecompressAsync(data),
                CompressionMethod.Brotli => await BrotliDecompressAsync(data),
                CompressionMethod.ZLib => await ZLibDecompressAsync(data),
                CompressionMethod.LZMA => await LzmaDecompressAsync(data),
                CompressionMethod.LZHAM => await LzhamDecompressAsync(data),
                CompressionMethod.None => data,
                _ => throw new ArgumentOutOfRangeException(nameof(method), method, null)
            };
        }
        /// <summary>
        /// Асинхронно распаковывает данные с помощью выбранного алгоритма сжатия
        /// </summary>
        /// <param name="data">Массив сжатых байтов</param>
        /// <param name="method">Метод сжатия</param>
        /// <returns>Массив распакованных байтов</returns>
        /// <exception cref="ArgumentOutOfRangeException">Выбрасвается, если выбран неизвестный метод сжатия</exception>
        public static async Task<byte[]> DecompressAsync(byte[] data, CompressionMethod method = CompressionMethod.Deflate)
        {
            return method switch
            {
                CompressionMethod.Deflate => await DeflateDecompressAsync(data),
                CompressionMethod.GZip => await GZipDecompressAsync(data),
                CompressionMethod.Brotli => await BrotliDecompressAsync(data),
                CompressionMethod.ZLib => await ZLibDecompressAsync(data),
                CompressionMethod.LZMA => await LzmaDecompressAsync(data),
                CompressionMethod.LZHAM => await LzhamDecompressAsync(data),
                CompressionMethod.None => data,
                _ => throw new ArgumentOutOfRangeException(nameof(method), method, null)
            };
        }
    }
}