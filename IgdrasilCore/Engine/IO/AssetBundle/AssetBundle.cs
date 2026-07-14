using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO.Compression;
using System.Reflection;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.Exceptions;
using IgdrasilEngine.Engine.IO.AssetBundle.References;
using IgdrasilEngine.Engine.IO.Serializables;
using IgdrasilEngine.Engine.Utils;
using IgdrasilEngine.Engine.Utils.Compression;
using static System.Text.Encoding;
using Convert = System.Convert;

namespace IgdrasilEngine.Engine.IO.AssetBundle
{
    /// <summary>
    /// AssetBundle для хранения и управления сериализованными объектами
    /// </summary>
    public class AssetBundle : IEnumerable<BundleDataBlock>
    {
        /// <summary>
        /// Словарь типов, используемых в AssetBundle, ключ - имя типа
        /// </summary>
        public Dictionary<string, Type> Types { get; } = [];
        /// <summary>
        /// Словарь блоков данных в AssetBundle, ключ - уникальный идентификатор блока
        /// </summary>
        private readonly Dictionary<Guid, BundleDataBlock> _blocks = [];

        /// <summary>
        /// Добавить блок данных в AssetBundle
        /// </summary>
        /// <param name="block">Блок данных для добавления</param>
        public void Add(BundleDataBlock block) => _blocks[block.GUID] = block;

