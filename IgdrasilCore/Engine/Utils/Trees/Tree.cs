using System.Collections;
using System.Diagnostics.CodeAnalysis;
using IgdrasilEngine.Engine.Exceptions;

namespace IgdrasilEngine.Engine.Utils.Trees
{
    /// <summary>
    /// Дерево с возможностью добавления и удаления узлов и значений
    /// </summary>
    /// <typeparam name="TKey">Тип ключа узла дерева</typeparam>
    /// <typeparam name="TValue">Тип значения узла дерева</typeparam>
    public class Tree<TKey, TValue> : IReadOnlyTree<TKey, TValue> where TKey : notnull {
        /// <summary>
        /// Ветви дерева
        /// </summary>
        private readonly Dictionary<TKey, Tree<TKey, TValue>> _branches = [];

        private readonly Func<TKey, IEnumerable<TKey>> _pathSplitter;
        private readonly Func<IEnumerable<TKey>, TKey> _pathCombiner;
        private readonly IReadOnlyTree<TKey, TValue>? _parent;
        private readonly Predicate<IReadOnlyTree<TKey, TValue>>? _canAddBranch;
        private readonly Predicate<IReadOnlyTree<TKey, TValue>>? _canAddValue;

        /// <summary>
        /// Дерево с возможностью добавления и удаления узлов и значений
        /// </summary>
        /// <typeparam name="TKey">Тип ключа узла дерева</typeparam>
        /// <typeparam name="TValue">Тип значения узла дерева</typeparam>
        /// <param name="pathSplitter">Функция для разбиения ключа на путь</param>
        /// <param name="pathCombiner">Функция для объединения пути в ключ</param>
        /// <param name="parent">Родительский узел дерева</param>
        /// <param name="canAddBranch">Предикат для проверки возможности добавления ветви</param>
        /// <param name="canAddValue">Предикат для проверки возможности добавления значения</param>
        public Tree(Func<TKey, IEnumerable<TKey>> pathSplitter,
            Func<IEnumerable<TKey>, TKey> pathCombiner,
            IReadOnlyTree<TKey, TValue>? parent = null,
            Predicate<IReadOnlyTree<TKey, TValue>>? canAddBranch = null,
            Predicate<IReadOnlyTree<TKey, TValue>>? canAddValue = null)
        {
            _pathSplitter = pathSplitter;
            _pathCombiner = pathCombiner;
            _parent = parent;
            _canAddBranch = canAddBranch;
            _canAddValue = canAddValue;
        }

        /// <summary>
        /// Значение узла дерева
        /// </summary>
        public TValue? Value { get; set; }
        /// <summary>
        /// Тип узла дерева (ветвь или лист)
        /// </summary>
        public TreeNodeType NodeType => Branches.Any() ? TreeNodeType.Branch : TreeNodeType.Leaf;
        /// <summary>
        /// Родительский узел дерева
        /// </summary>
        public IReadOnlyTree<TKey, TValue>? Parent => _parent;
        /// <summary>
        /// Проверяет, содержит ли дерево указанную ветвь
        /// </summary>
        /// <param name="folder">Ключ ветви дерева</param>
        /// <returns>True, если ветвь с указанным ключом существует, иначе False</returns>
        public bool ContainsBranch(TKey folder) => Branches.Contains(folder);
        /// <summary>
        /// Получает ветвь дерева по указанному ключу
        /// </summary>
        /// <param name="folder">Ключ ветви дерева</param>
        /// <returns>Ветвь дерева с указанным ключом</returns>
        public IReadOnlyTree<TKey, TValue> GetBranch(TKey folder) => _branches[folder];
        /// <summary>
        /// Пытается получить ветвь дерева по указанному ключу
        /// </summary>
        /// <param name="folder">Ключ ветви дерева</param>
        /// <param name="branch">Переменная для хранения найденной ветви</param>
        /// <returns>True, если ветвь с указанным ключом найдена, иначе False</returns>
        public bool TryGetBranch(
            TKey folder, 
            [NotNullWhen(true)] out IReadOnlyTree<TKey, TValue>? branch
        )
        {
            if (_branches.TryGetValue(folder, out var tree))
            {
                branch = tree;
                return true;
            }
            branch = null;
            return false;
        }
        /// <summary>
        /// Ключи всех ветвей дерева
        /// </summary>
        public IEnumerable<TKey> Branches => _branches.Keys;
        /// <summary>
        /// Получает путь к текущему узлу дерева
        /// </summary>
        /// <returns>Путь к текущему узлу дерева</returns>
        /// <exception cref="WhatTheFuckException">Если вылетело данное исключение, значит данный узел находится в суперпозиции одновременного существования и не существования</exception>
        public TKey? GetPath()
        {
            if (Parent == null) return default;
            var parentPath = Parent.GetPath();
            foreach (var branch in Parent.Branches)
                if (Parent.GetBranch(branch) == this)
                    return parentPath == null ? branch : 
                        _pathCombiner(_pathSplitter(parentPath).Append(branch));
        
            var msg = $"Parent without current child! [{string.Join(", ", Parent.Branches)}]";
            throw new WhatTheFuckException(
                msg,
                $"WTF??? {msg}"
            );
        }

