using System.Globalization;
using System.Xml;
using System.Xml.Linq;
using IgdrasilEngine.Engine.IO.AssetBundle.References;

namespace IgdrasilEngine.Engine.IO.AssetBundle.Serializers
{
    /// <summary>
    /// Сериализатор AssetBundle в XML формат
    /// </summary>
    public class AssetBundleXmlSerializer : IAssetBundleSerializer
    {
        private readonly SaveOptions _options;

        /// <summary>
        /// Сериализатор AssetBundle в XML формат
        /// </summary>
        /// <param name="options">Опции сохранения XML</param>
        public AssetBundleXmlSerializer(SaveOptions options = SaveOptions.None)
        {
            _options = options;
        }

        /// <summary>
        /// Опции сохранения XML
        /// </summary>
        /// <param name="container">Контейнер AssetBundle для сериализации</param>
        /// <returns>Массив байт, представляющий сериализованный контейнер в XML формате</returns>
        public byte[] Serialize(AssetBundle container)
        {
            var xml = new XDocument();
            var typesXml = new XElement("types");
            var blocksXml = new XElement("blocks");
        
            var containerXml = new XElement("bundle");
            containerXml.Add(typesXml);
            containerXml.Add(blocksXml);
            xml.Add(containerXml);

            foreach (var (key, value) in container.Types)
            {
                var element = new XElement("type");
                element.Add(new XAttribute("name", key));
                element.Add(value.AssemblyQualifiedName ?? value.FullName ?? value.Name);
                typesXml.Add(element);
            }



            foreach (var guid in container.Guids)
            {
                var block = container[guid];
                var blockXml = new XElement("block");
                blocksXml.Add(blockXml);
            
                blockXml.Add(new XAttribute("guid", guid));
                blockXml.Add(new XAttribute("type", block.Type));

                foreach (var (key, value) in block.References)
                { 
                    var referenceXml = SerializeReference(value);
                    referenceXml.Add(new XAttribute("name", key));
                    blockXml.Add(referenceXml);
                }
            }

            using var memoryStream = new MemoryStream();
            using (var writer = new StreamWriter(memoryStream))
                xml.Save(writer, _options);
            
            return memoryStream.ToArray();
        }
        /// <summary>
        /// Сериализует ссылку IReference в XML элемент
        /// </summary>
        /// <param name="value">Значение ссылки IReference для сериализации</param>
        /// <returns>XML элемент, представляющий сериализованную ссылку</returns>
        private static XElement SerializeReference(IReference value)
        {
            var referenceXml = new XElement("reference");
            switch (value)
            {
                case LinkReference reference:
                    referenceXml.Add(new XAttribute("type", "Link"));
                    referenceXml.Add(reference.GUID);
                    break;
                case NullReference:
                    referenceXml.Add(new XAttribute("type", "Null"));
                    break;
                case RealNumberReference reference:
                    referenceXml.Add(new XAttribute("type", "RealNumber"));
                    referenceXml.Add(reference.Value);
                    break;
                case SignedNumberReference reference:
                    referenceXml.Add(new XAttribute("type", "SignedNumber"));
                    referenceXml.Add(reference.Value);
                    break;
                case StringReference reference:
                    referenceXml.Add(new XAttribute("type", "String"));
                    referenceXml.Add(reference.Value);
                    break;
                case UnsignedNumberReference reference:
                    referenceXml.Add(new XAttribute("type", "UnsignedNumber"));
                    referenceXml.Add(reference.Value);
                    break;
                case ArrayReference reference:
                    referenceXml.Add(new XAttribute("type", "Array"));
                    foreach (var subReference in reference.References)
                        referenceXml.Add(SerializeReference(subReference));
                    break;
            }
            return referenceXml;
        }
        /// <summary>
        /// Десериализует массив байт в контейнер AssetBundle из XML формата
        /// </summary>
        /// <param name="data">Массив байт, представляющий сериализованный контейнер в XML формате</param>
        /// <returns>Десериализованный контейнер AssetBundle</returns>
        /// <exception cref="XmlException">Выбрасывается при ошибках формата XML данных</exception>
        public AssetBundle? Deserialize(byte[] data)
        {
            var xml = new XmlDocument();
            using (var memoryStream = new MemoryStream(data, false))
            using (var reader = new StreamReader(memoryStream))
                xml.Load(reader);

            var container = new AssetBundle();
            var root = xml.DocumentElement;
            if (root is not { Name: "bundle" }) return null;

            foreach (var typeXml in root["types"]?.Cast<XmlElement>().Where(typeXml => typeXml.Name == "type") ?? [])
                try
                {
                    // Old style format
                    container.Types.Add(
                        typeXml.Attributes.GetNamedItem("name")?.Value
                        ?? throw new XmlException("Type without name attribute!"),
                        Type.GetType(System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(
                                         typeXml.InnerText))
                                     ?? throw new XmlException("Type without value!"))
                        ?? throw new XmlException("Type parsing error!"));
                }
                catch
                {
                    container.Types.Add(
                        typeXml.Attributes.GetNamedItem("name")?.Value
                        ?? throw new XmlException("Type without name attribute!"),
                        Type.GetType(typeXml.InnerText ?? throw new XmlException("Block without type attribute!"))
                        ?? throw new XmlException("Type parsing error!"));
                }


