
using IgdrasilEngine.Engine.Mathematics;

using IgdrasilEngine.Engine.Mathematics.Boxes;

using IgdrasilEngine.Engine.Mathematics.Lines;

using IgdrasilEngine.Engine.Mathematics.Vectors;


namespace IgdrasilEngine.Engine.Utils.BVH;




/// <summary>
/// 3D Bounding Volume Hierarchy (BVH) структура для эффективного пространственного поиска и организации 3D прямоугольных объектов.
/// Использует двоичное дерево для организации объектов и поддерживает потокобезопасные операции добавления, удаления и запросов.
/// </summary>
/// <typeparam name="T">Тип хранимых объектов, должен наследоваться от <see cref="FBVH3DTransform{T}"/></typeparam>
public class FBVH3D<T> : IReadOnlyFBVH3D<T> where T : FBVH3DTransform<T>
{
    private const float DistanceEpsilon = (float)1e-4f;
    /// <summary>
    /// Стек узлов для оптимизации обхода дерева. Используется в некоторых алгоритмах для избежания рекурсии.
    /// </summary>
    private readonly Stack<Node> _stack = new();

    /// <summary>
    /// Корневой узел BVH дерева. Это ветвь (Branch), которая содержит все остальные узлы.
    /// </summary>
    private readonly Branch _root;
    private readonly List<T> _items = new();
    private int _batchDepth;
    private bool _rebuildPending;

    /// <summary>
    /// Инициализирует новый экземпляр 3D BVH структуры с пустым корневым узлом.
    /// </summary>
    public FBVH3D()
    {
        _root = new Branch(null, null!, this);
        _root.Root = _root;
        _root.Owner = this;
    }

    /// <summary>
    /// Applies synchronous mutations while rebuilding the tree only once at the outermost batch boundary.
    /// Tree queries and location-based traversal should run after the callback has completed.
    /// The final rebuild also runs when the callback throws; mutations are not rolled back.
    /// </summary>
    /// <param name="mutation">Synchronous additions, removals or transform changes; do not await inside it.</param>
    public void BatchUpdate(Action mutation)
    {
        ArgumentNullException.ThrowIfNull(mutation);
        lock (_root)
        {
            _batchDepth++;
            try { mutation(); }
            finally
            {
                _batchDepth--;
                if (_batchDepth == 0 && _rebuildPending) RebuildTree();
            }
        }
    }

    private void MutateAndRebuild(Action mutation)
    {
        lock (_root)
        {
            mutation();
            RebuildTree();
        }
    }

    private void RebuildTree()
    {
        if (_batchDepth > 0)
        {
            _rebuildPending = true;
            return;
        }
        _rebuildPending = false;
        ResetRoot();
        if (_items.Count == 0)
            return;

        var items = _items.ToList();
        var rebuilt = BuildBalancedNode(items, 0, items.Count, _root);
        if (rebuilt is Branch branch)
        {
            _root.Left = branch.Left;
            _root.Right = branch.Right;
            if (_root.Left != null) _root.Left.Parent = _root;
            if (_root.Right != null) _root.Right.Parent = _root;
            _root.AABB = branch.AABB;
            return;
        }

        _root.Left = rebuilt;
        _root.Right = null;
        rebuilt.Parent = _root;
        _root.AABB = rebuilt.AABB;
    }

    private void ResetRoot()
    {
        _root.Left = null;
        _root.Right = null;
        _root.AABB = new FBox3(FVector3.Zero, FVector3.Zero);
    }

    private Node BuildBalancedNode(List<T> items, int start, int end, Branch parent)
    {
        var count = end - start;
        if (count == 1)
            return new Leaf(parent, _root, this, items[start]);

        var bounds = items[start].AABB;
        for (var i = start + 1; i < end; i++)
            bounds = FBox3.Union(bounds, items[i].AABB);

        var axis = GetSplitAxis(bounds);
        items.Sort(start, count, Comparer<T>.Create((left, right) =>
            GetAxisValue(left.AABB.Center, axis).CompareTo(GetAxisValue(right.AABB.Center, axis))));

        var middle = start + count / 2;
        var branch = new Branch(parent, _root, this);
        branch.Left = BuildBalancedNode(items, start, middle, branch);
        branch.Right = BuildBalancedNode(items, middle, end, branch);
        branch.UpdateAABB();
        return branch;
    }