        /// <summary>
        /// Попытаться добавить блок данных в AssetBundle
        /// </summary>
        /// <param name="block">Блок данных для добавления</param>
        /// <returns>True, если блок был успешно добавлен, иначе False</returns>
        public bool TryAdd(BundleDataBlock block) => _blocks.TryAdd(block.GUID, block);
        /// <summary>
        /// Удалить блок данных из AssetBundle по его уникальному идентификатору
        /// </summary>
        /// <param name="guid">Уникальный идентификатор блока данных</param>
        /// <returns>True, если блок был успешно удален, иначе False</returns>
        public bool Remove(Guid guid) => _blocks.Remove(guid);
        /// <summary>
        /// Очистить все блоки данных из AssetBundle
        /// </summary>
        public void Clear() => _blocks.Clear();
        /// <summary>
        /// Получить блок данных по его уникальному идентификатору
        /// </summary>
        /// <param name="guid">Уникальный идентификатор блока данных</param>
        /// <returns>Блок данных с указанным уникальным идентификатором</returns>
        public BundleDataBlock this[Guid guid] => _blocks[guid];
        /// <summary>
        /// Количество блоков данных в AssetBundle
        /// </summary>
        public int Length => _blocks.Count;
        /// <summary>
        /// Перечисление уникальных идентификаторов всех блоков данных в AssetBundle
        /// </summary>
        public IEnumerable<Guid> Guids => _blocks.Keys;
        /// <summary>
        /// Сериализовать объект в AssetBundle
        /// </summary>
        /// <typeparam name="T">Тип объекта для сериализации</typeparam>
        /// <param name="value">Объект для сериализации</param>
        public void Serialize<T>(T value) where T : GameObject => Serialize(value.GUID, value);
        /// <summary>
        /// Сериализовать объект в AssetBundle с указанным уникальным идентификатором
        /// </summary>
        /// <typeparam name="T">Тип объекта для сериализации</typeparam>
        /// <param name="guid">Уникальный идентификатор для сериализуемого объекта</param>
        /// <param name="value">Объект для сериализации</param>
        public void Serialize<T>(Guid guid, T value)
        {
            var blocks = new Dictionary<object, BundleDataBlock>();
            if (value != null) Serialize(typeof(T), guid, value, blocks);
            blocks.Clear();
        }
        /// <summary>
        /// Сериализовать объект в AssetBundle с указанным уникальным идентификатором
        /// </summary>
        /// <param name="guid">Уникальный идентификатор для сериализуемого объекта</param>
        /// <param name="value">Объект для сериализации</param>
        public void Serialize(Guid guid, object value)
        {
            var blocks = new Dictionary<object, BundleDataBlock>();
            Serialize(value.GetType(), guid, value, blocks);
            blocks.Clear();
        }
        /// <summary>
        /// Сериализовать объект указанного типа в AssetBundle с указанным уникальным идентификатором
        /// </summary>
        /// <param name="type">Тип объекта для сериализации</param>
        /// <param name="guid">Уникальный идентификатор для сериализуемого объекта</param>
        /// <param name="value">Объект для сериализации</param>
        /// <param name="blocks">Словарь блоков данных для отслеживания сериализованных объектов</param>
        /// <exception cref="AssetBundleException">Исключение, возникающее при ошибках сериализации</exception>
        public void Serialize(Type type, Guid guid, object value, IDictionary<object, BundleDataBlock> blocks)
        {
            try
            {
                string key;
                if (Types.ContainsValue(type)) key = Types.First(pair => pair.Value == type).Key;
                else
                {
                    key = type.Name;
                    var count = 0;
                    while (Types.ContainsKey(key)) key = $"{type.Name}_{++count}";
                    Types.Add(key, type);
                }

                if (value.GetType().FullName!.Contains("System.Collections.Generic.KeyValuePair`2"))
                {
                    var block = new BundleDataBlock(guid, key)
                    {
                        References =
                        {
                            ["key"] = GenerateReference(value.GetType()
                                .GetField("key", MemberType.AllInstance)!.GetValue(value), blocks),
                            ["value"] = GenerateReference(value.GetType()
                                .GetField("value", MemberType.AllInstance)!.GetValue(value), blocks)
                        }
                    };
                    blocks[value] = block;
                    Add(block);
                }
                else if (value is IBinarySerializable binarySerializable)
                {
                    var block = new BundleDataBlock(guid, key)
                    {
                        References =
                        {
                            ["data"] = GenerateReference(binarySerializable.Serialize(), blocks)
                        }
                    };
                    blocks[value] = block;
                    Add(block);
                }
                else
                {
                    var block = new BundleDataBlock(guid, key);
                    blocks[value] = block;
                    foreach (var info in type.GetFields(MemberType.AllInstance))
                    {
                        var attribute = info.GetCustomAttribute<SerializableFieldAttribute>();
                        if (attribute == null) continue;
                        block.References[attribute.Name ?? info.Name] =
                            GenerateReference(info.GetValue(value), blocks);
                    }

                    foreach (var info in type.GetProperties(MemberType.AllInstance))
                    {
                        var attribute = info.GetCustomAttribute<SerializableFieldAttribute>();
                        if (attribute == null) continue;
                        block.References[attribute.Name ?? info.Name] =
                            GenerateReference(info.GetValue(value), blocks);
                    }

                    if (value is IAssetSerializable assetSerializable)
                        assetSerializable.Serialize(block, this, blocks);

                    Add(block);
                }
            }
            catch (Exception e)
            {
                throw new AssetBundleException(this, "Serialization error!", e);
            }
        }
        /// <summary>
        /// Создать ссылку на объект для сериализации
        /// </summary>
        /// <param name="obj">Объект для создания ссылки</param>
        /// <param name="blocks">Словарь блоков данных для отслеживания сериализованных объектов</param>
        /// <returns>Ссылка на объект</returns>
        public IReference GenerateReference(object? obj, IDictionary<object, BundleDataBlock> blocks)
        {
            if (obj != null && blocks.TryGetValue(obj, out var b))
                return new LinkReference(b.GUID);
        
            return obj switch
            {
                null => new NullReference(),
                bool value => new SignedNumberReference(Convert.ToInt64(value)),
                sbyte value => new SignedNumberReference(value),
                short value => new SignedNumberReference(value),
                int value => new SignedNumberReference(value),
                long value => new SignedNumberReference(value),
            
                byte value => new SignedNumberReference(value),
                ushort value => new UnsignedNumberReference(value),
                uint value => new UnsignedNumberReference(value),
                ulong value => new UnsignedNumberReference(value),
            
                Half value => new RealNumberReference((float)value),
                float value => new RealNumberReference(value),
                double value => new RealNumberReference(value),
                Enum @enum => new StringReference(@enum.ToString()),
                Type type => new StringReference(Convert.ToBase64String(UTF8.GetBytes(
                    type.AssemblyQualifiedName ?? type.FullName ?? type.Name))),
                Guid guid => new LinkReference(guid),
                DateTime dateTime => new SignedNumberReference(dateTime.Ticks),
                TimeSpan timeSpan => new SignedNumberReference(timeSpan.Ticks),
                byte[] value => new StringReference(Convert.ToBase64String(
                    CompressionHelper.DeflateCompress(value, CompressionLevel.Optimal))),
                IConvertible value => new StringReference(value.ToString(CultureInfo.InvariantCulture)),
                Array value => GenerateArrayReference(value, blocks),
                IList value => GenerateArrayReference(value, blocks),
                IDictionary value => GenerateArrayReference(value, blocks),
                GameObject value => GenerateLinkReference(value, blocks, value.GUID),
                _ => GenerateLinkReference(obj, blocks, Guid.NewGuid())
            };
        }

