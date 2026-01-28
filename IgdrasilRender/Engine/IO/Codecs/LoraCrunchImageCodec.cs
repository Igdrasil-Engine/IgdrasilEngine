// TODO: Fix and enable LoraCrunchImageCodec
// using System.IO.Compression;
// using IgdrasilEngine.Engine.Graphics.Structures;
// using IgdrasilEngine.Engine.Runtime.GPU;
// using IgdrasilEngine.Engine.Utils.Compression;
// using IgdrasilLogging.Engine.Logging;
// using Silk.NET.OpenCL;
// using static System.Text.Encoding;
// using Random = IgdrasilEngine.Engine.Utils.Random;

// namespace IgdrasilEngine.Engine.IO.Codecs;

// public static class LoraCrunchImageCodec
// {
//     private static readonly Kernel ToYuvaKernel;
//     private static readonly Kernel FromYuvaKernel;
//     private static readonly Kernel MatMulKernel;
//     private static readonly Kernel SubtractKernel;
//     private static readonly Kernel CorrectionKernel;

//     static LoraCrunchImageCodec()
//     {
//         using var stream = typeof(LoraCrunchImageCodec).Assembly.GetManifestResourceStream(
//             "IgdrasilEngine.Engine.IO.Codecs.CL.lora.cl"
//         );
//         using var reader = new StreamReader(stream);
//         var program = new Program(reader.ReadToEnd());
//         ToYuvaKernel = program.CreateKernel("toYUVA");
//         FromYuvaKernel = program.CreateKernel("fromYUVA");
//         MatMulKernel = program.CreateKernel("matmul_clamped");
//         SubtractKernel = program.CreateKernel("subtract");
//         CorrectionKernel = program.CreateKernel("compute_correction");
        
//     }
    
//     public const string FormatName = "lrc";
//     private static readonly byte[] Verifier = UTF8.GetBytes(FormatName);
    
//     public static ILogger? Logger = Igdrasil.Logger;
    
//     public static byte[] Encode(RawImage[] images, Random random,
//         uint loraDimension = 8, uint maxIterations = 10000,
//         float trainingSpeed = 0.01f, 
//         ushort loraBits = 16,
//         CompressionMethod compressionMethod = CompressionMethod.Deflate)
//     {
//         var height = images[0].Height;
//         var width = images[0].Width;
//         if (images.Any(image => image.Height != height || image.Width != width))
//             throw new ArgumentException("All images must have the same dimensions!");
        
//         var stream = new MemoryStream();
//         using var writer = new BinaryWriter(stream);
//         writer.Write(Verifier);
//         writer.Write(loraBits);
//         writer.Write(loraDimension);
//         writer.Write(images.Length);
//         writer.Write(width);
//         writer.Write(height);
        
//         var enc = new float[height * 2 * loraDimension];
//         var dec = new float[width * 2 * loraDimension];
//         if ((enc.Length + dec.Length) * loraBits > images[0].Data.Length * images.Length * 8)
//             Logger?.Warning("Compressed data larger than image data! Change parameters!");
        
//         for (var i = 0; i < enc.Length; i++) enc[i] = random.NextFloat() * 2 - 1;
//         for (var i = 0; i < dec.Length; i++) dec[i] = random.NextFloat() * 2 - 1;
        
//         var imageObjs = new MemoryObject<float>[images.Length];
//         for (var i = 0; i < images.Length; i++)
//         {
//             using var computeImage = new ComputeImage<byte>(images[i].Data, MemFlags.ReadOnly,
//                 new ImageFormat(
//                     ChannelOrder.Rgba,
//                     ChannelType.UnsignedInt8
//                 ),
//                 new ImageDesc(
//                     MemObjectType.Image2D,
//                     images[i].Width,
//                     images[i].Height,
//                     0,
//                     1
//                 )
//             );
//             imageObjs[i] = new MemoryObject<float>(images[i].Width * images[i].Height * 4, MemFlags.ReadWrite);
            
//             ToYuvaKernel.SetArgument(0, computeImage);
//             ToYuvaKernel.SetArgument(1, imageObjs[i]);
//             ToYuvaKernel.Run([images[i].Width, images[i].Height], [1, 1]);
//         }
        
//         using var dataObj = new MemoryObject<float>(width * height * 4, MemFlags.ReadWrite);
//         using var encObj = new MemoryObject<float>(enc, MemFlags.ReadWrite);
//         using var decObj = new MemoryObject<float>(dec, MemFlags.ReadWrite);
//         for (var i = 0; i < maxIterations; i++) {
//             MatMulKernel.SetArgument(0, decObj);
//             MatMulKernel.SetArgument(1, encObj);
//             MatMulKernel.SetArgument(2, dataObj);
//             MatMulKernel.SetArgument(3, loraDimension);
//             MatMulKernel.SetArgument(4, 0.0f);
//             MatMulKernel.SetArgument(5, 1.0f);
//             MatMulKernel.SetArgument(6, i % images.Length);
//             MatMulKernel.SetArgument(7, images.Length);
//             MatMulKernel.Run([width * 2, height * 2], [1, 1]);