    private static int GetSplitAxis(FBox3 bounds)
    {
        var size = bounds.Size;

        if (size.X >= size.Y && size.X >= size.Z) return 0;
        if (size.Y >= size.Z) return 1;
        return 2;
    }

    private static float GetAxisValue(FVector3 value, int axis)
    {
        return axis switch
        {

            0 => value.X,
            1 => value.Y,
            _ => value.Z
        };
    }

    private void RelocateValue(T value)
    {
        lock (_root) RebuildTree();
    }

    /// <summary>
    /// Получает глубину BVH дерева (количество уровней от корня до самого глубокого листа).
    /// </summary>
    /// <returns>Глубина дерева. Пустое дерево имеет глубину 1.</returns>
    public uint Depth()
    {
        return _root.Depth();
    }

    /// <summary>
    /// Добавляет новый объект в 3D BVH структуру. Объект будет вставлен в соответствующее место в дереве на основе его AABB.
    /// Операция потокобезопасна.
    /// </summary>
    /// <param name="value">Объект для добавления</param>
    public void Add(T value)
    {
        MutateAndRebuild(() => _items.Add(value));
    }

    /// <summary>
    /// Удаляет объект из 3D BVH структуры. Операция потокобезопасна.
    /// </summary>
    /// <param name="value">Объект для удаления</param>
    public void Remove(T value)
    {
        MutateAndRebuild(() => { if (_items.Remove(value)) value.Location = null; });
    }

    /// <summary>
    /// Полностью очищает 3D BVH структуру, удаляя все объекты.
    /// Операция потокобезопасна.
    /// </summary>
    public void Clear()
    {
        MutateAndRebuild(() => { foreach (var item in _items) item.Location = null; _items.Clear(); });
    }

    /// <summary>
    /// Находит все объекты в пределах заданного радиуса от позиции и добавляет их в список результатов.
    /// Операция потокобезопасна.
    /// </summary>
    /// <param name="position">3D позиция для поиска</param>
    /// <param name="radius">Радиус поиска</param>
    /// <param name="result">Список для добавления найденных объектов</param>
    public void FindNearest(FVector3 position, float radius, List<T> result)
    {
        lock (_root)
        {
            foreach (var item in _items)
            {
                if (FBox3.Distance(item.AABB, position) <= radius + DistanceEpsilon)
                    result.Add(item);
            }
        }
    }

    /// <summary>
    /// Выполняет трассировку 3D луча через BVH структуру и находит все объекты, которые пересекает луч.
    /// Операция потокобезопасна.
    /// </summary>
    /// <param name="ray">3D луч для трассировки</param>
    /// <param name="result">Список для добавления найденных объектов</param>
    public void Raycast(FRay3 ray, List<T> result)
    {
        lock (_root)
        {
            foreach (var item in _items)
            {
                if (MathUtils.Intersection(ray, item.AABB) != null)
                    result.Add(item);
            }
        }
    }

    /// <summary>
    /// Выполняет трассировку 3D линии через BVH структуру и находит все объекты, которые пересекает линия.
    /// Операция потокобезопасна.
    /// </summary>
    /// <param name="line">3D линия для трассировки</param>
    /// <param name="result">Список для добавления найденных объектов</param>
    public void Linecast(FLine3 line, List<T> result)
    {
        lock (_root)
        {
            foreach (var item in _items)
            {
                if (MathUtils.Intersection(line, item.AABB) != null)
                    result.Add(item);
            }
        }
    }

    /// <summary>
    /// Находит все объекты в пределах заданного радиуса от позиции и возвращает новый список результатов.
    /// Операция потокобезопасна.
    /// </summary>
    /// <param name="position">3D позиция для поиска</param>
    /// <param name="radius">Радиус поиска</param>
    /// <returns>Новый список найденных объектов</returns>
    public List<T> FindNearest(FVector3 position, float radius)
    {
        var result = new List<T>();
        FindNearest(position, radius, result);
        return result;
    }

