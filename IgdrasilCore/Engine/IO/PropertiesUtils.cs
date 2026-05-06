using System.Collections;

namespace IgdrasilEngine.Engine.IO
{
    /// <summary>
    /// Утилиты для работы с древовидными свойствами в формате ключ=значение
    /// </summary>
    public static class PropertiesUtils
    {
        /// <summary>
        /// Сериализация древовидных свойств в строку формата ключ=значение
        /// </summary>
        /// <param name="value">Древовидные свойства для сериализации</param>
        /// <returns>Строка с сериализованными свойствами</returns>
        public static string Serialize(PropertyTree value)
        {
            using var stream = new MemoryStream();
            using (var writer = new StreamWriter(stream, leaveOpen: true))
                value.Write(writer, "");
            stream.Position = 0;

            using var reader = new StreamReader(stream);
            return reader.ReadToEnd();
        }
        /// <summary>
        /// Десериализация строки формата ключ=значение в древовидные свойства
        /// </summary>
        /// <param name="value">Строка с сериализованными свойствами</param>
        /// <returns>Древовидные свойства</returns>
        /// <exception cref="IOException">Ошибка при разборе свойства</exception>
        public static PropertyTree Deserialize(string value)
        {
            var tree = new PropertyTree();
            using var stream = new MemoryStream();
        
            using (var writer = new StreamWriter(stream, leaveOpen: true))
                writer.Write(value);
        
            using (var reader = new StreamReader(stream))
            {
                do {
                    var line = reader.ReadLine();
                    if (line == null) break;
                    var strings = line.Split('=');
                    if (strings.Length != 2)
                        throw new IOException("Property parsing error!");
                    tree.Add(strings[0], strings[1]);
                } while (true);
            }

            return tree;
        }
    
        /// <summary>
        /// Древовидные свойства в формате ключ=значение
        /// </summary>
        public class PropertyTree : IEnumerable<KeyValuePair<string, PropertyTree>>
        {
            /// <summary>
            /// Значение свойства, если есть
            /// </summary>
            public string? Value { get; private set; }
            /// <summary>
            /// Ветви свойства
            /// </summary>
            private readonly Dictionary<string, PropertyTree> _branches = [];
            /// <summary>
            /// Индексатор для доступа к ветвям по пути ключей
            /// </summary>
            /// <param name="path">Путь к ветви через точки</param>
            /// <returns>Ветвь по указанному пути</returns>
            /// <exception cref="ArgumentOutOfRangeException">Если ветвь по указанному пути не существует</exception>
            public PropertyTree this[string path]
            {
                get
                {
                    var pos = path.IndexOf('.');
                    if (pos < 0) return _branches[path];
                
                    var key = path[..pos];
                    if (!_branches.TryGetValue(key, out var branch))
                        throw new ArgumentOutOfRangeException($"Branch {key} not exisits!");
                    return branch[path[(pos + 1)..]];
                }
            }
            /// <summary>
            /// Ключи ветвей свойства
            /// </summary>
            public IEnumerable<string> Keys => _branches.Keys;
            /// <summary>
            /// Добавляет ветвь по указанному ключу
            /// </summary>
            /// <param name="key">Ключ ветви</param>
            /// <param name="branch">Ветвь свойства</param>
            public void AddBranch(string key, PropertyTree branch) => _branches[key] = branch;
            /// <summary>
            /// Добавляет значение по указанному пути ключей
            /// </summary>
            /// <param name="path">Путь к ветви через точки</param>
            /// <param name="value">Значение свойства</param>
            public void Add(string path, string value)
            {
                var pos = path.IndexOf('.');
                if (pos < 0)
                {
                    if (!_branches.ContainsKey(path))
                        _branches.Add(path, new PropertyTree());
                    _branches[path].Value = value;
                }
                else
                {
                    var key = path[..pos];
                    if (!_branches.ContainsKey(key))
                        _branches.Add(key, new PropertyTree());
                    _branches[key].Add(path[(pos + 1)..], value);
                }
            }
            /// <summary>
            /// Удаляет ветвь или значение по указанному пути ключей
            /// </summary>
            /// <param name="path">Путь к ветви через точки</param>
            public void Remove(string path)
            {
                var pos = path.IndexOf('.');
                if (pos < 0)
                {
                    _branches[path].Value = null;
                    if (_branches[path].Value == null && _branches[path]._branches.Count == 0)
                        _branches.Remove(path);
                }
                else
                {
                    var key = path[..pos];
                    _branches[key].Remove(path[(pos + 1)..]);
                    if (_branches[key].Value == null && _branches[key]._branches.Count == 0)
                        _branches.Remove(key);
                }
            }
            /// <summary>
            /// Записывает свойства в указанный текстовый поток рекурсивно
            /// </summary>
            /// <param name="writer">Текстовый поток для записи</param>
            /// <param name="path">Текущий путь к ветви</param>
            public void Write(TextWriter writer, string path)
            {
                if (Value != null)
                {
                    writer.Write(path);
                    writer.Write("=");
                    writer.WriteLine(Value);
                }

                foreach (var (key, subTree) in _branches)
                    subTree.Write(writer, $"{path}.{key}");
            }
            /// <summary>
            /// Перечислитель для обхода ветвей свойства
            /// </summary>
            /// <returns>Перечислитель ключей и ветвей свойства</returns>
            public IEnumerator<KeyValuePair<string, PropertyTree>> GetEnumerator() =>
                _branches.GetEnumerator();

            /// <summary>
            /// Непараметрический перечислитель для обхода ветвей свойства
            /// </summary>
            /// <returns>Непараметрический перечислитель ключей и ветвей свойства</returns>
            IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
        }
    }
}