        /// <summary>
        /// Создать ссылку на массив объектов для сериализации
        /// </summary>
        /// <param name="value">Массив объектов для создания ссылки</param>
        /// <param name="blocks">Словарь блоков данных для отслеживания сериализованных объектов</param>
        /// <returns>Ссылка на массив объектов</returns>
        private ArrayReference GenerateArrayReference(IEnumerable value,
            IDictionary<object, BundleDataBlock> blocks)
        {
            var reference = new ArrayReference();
            foreach (var obj in value)
                reference.References.Add(GenerateReference(obj, blocks));
        
            return reference;
        }
        /// <summary>
        /// Создать ссылку на объект для сериализации
        /// </summary>
        /// <param name="obj">Объект для создания ссылки</param>
        /// <param name="blocks">Словарь блоков данных для отслеживания сериализованных объектов</param>
        /// <param name="guid">Уникальный идентификатор объекта</param>
        /// <returns>Ссылка на объект</returns>
        private IReference GenerateLinkReference(object obj, 
            IDictionary<object, BundleDataBlock> blocks, Guid guid)
        {
            var reference = new LinkReference(guid);
            Serialize(obj.GetType(), guid, obj, blocks);
            return reference; 
        }
        /// <summary>
        /// Десериализовать объект из AssetBundle по его уникальному идентификатору
        /// </summary>
        /// <param name="guid">Уникальный идентификатор объекта</param>
        /// <returns>Десериализованный объект</returns>
        public object Deserialize(Guid guid)
        {
            var dictionary = new Dictionary<Guid, object>();
            var value = Deserialize(guid, dictionary);
            dictionary.Clear();
            return value;
        }
        /// <summary>
        /// Попытаться десериализовать объект из AssetBundle по его уникальному идентификатору
        /// </summary>
        /// <param name="guid">Уникальный идентификатор объекта</param>
        /// <param name="obj">Десериализованный объект, если операция успешна</param>
        /// <returns>True, если объект был успешно десериализован; в противном случае false</returns>
        public bool TryDeserialize(Guid guid, [NotNullWhen(true)] out object? obj)
        {
            if (_blocks.ContainsKey(guid))
            {
                obj = Deserialize(guid);
                return true;
            }
            obj = null;
            return false;
        }
        /// <summary>
        /// Десериализовать объект из AssetBundle по его уникальному идентификатору
        /// </summary>
        /// <param name="guid">Уникальный идентификатор объекта</param>
        /// <param name="objects">Словарь уже десериализованных объектов для предотвращения циклических ссылок</param>
        /// <returns>Десериализованный объект</returns>
        /// <exception cref="FormatException">Ошибка формата данных при десериализации</exception>
        /// <exception cref="AssetBundleException">Ошибка при десериализации из AssetBundle</exception>
        public object Deserialize(Guid guid, IDictionary<Guid, object> objects)
        {
            try
            {
                if (objects.TryGetValue(guid, out var obj)) return obj;
                var block = this[guid];

                obj = Types[block.Type].CreateInstance(true);
                objects.Add(guid, obj);
                if (obj is GameObject gameObject) gameObject.GUID = guid;

                if (obj.GetType().FullName!.Contains("System.Collections.Generic.KeyValuePair`2"))
                {
                    obj.GetType().GetField("key", MemberType.AllInstance)!.SetValue(obj,
                        block.References["key"].Get(obj.GetType().GenericTypeArguments[0], g => Deserialize(g, objects)));
                    obj.GetType().GetField("value", MemberType.AllInstance)!.SetValue(obj,
                        block.References["value"].Get(obj.GetType().GenericTypeArguments[1], g => Deserialize(g, objects)));
                }
                else if (typeof(IBinarySerializable).IsAssignableFrom(Types[block.Type]))
                {
                    if (block.References["data"]
                            .Get(typeof(byte[]), g => Deserialize(g, objects)) is byte[] data)
                        ((IBinarySerializable)obj).Deserialize(data);
                }
                else
                {
                    foreach (var info in Types[block.Type].GetFields(MemberType.AllInstance))
                    {
                        var attribute = info.GetCustomAttribute<SerializableFieldAttribute>();
                        if (attribute == null) continue;

                        var o = block.References[attribute.Name ?? info.Name]
                            .Get(info.FieldType, g => Deserialize(g, objects));
                        try
                        {
                            info.SetValue(obj, o);
                        }
                        catch (Exception)
                        {
                            try
                            {
                                info.SetValue(obj, Convert.ChangeType(o, info.FieldType));
                            }
                            catch (Exception e)
                            {
                                throw new FormatException($"Unable to convert field {info} of {obj}", e);
                            }
                        }
                    }

                    foreach (var info in Types[block.Type].GetProperties(MemberType.AllInstance))
                    {
                        var attribute = info.GetCustomAttribute<SerializableFieldAttribute>();
                        if (attribute == null) continue;
                        var o = block.References[attribute.Name ?? info.Name]
                            .Get(info.PropertyType, g => Deserialize(g, objects));
                        try
                        {
                            info.SetValue(obj, o);
                        }
                        catch (Exception)
                        {
                            try
                            {
                                info.SetValue(obj, Convert.ChangeType(o, info.PropertyType));
                            }
                            catch (Exception e)
                            {
                                throw new FormatException($"Unable to convert property {info} of {obj}", e);
                            }
                        }
                    }

                    if (typeof(IAssetSerializable).IsAssignableFrom(Types[block.Type]))
                        ((IAssetSerializable)obj).Deserialize(block, this, objects);
                }

                return obj;
            }
            catch (Exception e)
            {
                throw new AssetBundleException(this, "Deserialization error!", e);
            }
        }

        /// <summary>
        /// Преобразовать AssetBundle в строковое представление с использованием указанного сериализатора
        /// </summary>
        /// <param name="serializer">Сериализатор для преобразования AssetBundle</param>
        /// <returns>Строковое представление AssetBundle</returns>
        public string ToString(IAssetBundleSerializer serializer) => UTF8.GetString(serializer.Serialize(this));
        /// <summary>
        /// Перечислитель для перебора всех блоков данных в AssetBundle
        /// </summary>
        /// <returns>Перечислитель блоков данных</returns>
        public IEnumerator<BundleDataBlock> GetEnumerator() => _blocks.Values.GetEnumerator();
        /// <summary>
        /// Перечислитель для перебора всех блоков данных в AssetBundle
        /// </summary>
        /// <returns>Перечислитель блоков данных</returns>
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}