    /// <summary>
    /// Находит все объекты, которые пересекаются с заданным 3D прямоугольником (AABB), и добавляет их в список результатов.
    /// Операция потокобезопасна.
    /// </summary>
    /// <param name="aabb">3D прямоугольник для проверки столкновения</param>
    /// <param name="result">Список для добавления найденных объектов</param>
    public void Collisions(FBox3 aabb, List<T> result)
    {
        lock (_root)
        {
            foreach (var item in _items)
            {
                if (item.AABB.Collides(aabb))
                    result.Add(item);
            }
        }
    }

    /// <summary>
    /// Находит все объекты, которые пересекаются с заданным 3D прямоугольником (AABB), и возвращает новый список результатов.
    /// Операция потокобезопасна.
    /// </summary>
    /// <param name="aabb">3D прямоугольник для проверки столкновения</param>
    /// <returns>Новый список найденных объектов</returns>
    public List<T> Collisions(FBox3 aabb)
    {
        var result = new List<T>();
        Collisions(aabb, result);
        return result;
    }

    /// <summary>
    /// Получает граничный прямоугольник (AABB), который охватывает все объекты в 3D BVH структуре.
    /// </summary>
    /// <returns>3D прямоугольник, охватывающий всё содержимое BVH</returns>
    public FBox3 GetBoundaryBox()
    {
        lock (_root)
        {
            if (_items.Count == 0)
                return new FBox3(FVector3.Zero, FVector3.Zero);

            var bounds = _items[0].AABB;
            for (var i = 1; i < _items.Count; i++)
                bounds = FBox3.Union(bounds, _items[i].AABB);
            return bounds;
        }
    }


    /// <summary>
    /// Абстрактный базовый класс для узлов 3D BVH дерева. Представляет узел в иерархии.
    /// Может быть либо внутренней ветвью (Branch), либо листом (Leaf).
    /// </summary>
    public abstract class Node
    {
        /// <summary>
        /// Ссылка на корневой узел дерева. Используется для потокобезопасных операций и синхронизации.
        /// </summary>
        protected internal Branch Root;
        protected internal FBVH3D<T> Owner;

        /// <summary>
        /// Ссылка на родительский узел. Null для корневого узла.
        /// </summary>
        protected internal Branch? Parent;

        /// <summary>
        /// Ограничивающий прямоугольник (AABB) этого узла. Охватывает все объекты в этом поддереве.
        /// </summary>
        protected internal FBox3 AABB;

        /// <summary>
        /// Инициализирует узел с заданными параметрами.
        /// </summary>
        /// <param name="aabb">Ограничивающий прямоугольник узла</param>
        /// <param name="parent">Родительский узел</param>
        /// <param name="root">Корневой узел дерева</param>
        protected Node(FBox3 aabb, Branch? parent, Branch root, FBVH3D<T> owner)
        {
            AABB = aabb;
            Parent = parent;
            Root = root;
            Owner = owner;
        }

        /// <summary>
        /// Получает глубину поддерева, rooted в этом узле.
        /// </summary>
        /// <returns>Глубина поддерева (листовой узел имеет глубину 1)</returns>
        public abstract uint Depth();

        /// <summary>
        /// Добавляет объект в поддерево с рекурсией.
        /// </summary>
        /// <param name="value">Объект для добавления</param>
        public abstract void Add(T value);

        /// <summary>
        /// Добавляет объект в поддерево с использованием стека (итеративно).
        /// </summary>
        /// <param name="value">Объект для добавления</param>
        /// <param name="stack">Стек узлов для итеративного обхода</param>
        public abstract void Add(T value, Stack<Node> stack);

        /// <summary>
        /// Оптимизированное добавление объекта с балансировкой дерева.
        /// </summary>
        /// <param name="value">Объект для добавления</param>
        public abstract void OptimizedAdd(T value);

        /// <summary>
        /// Оптимизированное добавление объекта с использованием стека.
        /// </summary>
        /// <param name="value">Объект для добавления</param>
        /// <param name="stack">Стек узлов для итеративного обхода</param>
        public abstract void OptimizedAdd(T value, Stack<Node> stack);

        /// <summary>
        /// Удаляет объект из поддерева с рекурсией.
        /// </summary>
        /// <param name="value">Объект для удаления</param>
        public abstract void Remove(T value);

        /// <summary>
        /// Удаляет объект из поддерева с использованием стека.
        /// </summary>
        /// <param name="value">Объект для удаления</param>
        /// <param name="stack">Стек узлов для итеративного обхода</param>
        public abstract void Remove(T value, Stack<Node> stack);

