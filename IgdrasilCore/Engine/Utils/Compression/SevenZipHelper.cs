// 7Zip helper code by Peter Bromberg
// Original version: http://www.eggheadcafe.com/tutorials/aspnet/064b41e4-60bc-4d35-9136-368603bcc27a/7zip-lzma-inmemory-com.aspx


using System.IO.Compression;
using SevenZip;
using SevenZip.Compression.LZMA;

namespace IgdrasilEngine.Engine.Utils.Compression
{
	public static class SevenZipHelper
	{
		private const int PosStateBits = 2;
		
		private const int LitContextBits = 3; // 3 for normal files | 0 for 32-bit data
		
		private const int LitPosBits = 0; // 0 for normal files | 2 for 32-bit data
		
		private const int Algorithm = 2;

		private const bool Eos = false;


		private static readonly CoderPropID[] PropIDs = [
			CoderPropID.DictionarySize,
			CoderPropID.PosStateBits,
			CoderPropID.LitContextBits,
			CoderPropID.LitPosBits,
			CoderPropID.Algorithm,
			CoderPropID.NumFastBytes,
			CoderPropID.MatchFinder,
			CoderPropID.EndMarker
		];


		public static Stream Compress(Stream inStream)
		{
			var outStream = new MemoryStream();
			var encoder = new Encoder();
			encoder.SetCoderProperties(PropIDs, [
				1 << 23,
				PosStateBits,
				LitContextBits,
				LitPosBits,
				Algorithm,
				128,
				"bt4",
				Eos
			]);
			encoder.WriteCoderProperties(outStream);
			var fileSize = inStream.Length;
			for (var i = 0; i < 8; i++)
				outStream.WriteByte((byte)(fileSize >> (8 * i)));
			encoder.Code(inStream, outStream, -1, -1, null);
			outStream.Seek(0, SeekOrigin.Begin);
			return outStream;
		}
		public static byte[] Compress(byte[] inputBytes)
		{
			using var inStream = new MemoryStream(inputBytes);
			using var outStream = new MemoryStream();
			var encoder = new Encoder();
			encoder.SetCoderProperties(PropIDs, [
				1 << 23,
				PosStateBits,
				LitContextBits,
				LitPosBits,
				Algorithm,
				128,
				"bt4",
				Eos
			]);
			encoder.WriteCoderProperties(outStream);
			var fileSize = inStream.Length;
			for (var i = 0; i < 8; i++)
				outStream.WriteByte((byte)(fileSize >> (8 * i)));
			encoder.Code(inStream, outStream, -1, -1, null);
			return outStream.ToArray();
		}
		
		public static Stream Compress(Stream inStream, CompressionLevel level)
		{
			var outStream = new MemoryStream();
			var encoder = new Encoder();
			encoder.SetCoderProperties(PropIDs, [
				level switch
				{
					CompressionLevel.NoCompression => 1 << 5,
					CompressionLevel.Fastest => 1 << 11,
					CompressionLevel.Optimal => 1 << 19,
					CompressionLevel.SmallestSize => 1 << 29,
					_ => throw new ArgumentOutOfRangeException(nameof(level), level, null)
				},
				PosStateBits,
				LitContextBits,
				LitPosBits,
				Algorithm,
				level switch
				{ 
					CompressionLevel.NoCompression => 16,
					CompressionLevel.Fastest => 64, 
					CompressionLevel.Optimal => 128, 
					CompressionLevel.SmallestSize => 273, 
					_ => throw new ArgumentOutOfRangeException(nameof(level), level, null)
				},
				"bt4",
				Eos
			]);
			encoder.WriteCoderProperties(outStream);
			var fileSize = inStream.Length;
			for (var i = 0; i < 8; i++)
				outStream.WriteByte((byte)(fileSize >> (8 * i)));
			encoder.Code(inStream, outStream, -1, -1, null);
			return outStream;
		}
		public static byte[] Compress(byte[] inputBytes, CompressionLevel level)
		{
			using var inStream = new MemoryStream(inputBytes);
			using var outStream = new MemoryStream();
			var encoder = new Encoder();
			encoder.SetCoderProperties(PropIDs, [
				level switch
				{
					CompressionLevel.NoCompression => 1 << 5,
					CompressionLevel.Fastest => 1 << 11,
					CompressionLevel.Optimal => 1 << 19,
					CompressionLevel.SmallestSize => 1 << 29,
					_ => throw new ArgumentOutOfRangeException(nameof(level), level, null)
				},
				PosStateBits,
				LitContextBits,
				LitPosBits,
				Algorithm,
				level switch
				{ 
					CompressionLevel.NoCompression => 16,
					CompressionLevel.Fastest => 64, 
					CompressionLevel.Optimal => 128, 
					CompressionLevel.SmallestSize => 273, 
					_ => throw new ArgumentOutOfRangeException(nameof(level), level, null)
				},
				"bt4",
				Eos
			]);
			encoder.WriteCoderProperties(outStream);
			var fileSize = inStream.Length;
			for (var i = 0; i < 8; i++)
				outStream.WriteByte((byte)(fileSize >> (8 * i)));
			encoder.Code(inStream, outStream, -1, -1, null);
			return outStream.ToArray();
		}

		public static Stream Decompress(Stream inStream)
		{
			var decoder = new Decoder();

			inStream.Seek(0, 0);
			var outStream = new MemoryStream();
			
			var properties2 = new byte[5];
			if (inStream.Read(properties2, 0, 5) != 5)
				throw new Exception("input .lzma is too short");
			long outSize = 0;
			for (var i = 0; i < 8; i++)
			{
				var v = inStream.ReadByte();
				if (v < 0)
					throw new Exception("Can't Read 1");
				outSize |= (long)(byte)v << (8 * i);
			}

			decoder.SetDecoderProperties(properties2);

			var compressedSize = inStream.Length - inStream.Position;
			decoder.Code(inStream, outStream, compressedSize, outSize, null);

			return outStream;
		}
		public static byte[] Decompress(byte[] inputBytes)
		{
			using var newInStream = new MemoryStream(inputBytes);
			var decoder = new Decoder();

			newInStream.Seek(0, 0);
			using var newOutStream = new MemoryStream();
			
			var properties2 = new byte[5];
			if (newInStream.Read(properties2, 0, 5) != 5)
				throw new Exception("input .lzma is too short");
			long outSize = 0;
			for (var i = 0; i < 8; i++)
			{
				var v = newInStream.ReadByte();
				if (v < 0)
					throw new Exception("Can't Read 1");
				outSize |= (long)(byte)v << (8 * i);
			}

			decoder.SetDecoderProperties(properties2);

			var compressedSize = newInStream.Length - newInStream.Position;
			decoder.Code(newInStream, newOutStream, compressedSize, outSize, null);

			return newOutStream.ToArray();
		}
	}
}
