using System.Globalization;
using IgdrasilEngine.Engine.IO.AssetBundle.References;
using YamlDotNet.Core;
using YamlDotNet.RepresentationModel;

namespace IgdrasilEngine.Engine.IO.AssetBundle.Serializers
{
    /// <summary>
    /// Сериализатор AssetBundle в формат YAML
    /// </summary>
    public class AssetBundleYamlSerializer : IAssetBundleSerializer
    {
        /// <summary>
        /// Сериализует контейнер AssetBundle в массив байт в формате YAML
        /// </summary>
        /// <param name="container">Контейнер AssetBundle для сериализации</param>
        /// <returns>Массив байт, представляющий сериализованный контейнер в формате YAML</returns>
        public byte[] Serialize(AssetBundle container)
        {
            var typesYaml = new YamlMappingNode();
            var blocksYaml = new YamlMappingNode();
        
            foreach (var (key, value) in container.Types)
                typesYaml.Add(key, value.AssemblyQualifiedName ?? value.FullName ?? value.Name);
        
            foreach (var guid in container.Guids)
            {
                var block = container[guid];
            
                var referencesYaml = new YamlMappingNode();
                foreach (var (key, value) in block.References)
                    referencesYaml.Add(key, SerializeReference(value));
            
                blocksYaml.Add(guid.ToString(), new YamlMappingNode
                {
                    { "Type", block.Type },
                    { "References", referencesYaml }
                });
            }
        
            var containerYaml = new YamlMappingNode
            {
                { "Types", typesYaml },
                { "Blocks", blocksYaml }
            };
        
            var stream = new YamlStream(new YamlDocument(containerYaml));
            using var memoryStream = new MemoryStream();
            using (var writer = new StreamWriter(memoryStream))
                stream.Save(writer, false);
            
            return memoryStream.ToArray();
        }
        /// <summary>
        /// Сериализует ссылку IReference в YamlNode
        /// </summary>
        /// <param name="reference">Ссылка IReference для сериализации</param>
        /// <returns>YamlNode, представляющий сериализованную ссылку</returns>
        /// <exception cref="IndexOutOfRangeException">Выбрасывается, если тип ссылки не поддерживается</exception>
        private static YamlNode SerializeReference(IReference reference)
        {
            return reference switch
            {
                LinkReference value => new YamlMappingNode
                {
                    {
                        "Type", 
                        "Link"
                    },
                    {
                        "Value", 
                        value.GUID.ToString()
                    }
                },
                NullReference => new YamlMappingNode
                {
                    {
                        "Type", 
                        "Null"
                    }
                },
                RealNumberReference value => new YamlMappingNode
                {
                    {
                        "Type", 
                        "RealNumber"
                    },
                    {
                        "Value", 
                        value.Value.ToString(CultureInfo.InvariantCulture)
                    }
                },
                SignedNumberReference value => new YamlMappingNode
                {
                    {
                        "Type", 
                        "SignedNumber"
                    },
                    {
                        "Value", 
                        value.Value.ToString(CultureInfo.InvariantCulture)
                    }
                },
                StringReference value => new YamlMappingNode
                {
                    {
                        "Type",
                        "String"
                    },
                    {
                        "Value", 
                        value.Value
                    }
                },
                UnsignedNumberReference value => new YamlMappingNode
                {
                    {
                        "Type", 
                        "UnsignedNumber"
                    },
                    {
                        "Value", 
                        value.Value.ToString(CultureInfo.InvariantCulture)
                    }
                },
                ArrayReference value => SerializeArrayReference(value),
                _ => throw new IndexOutOfRangeException("Reference type is not supported!")
            };
        }
        /// <summary>
        /// Сериализует ArrayReference в YamlMappingNode
        /// </summary>
        /// <param name="reference">ArrayReference для сериализации</param>
        /// <returns>YamlMappingNode, представляющий сериализованный ArrayReference</returns>
        private static YamlMappingNode SerializeArrayReference(ArrayReference reference)
        {
            var refs = new YamlSequenceNode();
            foreach (var subReference in reference.References)
                refs.Add(SerializeReference(subReference));
            return new YamlMappingNode
            {
                {
                    "Type", 
                    "Array"
                },
                {
                    "Value", 
                    refs
                }
            };
        }
        /// <summary>
        /// Десериализует массив байт в контейнер AssetBundle из формата YAML
        /// </summary>
        /// <param name="data">Массив байт, представляющий сериализованный контейнер в формате YAML</param>
        /// <returns>Десериализованный контейнер AssetBundle</returns>
        /// <exception cref="YamlException">Выбрасывается при ошибках формата YAML данных</exception>
        public AssetBundle? Deserialize(byte[] data)
        {
            var yaml = new YamlStream();
            using(var memoryStream = new MemoryStream(data, false))
            {
                yaml.Load(new StreamReader(memoryStream));
            }
            var container = new AssetBundle();
            var decoded = false;
            foreach (var document in yaml.Documents)
            {
                if (document.RootNode is not YamlMappingNode node) continue;
                if (node["Types"] is not YamlMappingNode typesYaml) continue;
                if (node["Blocks"] is not YamlMappingNode blocksYaml) continue;

                foreach (var (key, value) in typesYaml.Children)
                {
                    if (key is not YamlScalarNode keyYaml || keyYaml.Value == null)
                        throw new YamlException(key.Start, key.End, "Key is not scalar!");
                    if (value is not YamlScalarNode valueYaml || valueYaml.Value == null)
                        throw new YamlException(value.Start, value.End, "Type is not scalar!");
                    try
                    {
                        // Old style format
                        container.Types.Add(keyYaml.Value, 
                            Type.GetType(valueYaml.Value) 
                            ?? throw new YamlException(key.Start, key.End, "Type parsing error!"));
                    }
                    catch
                    {
                        container.Types.Add(keyYaml.Value, 
                            Type.GetType(System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(valueYaml.Value))) 
                            ?? throw new YamlException(key.Start, key.End, "Type parsing error!"));
                    }
                }


                foreach (var (key, value) in blocksYaml.Children)
                {
                    if (key is not YamlScalarNode guidYaml)
                        throw new YamlException(key.Start, key.End, "GUID is not scalar!");
                    if (!Guid.TryParse(guidYaml.Value, out var guid))
                        throw new YamlException(key.Start, key.End,"GUID parsing error!");
                
                    if (value is not YamlMappingNode blockYaml)
                        throw new YamlException(value.Start, value.End, "Block is not mapping!");
                
                    if (blockYaml["References"] is not YamlMappingNode referencesYaml)
                        throw new YamlException(value.Start, value.End, "Block is not mapping!");
                
                    if (blockYaml["Type"] is not YamlScalarNode typeYaml)
                        throw new YamlException(key.Start, key.End, "Type is not scalar!");
                    if (typeYaml.Value == null)
                        throw new YamlException(key.Start, key.End,"Type parsing error!");
                
                    var block = new BundleDataBlock(guid, typeYaml.Value);
                    foreach (var (nameYaml, referenceYaml) in referencesYaml)
                    {
                        if (nameYaml is not YamlScalarNode nameScalar)
                            throw new YamlException(nameYaml.Start, nameYaml.End,"Name is not scalar!");
                        if (nameScalar.Value == null)
                            throw new YamlException(nameYaml.Start, nameYaml.End,"Name is null!");
                        block.References.Add(nameScalar.Value, DeserializeReference(referenceYaml));
                    }
                
                    container.Add(block);
                }
                decoded = true;
            }