        /// <summary>
        /// Рекурсивный поиск объектов в пределах радиуса от позиции (прямое направление - от корня к листьям).
        /// </summary>
        /// <param name="position">3D позиция поиска</param>
        /// <param name="radius">Радиус поиска</param>
        /// <param name="result">Список результатов</param>
        public abstract void FindNearestFwd(FVector3 position, float radius, List<T> result);

        /// <summary>
        /// Итеративный поиск объектов в пределах радиуса от позиции (прямое направление).
        /// </summary>
        /// <param name="position">3D позиция поиска</param>
        /// <param name="radius">Радиус поиска</param>
        /// <param name="result">Список результатов</param>
        /// <param name="stack">Стек узлов для итеративного обхода</param>
        public abstract void FindNearestFwd(FVector3 position, float radius, List<T> result, Stack<Node> stack);

        /// <summary>
        /// Трассировка луча через поддерево (прямое направление).
        /// </summary>
        /// <param name="ray">3D луч для трассировки</param>
        /// <param name="result">Список результатов</param>
        public abstract void Raycast(FRay3 ray, List<T> result);


        /// <summary>
        /// Поиск объектов в обратном направлении (от листа к корню) в пределах радиуса.
        /// Используется для поиска соседей объекта, начиная от его листа.
        /// </summary>
        /// <param name="position">3D позиция поиска</param>
        /// <param name="radius">Радиус поиска</param>
        /// <param name="result">Список результатов</param>
        public void FindNearestBwd(FVector3 position, float radius, List<T> result)
        {
            lock (Root)
            {
                Monitor.Enter(Root);

                if (Parent == null) return;
                if (Parent.Left == this)
                    Parent.Right?.FindNearestFwd(position, radius, result);
                else
                    Parent.Left?.FindNearestFwd(position, radius, result);
                Parent.FindNearestBwd(position, radius, result);

                Monitor.Exit(Root);
            }
        }

        /// <summary>
        /// Проверяет столкновения с AABB прямоугольником (прямое направление).
        /// </summary>
        /// <param name="aabb">3D прямоугольник для проверки столкновения</param>
        /// <param name="result">Список результатов</param>
        public abstract void CollisionsFwd(FBox3 aabb, List<T> result);

        /// <summary>
        /// Проверяет столкновения в обратном направлении (от листа к корню) с AABB прямоугольником.
        /// </summary>
        /// <param name="aabb">3D прямоугольник для проверки столкновения</param>
        /// <param name="result">Список результатов</param>
        public void CollisionsBwd(FBox3 aabb, List<T> result)
        {
            lock (Root)
            {
                Monitor.Enter(Root);

                if (Parent == null) return;
                if (Parent.Left == this)
                    Parent.Right?.CollisionsFwd(aabb, result);
                else
                    Parent.Left?.CollisionsFwd(aabb, result);
                Parent.CollisionsBwd(aabb, result);

                Monitor.Exit(Root);
            }
        }

        /// <summary>
        /// Трассировка линии через поддерево.
        /// </summary>
        /// <param name="line">3D линия для трассировки</param>
        /// <param name="result">Список результатов</param>
        public abstract void Linecast(FLine3 line, List<T> result);

        /// <summary>
        /// Удаляет текущий узел из дерева, переоргонизовав структуру при необходимости.
        /// </summary>
        protected void RemoveCurrentNode()
        {
            if (Parent == null) return;
            if (Parent.Left == this)
            {
                Parent.Left = null;
                if (Parent.Right == null)
                    Parent.RemoveCurrentNode();
                else
                    Parent.Replace(Parent.Right);
            }
            else
            {
                Parent.Right = null;
                if (Parent.Left == null)
                    Parent.RemoveCurrentNode();
                else
                    Parent.Replace(Parent.Left);

            }
        }

        /// <summary>
        /// Заменяет текущий узел на другой узел в структуре дерева.
        /// </summary>
        /// <param name="node">Узел для замены</param>
        protected void Replace(Node node)
        {
            if (Parent == null) return;
            if (Parent.Left == this)
                Parent.Left = node;
            else
                Parent.Right = node;
            node.Parent = Parent;
            Parent.UpdateAABB();
        }
    }

