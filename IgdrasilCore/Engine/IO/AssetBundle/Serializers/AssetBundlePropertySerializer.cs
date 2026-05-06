using System.Globalization;
using IgdrasilEngine.Engine.IO.AssetBundle.References;

namespace IgdrasilEngine.Engine.IO.AssetBundle.Serializers
{
    /// <summary>
    /// Сериализатор AssetBundle в формат свойств (key=value)
    /// </summary>
    public class AssetBundlePropertySerializer : IAssetBundleSerializer
    {
        /// <summary>
        /// Инициализирует сериализатор AssetBundle в формат свойств (key=value)
        /// </summary>
        public AssetBundlePropertySerializer() {}

        /// <summary>
        /// Сериализует AssetBundle в массив байт в формате свойств (key=value)
        /// </summary>
        /// <param name="container">Контейнер AssetBundle для сериализации</param>
        /// <returns>Массив байт, представляющий сериализованный контейнер в формате свойств (key=value)</returns>
        public byte[] Serialize(AssetBundle container)
        {
            using var stream = new MemoryStream();
            using (var writer = new StreamWriter(stream))
            {
                foreach (var (key, value) in container.Types)
                    writer.WriteLine($"types.{key}={value.AssemblyQualifiedName ?? value.FullName ?? value.Name}");
            
                foreach (var guid in container.Guids)
                {
                    var block = container[guid];
                    writer.WriteLine($"blocks.{guid}.type={block.Type}");
                    foreach (var (key, value) in block.References)
                        SerializeReference($"blocks.{guid}.references.{key}", value, writer);
                }

                writer.Flush();
                writer.Close();
            }
            return stream.ToArray();
        }
        /// <summary>
        /// Сериализует ссылку IReference в поток в формате свойств (key=value)
        /// </summary>
        /// <param name="path">Путь к свойству</param>
        /// <param name="value">Значение ссылки IReference</param>
        /// <param name="writer">Писатель потока для записи</param>
        /// <exception cref="IndexOutOfRangeException">Выбрасывается, если тип ссылки не поддерживается</exception>
        private static void SerializeReference(string path, IReference value, StreamWriter writer)
        {
            switch (value)
            {
                case LinkReference reference:
                    writer.Write(path);
                    writer.Write(".type=");
                    writer.WriteLine("Link");
                            
                    writer.Write(path);
                    writer.Write(".value=");
                    writer.WriteLine(reference.GUID.ToString());
                    break;
                case NullReference:
                    writer.Write(path);
                    writer.Write(".type=");
                    writer.WriteLine("Null");
                    break;
                case RealNumberReference reference:
                    writer.Write(path);
                    writer.Write(".type=");
                    writer.WriteLine("RealNumber");
                            
                    writer.Write(path);
                    writer.Write(".value=");
                    writer.WriteLine(reference.Value.ToString(CultureInfo.InvariantCulture));
                    break;
                case SignedNumberReference reference:
                    writer.Write(path);
                    writer.Write(".type=");
                    writer.WriteLine("SignedNumber");
                            
                    writer.Write(path);
                    writer.Write(".value=");
                    writer.WriteLine(reference.Value.ToString(CultureInfo.InvariantCulture));
                    break;
                case StringReference reference:
                    writer.Write(path);
                    writer.Write(".type=");
                    writer.WriteLine("String");
                            
                    writer.Write(path);
                    writer.Write(".value=");
                    writer.WriteLine(reference.Value);
                    break;
                case UnsignedNumberReference reference:
                    writer.Write(path);
                    writer.Write(".type=");
                    writer.WriteLine("UnsignedNumber");
                            
                    writer.Write(path);
                    writer.Write(".value=");
                    writer.WriteLine(reference.Value.ToString(CultureInfo.InvariantCulture));
                    break;
                case ArrayReference reference:
                    writer.Write(path);
                    writer.Write(".type=");
                    writer.WriteLine("Array");
                    for (var i = 0; i < reference.References.Count; i++)
                        SerializeReference($"{path}.value.{i}", reference.References[i], writer);
                    break;
                default:
                    throw new IndexOutOfRangeException("Reference type is not supported!");
            }
        }
        /// <summary>
        /// Десериализует массив байт в формате свойств (key=value) в контейнер AssetBundle
        /// </summary>
        /// <param name="data">Массив байт, представляющий сериализованный контейнер в формате свойств (key=value)</param>
        /// <returns>Десериализованный контейнер AssetBundle</returns>
        /// <exception cref="FormatException">Выбрасывается при ошибках формата данных</exception>
        public AssetBundle Deserialize(byte[] data)
        {
            var containerTree = new PropertiesUtils.PropertyTree();
            using var stream = new MemoryStream(data);
            using (var reader = new StreamReader(stream))
            {
                do {
                    var line = reader.ReadLine();
                    if (line == null) break;
                    var index = line.IndexOf('=');
                    var path = line[..index];
                    var value = line[(index + 1)..];
                    containerTree.Add(path, value);
                } while (true);
            }

            var container = new AssetBundle();
            var tree = containerTree["types"];
            foreach (var key in tree.Keys)
            {
                try
                {
                    // Old style format
                    container.Types.Add(key,
                        Type.GetType(System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(
                            tree[key].Value
                            ?? throw new FormatException()))) 
                        ?? throw new FormatException());
                }
                catch
                {
                    container.Types.Add(key,
                        Type.GetType(
                            tree[key].Value
                            ?? throw new FormatException())
                        ?? throw new FormatException());
                }
            }
        
