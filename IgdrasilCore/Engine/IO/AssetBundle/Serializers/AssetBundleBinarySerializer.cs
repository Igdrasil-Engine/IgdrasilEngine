using IgdrasilEngine.Engine.IO.AssetBundle.References;

namespace IgdrasilEngine.Engine.IO.AssetBundle.Serializers
{
    /// <summary>
    /// Бинарный сериализатор для AssetBundle
    /// </summary>
    public class AssetBundleBinarySerializer : IAssetBundleSerializer
    {
        /// <summary>
        /// Сериализует контейнер AssetBundle в массив байт
        /// </summary>
        /// <param name="container">Контейнер AssetBundle для сериализации</param>
        /// <returns>Массив байт, представляющий сериализованный контейнер</returns>
        public virtual byte[] Serialize(AssetBundle container)
        {
            using var stream = new MemoryStream();
            using (var writer = new BinaryWriter(stream))
            {
                writer.Write(container.Types.Count);
                foreach (var type in container.Types)
                {
                    writer.Write(type.Key);
                    writer.Write(type.Value.AssemblyQualifiedName ?? type.Value.FullName ?? type.Value.Name);
                }
            
                writer.Write(container.Length);
                foreach (var guid in container.Guids)
                {
                    var block = container[guid];
                    writer.Write(block.GUID.ToString());
                    writer.Write(block.Type);
                    writer.Write(block.References.Count);
                    foreach (var (key, value) in block.References)
                    {
                        writer.Write(key);
                        SerializeReference(value, writer);
                    }
                }
                writer.Flush();
                writer.Close();
            }
            return stream.ToArray();
        }
        /// <summary>
        /// Сериализует ссылку IReference в бинарный формат
        /// </summary>
        /// <param name="value">Ссылка IReference для сериализации</param>
        /// <param name="writer">BinaryWriter для записи данных</param>
        /// <exception cref="IndexOutOfRangeException">Исключение возникает, если тип ссылки не поддерживается</exception>
        private static void SerializeReference(IReference value, BinaryWriter writer)
        {
            switch (value)
            {
                case LinkReference reference:
                    writer.Write(1);
                    writer.Write(reference.GUID.ToString());
                    break;
                case NullReference:
                    writer.Write(2);
                    break;
                case RealNumberReference reference:
                    writer.Write(3);
                    writer.Write(reference.Value);
                    break;
                case SignedNumberReference reference:
                    writer.Write(4);
                    writer.Write(reference.Value);
                    break;
                case StringReference reference:
                    writer.Write(5);
                    writer.Write(reference.Value);
                    break;
                case UnsignedNumberReference reference:
                    writer.Write(6);
                    writer.Write(reference.Value);
                    break;
                case ArrayReference reference:
                    writer.Write(7);
                    writer.Write(reference.References.Count);
                    foreach (var subReference in reference.References)
                        SerializeReference(subReference, writer);
                    break;
                default:
                    throw new IndexOutOfRangeException("Reference type is not supported!");
            }
        }
        /// <summary>
        /// Десериализует массив байт в контейнер AssetBundle
        /// </summary>
        /// <param name="data">Массив байт для десериализации</param>
        /// <returns>Десериализованный контейнер AssetBundle</returns>
        /// <exception cref="InvalidOperationException">Исключение возникает, если тип не может быть найден или создан</exception>
        public virtual AssetBundle? Deserialize(byte[] data)
        {
            using var stream = new MemoryStream(data);
            using var reader = new BinaryReader(stream);
            var container = new AssetBundle();
        
            var typeCount = reader.ReadInt32();
            for (var i = 0; i < typeCount; i++)
            {
                var key = reader.ReadString();
                var encodedType = reader.ReadString();
                try
                {
                    // Old style format
                    container.Types.Add(key, Type.GetType(System.Text.Encoding.UTF8.GetString(
                        Convert.FromBase64String(encodedType))) ?? throw new InvalidOperationException());
                }
                catch
                {
                    container.Types.Add(key, Type.GetType(encodedType) ?? throw new InvalidOperationException());
                }
            }

            var blockCount = reader.ReadInt32();
            for (var i = 0; i < blockCount; i++)
            {
                var block = new BundleDataBlock(Guid.Parse(reader.ReadString()), reader.ReadString());
                var refCount = reader.ReadInt32();
                for (var j = 0; j < refCount; j++)
                {
                    var key = reader.ReadString();
                    var reference = DeserializeReference(reader);
                    block.References.Add(key, reference);
                }
                container.Add(block);
            }
            return container;
        }
        /// <summary>
        /// Десериализует ссылку IReference из бинарного формата
        /// </summary>
        /// <param name="reader">BinaryReader для чтения данных</param>
        /// <returns>Десериализованная ссылка IReference</returns>
        /// <exception cref="IndexOutOfRangeException">Исключение возникает, если тип ссылки не поддерживается</exception>
        private static IReference DeserializeReference(BinaryReader reader)
        {
            var refType = reader.ReadInt32();
            return refType switch
            {
                1 => new LinkReference(Guid.Parse(reader.ReadString())),
                2 => new NullReference(),
                3 => new RealNumberReference(reader.ReadDouble()),
                4 => new SignedNumberReference(reader.ReadInt64()),
                5 => new StringReference(reader.ReadString()),
                6 => new UnsignedNumberReference(reader.ReadUInt64()),
                7 => DeserializeArrayReference(reader),
                _ => throw new IndexOutOfRangeException("Reference type is not supported!")
            };
        }
        /// <summary>
        /// Десериализует ArrayReference из бинарного формата
        /// </summary>
        /// <param name="reader">BinaryReader для чтения данных</param>
        /// <returns>Десериализованный ArrayReference</returns>
        private static ArrayReference DeserializeArrayReference(BinaryReader reader)
        {
            var reference = new ArrayReference();
            var count = reader.ReadInt32();
            for (var i = 0; i < count; i++)
                reference.References.Add(DeserializeReference(reader));
            return reference;
        }
    }
}