    /// <summary>
    /// Внутренний узел 3D BVH дерева, который содержит два подузла (левый и правый).
    /// Используется для организации иерархии объектов.
    /// </summary>
    public class Branch : Node
    {
        /// <summary>
        /// Левый подузел (может быть Branch или Leaf).
        /// </summary>
        protected internal Node? Left;

        /// <summary>
        /// Правый подузел (может быть Branch или Leaf).
        /// </summary>
        protected internal Node? Right;

        /// <summary>
        /// Инициализирует ветвь с заданными родителем и корневым узлом.
        /// </summary>
        /// <param name="parent">Родительская ветвь</param>
        /// <param name="root">Корневая ветвь дерева</param>
        public Branch(Branch? parent, Branch root, FBVH3D<T> owner) : base(new FBox3(FVector3.Zero, FVector3.Zero), parent, root, owner)
        {
        }

        /// <summary>
        /// Получает глубину поддерева этой ветви.
        /// </summary>
        /// <returns>Максимальная глубина левого и правого поддеревьев плюс 1</returns>
        public override uint Depth()
        {
            var left = Left?.Depth() ?? 0;
            var right = Right?.Depth() ?? 0;
            return System.Math.Max(left, right) + 1;
        }

        /// <summary>
        /// Добавляет объект в ветвь, выбирая левый или правый путь на основе расстояния.
        /// </summary>
        /// <param name="value">Объект для добавления</param>
        public override void Add(T value)
        {
            var left = Left == null ? 0 : FBox3.Distance(Left.AABB, value.AABB);
            var right = Right == null ? 0 : FBox3.Distance(Right.AABB, value.AABB);

            if (left < right)
            {
                if (Left == null)
                    Left = new Leaf(this, Root, Owner, value);
                else Left.Add(value);
            }
            else
            {
                if (Right == null)
                    Right = new Leaf(this, Root, Owner, value);
                else Right.Add(value);
            }

            UpdateAABB();
        }

        /// <summary>
        /// Добавляет объект итеративно через стек.
        /// </summary>
        /// <param name="value">Объект для добавления</param>
        /// <param name="stack">Стек узлов</param>
        public override void Add(T value, Stack<Node> stack)
        {
            var left = Left == null ? 0 : FBox3.Distance(Left.AABB, value.AABB);
            var right = Right == null ? 0 : FBox3.Distance(Right.AABB, value.AABB);

            if (left < right)
            {
                if (Left == null)
                    Left = new Leaf(this, Root, Owner, value);
                else stack.Push(Left);
            }
            else
            {
                if (Right == null)
                    Right = new Leaf(this, Root, Owner, value);
                else stack.Push(Right);
            }
        }

        /// <summary>
        /// Оптимизированное добавление с балансировкой дерева для улучшения структуры.
        /// </summary>
        /// <param name="value">Объект для добавления</param>
        public override void OptimizedAdd(T value)
        {
            var left = Left == null ? 0 : FBox3.Distance(Left.AABB, value.AABB);
            var right = Right == null ? 0 : FBox3.Distance(Right.AABB, value.AABB);

            if (left < right)
            {
                if (Left == null)
                {
                    Left = new Leaf(this, Root, Owner, value);
                    Balance();
                    UpdateAABB();
                }
                else if (left <= 0)
                    Left.OptimizedAdd(value);
                else
                {
                    var node = new Branch(this, Root, Owner);
                    node.Left = new Leaf(node, Root, Owner, value);
                    node.Right = Left;
                    Left.Parent = node;
                    Left = node;
                    node.Balance();
                    node.UpdateAABB();
                }
            }
            else
            {
                if (Right == null)
                {
                    Right = new Leaf(this, Root, Owner, value);
                    Balance();
                    UpdateAABB();
                }
                else if (right <= 0)
                    Right.OptimizedAdd(value);
                else
                {
                    var node = new Branch(this, Root, Owner);
                    node.Left = new Leaf(node, Root, Owner, value);
                    node.Right = Right;
                    Right.Parent = node;
                    Right = node;
                    node.Balance();
                    node.UpdateAABB();
                }
            }

            UpdateAABB();
        }