            tree = containerTree["blocks"];
            foreach (var key in tree.Keys)
            {
                var blockTree = tree[key];
                var block = new BundleDataBlock(Guid.Parse(key), blockTree["type"].Value);

                if (blockTree.Keys.Contains("references"))
                {
                    var references = blockTree["references"];
                    foreach (var reference in references.Keys)
                        block.References.Add(reference, DeserializeReference(references[reference]));
                }
                container.Add(block);
            }

            return container;
        }
        /// <summary>
        /// Десериализует ссылку IReference из дерева свойств
        /// </summary>
        /// <param name="referenceTree">Дерево свойств, представляющее сериализованную ссылку</param>
        /// <returns>Десериализованная ссылка IReference</returns>
        /// <exception cref="FormatException">Выбрасывается при ошибках формата данных</exception>
        /// <exception cref="IndexOutOfRangeException">Выбрасывается, если тип ссылки не поддерживается</exception>
        private static IReference DeserializeReference(PropertiesUtils.PropertyTree referenceTree)
        {
            return referenceTree["type"].Value switch
            {
                "Link" => new LinkReference(Guid.Parse(referenceTree["value"].Value ?? throw new FormatException())),
                "Null" => new NullReference(),
                "RealNumber" => new RealNumberReference(double.Parse(
                    referenceTree["value"].Value!, CultureInfo.InvariantCulture)),
                "SignedNumber" => new SignedNumberReference(long.Parse(
                    referenceTree["value"].Value!, CultureInfo.InvariantCulture)),
                "String" => new StringReference(referenceTree["value"].Value!),
                "UnsignedNumber" => new UnsignedNumberReference(ulong.Parse(
                    referenceTree["value"].Value!, CultureInfo.InvariantCulture)),
                "Array" => DeserializeArrayReference(referenceTree),
                _ => throw new IndexOutOfRangeException("Reference type is not supported!")
            };
        }
        /// <summary>
        /// Десериализует ArrayReference из дерева свойств
        /// </summary>
        /// <param name="tree">Дерево свойств, представляющее сериализованную ссылку массива</param>
        /// <returns>Десериализованная ссылка ArrayReference</returns>
        private static ArrayReference DeserializeArrayReference(PropertiesUtils.PropertyTree tree)
        {
            var reference = new ArrayReference();
            if (!tree.Keys.Contains("value")) return reference;
            var values = tree["value"];
            foreach (var key in values.Keys)
                reference.References.Add(DeserializeReference(values[key]));
            return reference;
        }
    }
}