//             SubtractKernel.SetArgument(0, imageObjs[i % images.Length]);
//             SubtractKernel.SetArgument(1, dataObj);
//             SubtractKernel.SetArgument(2, dataObj);
//             SubtractKernel.Run([width * height * 4], [1]);


//             CorrectionKernel.SetArgument(0, decObj);
//             CorrectionKernel.SetArgument(1, encObj);
//             CorrectionKernel.SetArgument(2, dataObj);
//             CorrectionKernel.SetArgument(3, trainingSpeed);
//             CorrectionKernel.SetArgument(4, i % images.Length);
//             CorrectionKernel.SetArgument(5, images.Length);
//             CorrectionKernel.Run([width * 2, height * 2, loraDimension], [1, 1, 1]);
//         }

//         var data = new float[width * height * 4];
//         dataObj.Read(0, data);
//         var error = data.Sum(MathF.Abs) / data.Length;
//         Logger?.Info($"Error: {error}");
        
//         long max = (1 << loraBits) - 1;
//         var buff = 0L; 
//         var pos = 0;
//         encObj.Read(0, enc);
//         foreach (var f in enc)
//             WriteDataWithShift(writer, (long)Clamp(max * (f + 1) * 0.5f, 0, max), loraBits, ref buff, ref pos);
//         decObj.Read(0, dec);
//         foreach (var f in dec)
//             WriteDataWithShift(writer, (long)Clamp(max * (f + 1) * 0.5f, 0, max), loraBits, ref buff, ref pos);
       
//         return CompressionHelper.Compress(stream.ToArray(), CompressionLevel.Optimal, compressionMethod);
//     }

//     private static float Clamp(float value, float min, float max) => value < min ? min : value > max ? max : value;
//     public static RawImage Decode(byte[] imageData, int index, CompressionMethod compressionMethod =CompressionMethod.Deflate)
//     {
//         using var stream = new MemoryStream(CompressionHelper.Decompress(imageData, compressionMethod));
//         using var reader = new BinaryReader(stream);
//         if (Verifier.Any(v => reader.ReadByte() != v))
//             throw new FormatException("Codec signature mismatch!");
//         var loraBits = reader.ReadUInt16();
//         var loraDimension = reader.ReadUInt32();
//         var size = reader.ReadInt32();
//         var width = reader.ReadUInt32();
//         var height = reader.ReadUInt32();
//         var enc = new float[height * 2 * loraDimension];
//         var dec = new float[width * 2 * loraDimension];
        
//         long max = (1 << loraBits) - 1;
//         var buff = 0L; 
//         var pos = 0;
//         for (var i = 0; i < enc.Length; i++)
//             enc[i] = (float) ReadDataOfSize(reader, loraBits, ref buff, ref pos) * 2 / max - 1;
//         for (var i = 0; i < dec.Length; i++)
//             dec[i] = (float) ReadDataOfSize(reader, loraBits, ref buff, ref pos) * 2 / max - 1;
        
//         using var computeImage = new ComputeImage<byte>(MemFlags.WriteOnly,
//             new ImageFormat(
//                 ChannelOrder.Rgba,
//                 ChannelType.UnsignedInt8
//             ),
//             new ImageDesc(
//                 MemObjectType.Image2D,
//                 width,
//                 height,
//                 0,
//                 1
//             )
//         );
//         using var imageObj = new MemoryObject<float>(width * height * 4, MemFlags.ReadWrite);
//         using var encObj = new MemoryObject<float>(enc, MemFlags.ReadOnly);
//         using var decObj = new MemoryObject<float>(dec, MemFlags.ReadOnly);
        
       
//         MatMulKernel.SetArgument(0, decObj);
//         MatMulKernel.SetArgument(1, encObj);
//         MatMulKernel.SetArgument(2, imageObj);
//         MatMulKernel.SetArgument(3, loraDimension);
//         MatMulKernel.SetArgument(4, 0.0f);
//         MatMulKernel.SetArgument(5, 1.0f);
//         MatMulKernel.SetArgument(6, index % size);
//         MatMulKernel.SetArgument(7, size);
//         MatMulKernel.Run([width * 2, height * 2], [1, 1]);
        
        
//         FromYuvaKernel.SetArgument(0, imageObj);
//         FromYuvaKernel.SetArgument(1, computeImage);
//         FromYuvaKernel.Run([width, height], [1, 1]);
        
//         var data = new byte[width * height * 4];
//         computeImage.Read(data, [0, 0, 0], [width, height, 1], width * 4, 0);
//         return new RawImage(width, height, data);
//     }
    
    
//     private static void WriteDataWithShift(BinaryWriter stream, 
//         long value, int shift, ref long buff, ref int pos)
//     {
//         buff |= value << pos;
//         pos += shift;
//         while (pos >= 8)
//         {
//             stream.Write((byte)(buff & 0b1111_1111));
//             buff >>>= 8;
//             pos -= 8;
//         }
//     }
//     private static long ReadDataOfSize(BinaryReader stream,
//         int size, ref long buff, ref int pos)
//     {
//         while (pos < size)
//         {
//             buff |= (uint)(stream.ReadByte() << pos);
//             pos += 8;
//         }
//         var value = buff & ((1 << size) - 1);
//         buff >>>= size;
//         pos -= size;
//         return value;
//     }
// }