        /// <summary>
        /// Оптимизированное добавление итеративно через стек.
        /// </summary>
        /// <param name="value">Объект для добавления</param>
        /// <param name="stack">Стек узлов</param>
        public override void OptimizedAdd(T value, Stack<Node> stack)
        {
            var left = Left == null ? 0 : FBox3.Distance(Left.AABB, value.AABB);
            var right = Right == null ? 0 : FBox3.Distance(Right.AABB, value.AABB);

            if (left < right)
            {
                if (Left == null)
                    Left = new Leaf(this, Root, Owner, value);
                else if (left <= 0)
                    stack.Push(Left);
                else
                {
                    var node = new Branch(Left.Parent, Root, Owner);
                    node.Left = new Leaf(node, Root, Owner, value);
                    node.Right = Left;
                    Left.Parent = node;
                    Left = node;
                    node.Balance();
                    node.UpdateAABB();
                }
            }
            else
            {
                if (Right == null)
                    Right = new Leaf(this, Root, Owner, value);
                else if (right <= 0)
                    stack.Push(Right);
                else
                {
                    var node = new Branch(Right.Parent, Root, Owner);
                    node.Left = new Leaf(node, Root, Owner, value);
                    node.Right = Right;
                    Right.Parent = node;
                    Right = node;
                    node.Balance();
                    node.UpdateAABB();
                }
            }
        }

        /// <summary>
        /// Балансирует дерево путём удаления пустых мест.
        /// </summary>
        private void Balance()
        {
            RemoveHoles();
        }

        /// <summary>
        /// Выполняет правый поворот вокруг текущего узла.
        /// </summary>
        private void RotateRight()
        {
            var newParent = Left as Branch;
            if (newParent == null) return;

            Left = newParent.Right;
            if (Left != null) Left.Parent = this;

            newParent.Right = this;
            UpdateAABB();

            Replace(newParent);
        }

        /// <summary>
        /// Выполняет левый поворот вокруг текущего узла.
        /// </summary>
        private void RotateLeft()
        {
            var newParent = Right as Branch;
            if (newParent == null) return;

            Right = newParent.Left;
            if (Right != null) Right.Parent = this;

            newParent.Left = this;
            UpdateAABB();

            Replace(newParent);

        }

        /// <summary>
        /// Удаляет узлы, которые не содержат объектов (пустые места).
        /// </summary>
        private void RemoveHoles()
        {
            if (Left == null)
            {
                if (Right == null)
                    RemoveCurrentNode();
                else
                {
                    if (Right is Branch br)
                        br.RemoveHoles();
                    Replace(Right);
                }

                return;
            }

            if (Right == null)
            {
                if (Left == null)
                    RemoveCurrentNode();
                else
                {
                    if (Left is Branch br)
                        br.RemoveHoles();
                    Replace(Left);
                }

                return;
            }
        }

        /// <summary>
        /// Удаляет объект из поддерева, рекурсивно проверяя левый и правый подузлы.
        /// </summary>
        /// <param name="value">Объект для удаления</param>
        public override void Remove(T value)
        {
            Left?.Remove(value);
            Right?.Remove(value);
            if (Left == null && Right == null)
                RemoveCurrentNode();
            else UpdateAABB();
        }

        /// <summary>
        /// Удаляет объект итеративно через стек.
        /// </summary>
        /// <param name="value">Объект для удаления</param>
        /// <param name="stack">Стек узлов</param>
        public override void Remove(T value, Stack<Node> stack)
        {
            if (Left != null) stack.Push(Left);
            if (Right != null) stack.Push(Right);
        }

        /// <summary>
        /// Рекурсивно ищет объекты в пределах радиуса (прямое направление).
        /// Проверяет пересечение с AABB перед переходом к подузлам.
        /// </summary>
        /// <param name="position">3D позиция поиска</param>
        /// <param name="radius">Радиус поиска</param>
        /// <param name="result">Список результатов</param>
        public override void FindNearestFwd(FVector3 position, float radius, List<T> result)
        {
            if (FBox3.DistanceSquared(AABB, position) > radius * radius) return;
            Left?.FindNearestFwd(position, radius, result);
            Right?.FindNearestFwd(position, radius, result);
        }