            foreach (XmlElement blockXml in root["blocks"]?.Cast<XmlElement>().Where(blockXml => blockXml.Name == "block") ?? [])
                if (blockXml.Name == "block")
                {
                    var block = new BundleDataBlock(Guid.Parse(
                            blockXml.Attributes.GetNamedItem("guid")?.Value
                            ?? throw new XmlException("Block without guid attribute!")),
                        blockXml.Attributes.GetNamedItem("type")?.Value ??
                        throw new XmlException("Block without type attribute!"));
                    container.Add(block);

                    foreach (XmlElement referenceXml in blockXml.ChildNodes)
                        if (referenceXml.Name == "reference")
                        {
                            block.References.Add(
                                referenceXml.Attributes.GetNamedItem("name")?.Value
                                ?? throw new XmlException("Reference without name attribute!"),
                                DeserializeReference(referenceXml)
                            );
                        }
                }


            return container;
        }
        /// <summary>
        /// Десериализует ссылку IReference из XML элемента
        /// </summary>
        /// <param name="referenceXml">XML элемент, представляющий сериализованную ссылку</param>
        /// <returns>Десериализованная ссылка IReference</returns>
        /// <exception cref="XmlException">Выбрасывается при ошибках формата XML данных</exception>
        /// <exception cref="IndexOutOfRangeException">Выбрасывается, если тип ссылки не поддерживается</exception>
        private static IReference DeserializeReference(XmlElement referenceXml)
        {
            return (referenceXml.Attributes.GetNamedItem("type")?.Value 
                    ?? throw new XmlException("Reference without type attribute!")) switch
            {
                "Link" => new LinkReference(Guid.Parse(
                    referenceXml.FirstChild?.Value 
                    ?? throw new XmlException("Reference without value!"))),
                "Null" => new NullReference(),
                "RealNumber" => new RealNumberReference(double.Parse(
                    referenceXml.FirstChild?.Value 
                    ?? throw new XmlException("Reference without value!"),
                    CultureInfo.InvariantCulture)),
                "SignedNumber" => new SignedNumberReference(long.Parse(
                    referenceXml.FirstChild?.Value 
                    ?? throw new XmlException("Reference without value!"),
                    CultureInfo.InvariantCulture)),
                "String" => new StringReference(referenceXml.FirstChild?.Value ?? ""),
                "UnsignedNumber" => new UnsignedNumberReference(ulong.Parse(
                    referenceXml.FirstChild?.Value 
                    ?? throw new XmlException("Reference without value!"),
                    CultureInfo.InvariantCulture)),
                "Array" => DeserializeArrayReference(referenceXml),
                _ => throw new IndexOutOfRangeException("Reference type is not supported!")
            };
        }
        /// <summary>
        /// Десериализует ArrayReference из XML элемента
        /// </summary>
        /// <param name="referenceXml">XML элемент, представляющий сериализованную ссылку массива</param>
        /// <returns>Десериализованный ArrayReference</returns>
        private static ArrayReference DeserializeArrayReference(XmlElement referenceXml)
        {
            var reference = new ArrayReference();
            foreach (XmlElement node in referenceXml.ChildNodes)
                reference.References.Add(DeserializeReference(node));
            return reference;
        }
    }
}