            return decoded ? container : null;
        }
        /// <summary>
        /// Десериализует ссылку IReference из YamlNode
        /// </summary>
        /// <param name="referenceYaml">YamlNode, представляющий сериализованную ссылку</param>
        /// <returns>Десериализованная ссылка IReference</returns>
        /// <exception cref="YamlException">Выбрасывается при ошибках формата YAML данных</exception>
        /// <exception cref="FormatException">Выбрасывается при ошибках формата данных внутри ссылки</exception>
        /// <exception cref="IndexOutOfRangeException">Выбрасывается при ошибках формата данных внутри ссылки</exception>
        private static IReference DeserializeReference(YamlNode referenceYaml)
        {
            switch (referenceYaml)
            {
                case YamlMappingNode node:
                    if (node["Type"] is not YamlScalarNode typeYaml)
                        throw new YamlException("Type is not scalar!");
                    return typeYaml.Value switch
                    {
                        "Link" => new LinkReference(Guid.Parse((node["Value"] 
                            as YamlScalarNode)?.Value ?? throw new YamlException("Reference without value!"))),
                        "Null" => new NullReference(),
                        "RealNumber" => new RealNumberReference(double.Parse((node["Value"] 
                            as YamlScalarNode)?.Value ?? throw new FormatException(), CultureInfo.InvariantCulture)),
                        "SignedNumber" => new SignedNumberReference(long.Parse((node["Value"] 
                            as YamlScalarNode)?.Value ?? throw new FormatException(), CultureInfo.InvariantCulture)),
                        "UnsignedNumber" => new UnsignedNumberReference(ulong.Parse((node["Value"] 
                            as YamlScalarNode)?.Value ?? throw new FormatException(), CultureInfo.InvariantCulture)),
                        "String" => new StringReference((node["Value"] 
                            as YamlScalarNode)?.Value ?? throw new FormatException()),
                        "Array" => DeserializeArrayReference(node["Value"] as YamlSequenceNode 
                                                             ?? throw new FormatException()),
                        null => throw new IndexOutOfRangeException("Type is null!"),
                        _ => throw new IndexOutOfRangeException("Reference type is not supported!")
                    };
                default:
                    throw new IndexOutOfRangeException("Reference type is not supported!");
            }
        }
        /// <summary>
        /// Десериализует ArrayReference из YamlSequenceNode
        /// </summary>
        /// <param name="node">YamlSequenceNode, представляющий сериализованную ArrayReference</param>
        /// <returns>Десериализованная ArrayReference</returns>
        private static ArrayReference DeserializeArrayReference(YamlSequenceNode node)
        {
            var reference = new ArrayReference();
            foreach (var yamlNode in node)
                reference.References.Add(DeserializeReference(yamlNode));
            return reference;
        }
    }
}