        /// <summary>
        /// Итеративно ищет объекты в пределах радиуса через стек.
        /// </summary>
        /// <param name="position">3D позиция поиска</param>
        /// <param name="radius">Радиус поиска</param>
        /// <param name="result">Список результатов</param>
        /// <param name="stack">Стек узлов</param>
        public override void FindNearestFwd(FVector3 position, float radius, List<T> result, Stack<Node> stack)
        {
            if (FBox3.DistanceSquared(AABB, position) > radius * radius) return;
            if (Left != null) stack.Push(Left);
            if (Right != null) stack.Push(Right);
        }

        /// <summary>
        /// Трассирует луч через поддерево, проверяя пересечение с AABB и рекурсивно переходя к подузлам.
        /// </summary>
        /// <param name="ray">3D луч для трассировки</param>
        /// <param name="result">Список результатов</param>
        public override void Raycast(FRay3 ray, List<T> result)
        {
            if (MathUtils.Intersection(ray, AABB) == null) return;
            Left?.Raycast(ray, result);
            Right?.Raycast(ray, result);
        }

        /// <summary>
        /// Трассирует линию через поддерево, проверяя пересечение с AABB и рекурсивно переходя к подузлам.
        /// </summary>
        /// <param name="line">3D линия для трассировки</param>
        /// <param name="result">Список результатов</param>
        public override void Linecast(FLine3 line, List<T> result)
        {
            if (MathUtils.Intersection(line, AABB) == null) return;
            Left?.Linecast(line, result);
            Right?.Linecast(line, result);
        }

        /// <summary>
        /// Обновляет AABB этой ветви на основе AABB её подузлов.
        /// Вызывается после добавления или удаления объектов для поддержания корректности AABB.
        /// </summary>
        protected internal void UpdateAABB()
        {
            if (Left == null && Right == null) return;
            var left = Left?.AABB ?? Right!.AABB;
            var right = Right?.AABB ?? Left!.AABB;
            AABB = FBox3.Union(left, right);
        }

        /// <summary>
        /// Перемещает объект в подходящую позицию в дереве при изменении его AABB.
        /// Эффективно обновляет расположение объекта без полного пересоздания структуры.
        /// </summary>
        /// <param name="value">Объект для перемещения</param>
        public void Relocate(T value)
        {
            Owner.RelocateValue(value);
        }

        /// <summary>
        /// Проверяет столкновения с AABB и рекурсивно переходит к подузлам для сбора результатов.
        /// </summary>
        /// <param name="aabb">3D прямоугольник для проверки столкновения</param>
        /// <param name="result">Список результатов</param>
        public override void CollisionsFwd(FBox3 aabb, List<T> result)
        {
            if (!AABB.Collides(aabb)) return;
            Left?.CollisionsFwd(aabb, result);
            Right?.CollisionsFwd(aabb, result);
        }
    }

    /// <summary>
    /// Листовой узел 3D BVH дерева, который содержит конкретный объект.
    /// Листовой узел не имеет подузлов и служит конечной точкой в иерархии.
    /// </summary>
    public class Leaf : Node
    {
        /// <summary>
        /// Объект, хранящийся в этом листовом узле.
        /// </summary>
        private readonly T _value;

        /// <summary>
        /// Инициализирует листовой узел с объектом и ассоциирует себя с объектом.
        /// </summary>
        /// <param name="parent">Родительская ветвь</param>
        /// <param name="root">Корневая ветвь дерева</param>
        /// <param name="value">Объект для хранения в листе</param>
        public Leaf(Branch? parent, Branch root, FBVH3D<T> owner, T value) : base(value.AABB, parent, root, owner)
        {
            _value = value;
            _value.Location = this;
        }

        /// <summary>
        /// Листовой узел всегда имеет глубину 1.
        /// </summary>
        /// <returns>Всегда возвращает 1</returns>
        public override uint Depth()
        {
            return 1;
        }

        /// <summary>
        /// Добавляет новый объект рядом с текущим объектом в дереве.
        /// Листовой узел делегирует это к оптимизированному добавлению.
        /// </summary>
        /// <param name="value">Объект для добавления</param>
        public override void Add(T value)
        {
            OptimizedAdd(value);
        }

        /// <summary>
        /// Добавляет новый объект итеративно через стек.
        /// </summary>
        /// <param name="value">Объект для добавления</param>
        /// <param name="stack">Стек узлов</param>
        public override void Add(T value, Stack<Node> stack)
        {
            OptimizedAdd(value);
        }

