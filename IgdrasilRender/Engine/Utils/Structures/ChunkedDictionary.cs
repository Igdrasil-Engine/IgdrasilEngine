using System.Collections;
using System.Diagnostics.CodeAnalysis;

namespace IgdrasilEngine.Engine.Utils.Structures;

/// <summary>
/// Абстрактный базовый класс для разреженного словаря с поддержкой чанков (chunks).
/// Разделяет ключи на глобальную и локальную части для эффективного хранения больших разреженных данных.
/// Все операции потокобезопасны благодаря встроенной синхронизации.
/// </summary>
/// <typeparam name="TKey">Тип объединённого ключа</typeparam>
/// <typeparam name="TGlobalKey">Тип глобальной части ключа (для идентификации чанка)</typeparam>
/// <typeparam name="TLocalKey">Тип локальной части ключа (для идентификации элемента в чанке)</typeparam>
/// <typeparam name="TValue">Тип значения</typeparam>
public abstract class ChunkedDictionary<TKey, TGlobalKey, TLocalKey, TValue> : IDictionary<TKey, TValue> 
    where TKey : notnull 
    where TLocalKey : notnull 
    where TGlobalKey : notnull
{
    /// <summary>
    /// Двухуровневая структура хранения: внешний словарь содержит чанки по глобальному ключу,
    /// каждый чанк - это словарь с локальными ключами и значениями.
    /// </summary>
    private readonly Dictionary<TGlobalKey, Dictionary<TLocalKey, TValue>> _chunks = new();

    /// <summary>
    /// Объединяет глобальную и локальную части ключа в один объединённый ключ.
    /// Реализуется потомками в зависимости от типов ключей.
    /// </summary>
    /// <param name="global">Глобальная часть ключа (идентификатор чанка)</param>
    /// <param name="local">Локальная часть ключа (позиция в чанке)</param>
    /// <returns>Объединённый ключ</returns>
    protected abstract TKey Merge(TGlobalKey global, TLocalKey local);
    
    /// <summary>
    /// Разделяет объединённый ключ на глобальную и локальную части.
    /// Реализуется потомками в зависимости от типов ключей.
    /// </summary>
    /// <param name="key">Объединённый ключ для разделения</param>
    /// <returns>Кортеж с глобальной и локальной частями ключа</returns>
    protected abstract (TGlobalKey global, TLocalKey local) Split(TKey key);
    
    /// <summary>
    /// Возвращает перечислитель по всем элементам словаря.
    /// Объединяет элементы из всех чанков в один перечислитель.
    /// Операция потокобезопасна.
    /// </summary>
    /// <returns>Перечислитель пар ключ-значение</returns>
    public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
    {
        lock (this)
        {
            return _chunks.SelectMany(chunk =>
                chunk.Value.Select(local =>
                    new KeyValuePair<TKey, TValue>(
                        Merge(chunk.Key, local.Key),
                        local.Value
                    )
                )
            ).GetEnumerator();
        }
    }

    /// <summary>
    /// Возвращает обобщённый перечислитель для интерфейса IEnumerable.
    /// </summary>
    /// <returns>Перечислитель пар ключ-значение</returns>
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    /// <summary>
    /// Добавляет новую пару ключ-значение в словарь.
    /// Разделяет ключ на части и добавляет в соответствующий чанк.
    /// Операция потокобезопасна.
    /// </summary>
    /// <param name="item">Пара ключ-значение для добавления</param>
    void ICollection<KeyValuePair<TKey, TValue>>.Add(KeyValuePair<TKey, TValue> item)
    {
        lock (this)
        {
            var (global, local) = Split(item.Key);
            if (!_chunks.ContainsKey(global))
                _chunks.Add(global, new Dictionary<TLocalKey, TValue>());
            _chunks[global].Add(local, item.Value);
        }
    }

    /// <summary>
    /// Полностью очищает словарь, удаляя все элементы из всех чанков.
    /// Операция потокобезопасна.
    /// </summary>
    public void Clear()
    {
        lock (this)
        {
            foreach (var chunk in _chunks.Values) chunk.Clear();
            _chunks.Clear();
        }
    }

    /// <summary>
    /// Проверяет наличие пары ключ-значение в словаре.
    /// Операция потокобезопасна.
    /// </summary>
    /// <param name="item">Пара ключ-значение для проверки</param>
    /// <returns>true, если пара существует; иначе false</returns>
    bool ICollection<KeyValuePair<TKey, TValue>>.Contains(KeyValuePair<TKey, TValue> item)
    {
        lock (this)
        {
            var (global, local) = Split(item.Key);
            return _chunks.ContainsKey(global)
                   && _chunks[global].Contains(new KeyValuePair<TLocalKey, TValue>(local, item.Value));
        }
    }

    /// <summary>
    /// Копирует все элементы словаря в массив, начиная с указанного индекса.
    /// Операция потокобезопасна.
    /// </summary>
    /// <param name="array">Целевой массив</param>
    /// <param name="index">Начальный индекс в массиве</param>
    /// <exception cref="ArgumentNullException">Если массив null</exception>
    /// <exception cref="ArgumentOutOfRangeException">Если индекс вне диапазона</exception>
    /// <exception cref="ArgumentException">Если массив слишком мал</exception>
    void ICollection<KeyValuePair<TKey, TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int index)
    {
        lock (this)
        {
            if (array == null)
                throw new ArgumentNullException(nameof(array));

            if ((uint)index > (uint)array.Length)
                throw new ArgumentOutOfRangeException(nameof(index), "Index of array was out of range!");

            if (array.Length - index < Count)
                throw new ArgumentException("Array too small!");

            foreach (var (global, chunk) in _chunks)
            foreach (var (local, value) in chunk)
                array[index++] = new KeyValuePair<TKey, TValue>(Merge(global, local), value);
        }
    }

    /// <summary>
    /// Удаляет пару ключ-значение из словаря, проверяя только ключ.
    /// </summary>
    /// <param name="item">Пара для удаления</param>
    /// <returns>true, если элемент был удалён; иначе false</returns>
    bool ICollection<KeyValuePair<TKey, TValue>>.Remove(KeyValuePair<TKey, TValue> item) => Remove(item.Key);

    /// <summary>
    /// Получает количество элементов в словаре.
    /// Суммирует размеры всех чанков.
    /// Операция потокобезопасна.
    /// </summary>
    public int Count
    {
        get {
            lock (this)
            {
                return _chunks.Sum(chunk => chunk.Value.Count);
            }
        }
    }

    /// <summary>
    /// Указывает, что словарь не является доступным только для чтения.
    /// </summary>
    public bool IsReadOnly => false;

    /// <summary>
    /// Добавляет новую пару ключ-значение в словарь.
    /// Создаёт новый чанк, если необходимо.
    /// Операция потокобезопасна.
    /// </summary>
    /// <param name="key">Ключ элемента</param>
    /// <param name="value">Значение элемента</param>
    public void Add(TKey key, TValue value)
    {
        lock (this)
        {
            var (global, local) = Split(key);
            if (!_chunks.TryGetValue(global, out var chunk))
                _chunks[global] = chunk = new Dictionary<TLocalKey, TValue>();
            chunk.Add(local, value);
        }
    }

    /// <summary>
    /// Проверяет наличие элемента по ключу.
    /// Операция потокобезопасна.
    /// </summary>
    /// <param name="key">Ключ для проверки</param>
    /// <returns>true, если элемент с таким ключом существует; иначе false</returns>
    public bool ContainsKey(TKey key)
    {
        lock (this)
        {
            var (global, local) = Split(key);
            return _chunks.ContainsKey(global) && _chunks[global].ContainsKey(local);
        }
    }

    /// <summary>
    /// Удаляет элемент по ключу.
    /// Удаляет пустой чанк, если он больше не содержит элементов.
    /// Операция потокобезопасна.
    /// </summary>
    /// <param name="key">Ключ элемента для удаления</param>
    /// <returns>true, если элемент был удалён; иначе false</returns>
    public bool Remove(TKey key)
    {
        lock (this)
        {
            var (global, local) = Split(key);
            if (!_chunks.TryGetValue(global, out var chunk)) return false;
            if (!chunk.Remove(local)) return false;
            if (chunk.Count == 0) _chunks.Remove(global);
            return true;
        }
    }

    /// <summary>
    /// Пытается получить значение по ключу.
    /// Операция потокобезопасна.
    /// </summary>
    /// <param name="key">Ключ элемента</param>
    /// <param name="value">Выходное значение (null если элемента нет)</param>
    /// <returns>true, если элемент найден; иначе false</returns>
    public bool TryGetValue(TKey key, [MaybeNullWhen(false)] out TValue value)
    {
        lock (this)
        {
            var (global, local) = Split(key);
            value = default;
            return _chunks.TryGetValue(global, out var chunk)
                   && chunk.TryGetValue(local, out value);
        }
    }

    /// <summary>
    /// Индексатор для получения и установки значений по ключу.
    /// Автоматически создаёт чанк при необходимости.
    /// Операция потокобезопасна.
    /// </summary>
    /// <param name="key">Ключ элемента</param>
    /// <returns>Значение элемента</returns>
    public TValue this[TKey key]
    {
        get
        {
            lock (this)
            {
                var (global, local) = Split(key);
                return _chunks[global][local];
            }
        }
        set
        {
            lock (this)
            {
                var (global, local) = Split(key);
                if (!_chunks.ContainsKey(global))
                    _chunks.Add(global, new Dictionary<TLocalKey, TValue>());
                _chunks[global][local] = value;
            }
        }
    }

    /// <summary>
    /// Получает коллекцию всех ключей в словаре.
    /// Объединяет ключи из всех чанков.
    /// Операция потокобезопасна.
    /// </summary>
    public ICollection<TKey> Keys
    {
        get
        {
            lock (this)
            {
                return _chunks.SelectMany(
                    chunk => chunk.Value.Select(
                        local => Merge(chunk.Key, local.Key)
                    )
                ).ToHashSet();
            }
        }
    }

    /// <summary>
    /// Получает коллекцию всех значений в словаре.
    /// Объединяет значения из всех чанков.
    /// Операция потокобезопасна.
    /// </summary>
    public ICollection<TValue> Values
    {
        get
        {
            lock (this)
            {
                return _chunks.SelectMany(
                    chunk => chunk.Value.Select(
                        local => local.Value
                    )
                ).ToHashSet();
            }
        }
    }

    /// <summary>
    /// Получает весь чанк по глобальному ключу.
    /// Позволяет прямой доступ к локальному словарю чанка.
    /// </summary>
    /// <param name="key">Глобальный ключ (идентификатор чанка)</param>
    /// <returns>Словарь с локальными элементами чанка</returns>
    public Dictionary<TLocalKey, TValue> GetChunk(TGlobalKey key) => _chunks[key];

    /// <summary>
    /// Получает значение по ключу или возвращает значение по умолчанию, если элемента нет.
    /// </summary>
    /// <param name="key">Ключ элемента</param>
    /// <param name="defaultValue">Значение по умолчанию</param>
    /// <returns>Значение элемента или значение по умолчанию</returns>
    public TValue GetValueOrDefault(TKey key, TValue defaultValue = default) => 
        TryGetValue(key, out var value) ? value : defaultValue;
}