        private IEnumerable<T> GetLocalEnumerable<T>(
            IEnumerable<TKey> path,
            Func<TKey, TValue, T> converter
        ) =>
            _branches.SelectMany(pair => {
                var localPath = path.Append(pair.Key).ToList();
                var enumerable = pair.Value.GetLocalEnumerable(localPath, converter);
                if (pair.Value.Value != null)
                    enumerable = enumerable.Append(
                        converter(_pathCombiner(localPath), pair.Value.Value)
                    );
                return enumerable;
            });

        public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator() => Parent != null 
            ? Parent.GetEnumerator() 
            : GetLocalEnumerable(
                [], 
                (key, value) => new KeyValuePair<TKey,TValue>(key, value)
            ).GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        void ICollection<KeyValuePair<TKey, TValue>>.Add(KeyValuePair<TKey, TValue> item) => 
            Add(item.Key, item.Value);

        public void Clear() => _branches.Clear();

        bool ICollection<KeyValuePair<TKey, TValue>>.Contains(KeyValuePair<TKey, TValue> item) =>
            ContainsKey(item.Key);
        bool ICollection<KeyValuePair<TKey, TValue>>.Remove(KeyValuePair<TKey, TValue> item) =>
            Remove(item.Key);

        void ICollection<KeyValuePair<TKey, TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
        {
            foreach (var key in Keys)
                array[arrayIndex++] = new KeyValuePair<TKey, TValue>(key, this[key]);
        }

        private TValue this[TKey[] key] 
        {
            get {
                if (key.Length == 0)
                {
                    if (Value == null)
                        throw new KeyNotFoundException();
                    return Value;
                }
                if (!_branches.TryGetValue(key[0], out var branch))
                    throw new KeyNotFoundException();
                return branch[key[1..]];
            }
            set
            {
                if (key.Length == 0)
                {
                    if (_canAddValue != null && !_canAddValue(this))
                        throw new ArgumentException(
                            $"Value adding in {GetPath()} limited by condition!", 
                            nameof(key)
                        );
                    Value = value;
                    return;
                }

                if (!_branches.TryGetValue(key[0], out var branch))
                {
                    if (_canAddBranch != null && !_canAddBranch(this))
                        throw new ArgumentException(
                            $"Branch adding in {GetPath()} limited by condition!",
                            nameof(key)
                        );
                    branch = new Tree<TKey, TValue>(
                        _pathSplitter, _pathCombiner, this, _canAddBranch, _canAddValue
                    );
                    _branches[key[0]] = branch;
                }

                branch[key[1..]] = value;
            }
        }

        private bool ContainsKey(TKey[] key)
        {
            if (key.Length == 0)
                return Value != null;
            return
                _branches.ContainsKey(key[0])
                && _branches[key[0]].ContainsKey(key[1..]);
        }

        public bool Remove(TKey[] key)
        {
            if (key.Length == 1)
                return _branches.Remove(key[0]);
            return _branches.TryGetValue(key[0], out var branch) 
                   && branch.Remove(key[1..]);
        }
    
        public TValue this[TKey key]
        {
            get => this[_pathSplitter(key).ToArray()];
            set => this[_pathSplitter(key).ToArray()] = value;
        }
        public bool ContainsKey(TKey key) => ContainsKey(_pathSplitter(key).ToArray());
        public bool Remove(TKey key) => Remove(_pathSplitter(key).ToArray());

        public void Remove(Predicate<TKey> removeIf) => Execute(pair => { 
            if (removeIf(pair.Key)) Remove(pair.Key); 
        });

        public void Execute(Action<KeyValuePair<TKey, TValue?>> action) => Execute([], action);
        private void Execute(TKey[] path, Action<KeyValuePair<TKey, TValue?>> action)
        {
            action(new KeyValuePair<TKey, TValue?>(_pathCombiner(path), Value));
            foreach (var branch in _branches)
                branch.Value.Execute(path.Append(branch.Key).ToArray(), action);
        }

        public int Count => _branches.Count;
        public bool IsReadOnly => false;
        public void Add(TKey key, TValue value)
        {
            if (ContainsKey(key))
                throw new ArgumentException($"Key {key} already exists", nameof(key));
            this[key] = value;
        }

        public bool TryGetValue(TKey key, [MaybeNullWhen(false)] out TValue value)
        {
            if (ContainsKey(key))
            {
                value = this[key];
                return true;
            }
            value = default;
            return false;
        }

        public ICollection<TKey> Keys => Parent != null 
            ? Parent.Keys 
            : GetLocalEnumerable([], (key, _) => key).ToList();
        public ICollection<TValue> Values => Parent != null 
            ? Parent.Values 
            : GetLocalEnumerable([], (_, value) => value).ToList();

    }
}