        /// <summary>
        /// Перемещает объект в дереве при изменении его AABB.
        /// Удаляет объект из текущего положения и добавляет его заново в оптимальное место.
        /// </summary>
        public void Relocate()
        {
            lock (Root)
            {
                Owner.RelocateValue(_value);
            }
        }

        /// <summary>
        /// Оптимизированное добавление нового объекта рядом с текущим.
        /// Создаёт новую ветвь для содержания обоих объектов.
        /// </summary>
        /// <param name="value">Объект для добавления</param>
        public override void OptimizedAdd(T value)
        {
            if (Parent == null) return;
            if (Parent.Left == this)
            {
                var node = new Branch(Parent, Root, Owner);
                node.Left = new Leaf(node, Root, Owner, value);
                node.Right = this;
                Parent.Left = node;
                Parent = node;
                node.UpdateAABB();
            }
            else
            {
                var node = new Branch(Parent, Root, Owner);
                node.Left = new Leaf(node, Root, Owner, value);
                node.Right = this;
                Parent.Right = node;
                Parent = node;
                node.UpdateAABB();
            }
        }

        /// <summary>
        /// Оптимизированное добавление итеративно через стек.
        /// </summary>
        /// <param name="value">Объект для добавления</param>
        /// <param name="stack">Стек узлов</param>
        public override void OptimizedAdd(T value, Stack<Node> stack)
        {
            OptimizedAdd(value);
        }

        /// <summary>
        /// Удаляет объект, если он совпадает с объектом этого листового узла.
        /// </summary>
        /// <param name="value">Объект для удаления</param>
        public override void Remove(T value)
        {
            if (_value.Equals(value))
                RemoveCurrentNode();
        }

        /// <summary>
        /// Удаляет объект итеративно через стек.
        /// </summary>
        /// <param name="value">Объект для удаления</param>
        /// <param name="stack">Стек узлов</param>
        public override void Remove(T value, Stack<Node> stack)
        {
            Remove(value);
        }

        /// <summary>
        /// Проверяет, находится ли объект в пределах радиуса от позиции поиска.
        /// </summary>
        /// <param name="position">3D позиция поиска</param>
        /// <param name="radius">Радиус поиска</param>
        /// <param name="result">Список результатов</param>
        public override void FindNearestFwd(FVector3 position, float radius, List<T> result)
        {
            if (FBox3.Distance(_value.AABB, position) > radius) return;
            result.Add(_value);
        }

        /// <summary>
        /// Проверяет, находится ли объект в пределах радиуса итеративно.
        /// </summary>
        /// <param name="position">3D позиция поиска</param>
        /// <param name="radius">Радиус поиска</param>
        /// <param name="result">Список результатов</param>
        /// <param name="stack">Стек узлов</param>
        public override void FindNearestFwd(FVector3 position, float radius, List<T> result, Stack<Node> stack)
        {
            FindNearestFwd(position, radius, result);
        }

        /// <summary>
        /// Проверяет пересечение луча с AABB объекта и добавляет объект в результаты при пересечении.
        /// </summary>
        /// <param name="ray">3D луч для трассировки</param>
        /// <param name="result">Список результатов</param>
        public override void Raycast(FRay3 ray, List<T> result)
        {
            if (MathUtils.Intersection(ray, AABB) != null)
                result.Add(_value);
        }

        /// <summary>
        /// Проверяет пересечение линии с AABB объекта и добавляет объект в результаты при пересечении.
        /// </summary>
        /// <param name="line">3D линия для трассировки</param>
        /// <param name="result">Список результатов</param>
        public override void Linecast(FLine3 line, List<T> result)
        {
            if (MathUtils.Intersection(line, AABB) != null)
                result.Add(_value);
        }

        /// <summary>
        /// Проверяет столкновение с AABB и добавляет объект в результаты при столкновении.
        /// </summary>
        /// <param name="aabb">3D прямоугольник для проверки столкновения</param>
        /// <param name="result">Список результатов</param>
        public override void CollisionsFwd(FBox3 aabb, List<T> result)
        {
            if (AABB.Collides(aabb))
                result.Add(_value);
        }
    }
}
