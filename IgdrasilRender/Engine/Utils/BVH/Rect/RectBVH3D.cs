using IgdrasilEngine.Engine.Graphics.Core;
using IgdrasilEngine.Engine.Math;
using IgdrasilEngine.Engine.Math.Boxes;
using IgdrasilEngine.Engine.Math.Lines;
using IgdrasilEngine.Engine.Math.Vectors;

namespace IgdrasilEngine.Engine.Utils.BVH.Rect;

/// <summary>
/// 3D Bounding Volume Hierarchy (BVH) структура для эффективного пространственного поиска и организации 3D прямоугольных объектов.
/// Использует двоичное дерево для организации объектов и поддерживает потокобезопасные операции добавления, удаления и запросов.
/// </summary>
/// <typeparam name="T">Тип хранимых объектов, должен наследоваться от <see cref="RectBVH3DTransform{T}"/></typeparam>
public class RectBVH3D<T> : IReadOnlyRectBVH3D<T> where T : RectBVH3DTransform<T>
{
    /// <summary>
    /// Стек узлов для оптимизации обхода дерева. Используется в некоторых алгоритмах для избежания рекурсии.
    /// </summary>
    private readonly Stack<Node> _stack = new();
    
    /// <summary>
    /// Корневой узел BVH дерева. Это ветвь (Branch), которая содержит все остальные узлы.
    /// </summary>
    private readonly Branch _root;

    /// <summary>
    /// Инициализирует новый экземпляр 3D BVH структуры с пустым корневым узлом.
    /// </summary>
    public RectBVH3D()
    {
        _root = new Branch(null, null!);
        _root.Root = _root;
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
        lock (_root)
        {
            Monitor.Enter(_root);
                
            _root.Add(value);
                
            Monitor.Exit(_root);
        }
    }

    /// <summary>
    /// Оптимизированное добавление объекта в 3D BVH структуру. Этот метод может перестроить часть дерева для лучшей балансировки.
    /// Использует балансировку для поддержания производительности структуры. Операция потокобезопасна.
    /// </summary>
    /// <param name="value">Объект для добавления</param>
    public void OptimizedAdd(T value)
    {
        lock (_root)
        {
            Monitor.Enter(_root);
                
            _root.OptimizedAdd(value);
                
            Monitor.Exit(_root);
        }
    }
    
    /// <summary>
    /// Удаляет объект из 3D BVH структуры. Операция потокобезопасна.
    /// </summary>
    /// <param name="value">Объект для удаления</param>
    public void Remove(T value)
    {
        lock (_root)
        {
            Monitor.Enter(_root);
                
            _root.Remove(value);
                
            Monitor.Exit(_root);
        }
    }

    /// <summary>
    /// Полностью очищает 3D BVH структуру, удаляя все объекты.
    /// Операция потокобезопасна.
    /// </summary>
    public void Clear()
    {
        lock (_root)
        {
            Monitor.Enter(_root);
                
            _root.Left = null;
            _root.Right = null;
            _root.AABB = new FBox3(FVector3.Zero, FVector3.Zero);
                
            Monitor.Exit(_root);
        }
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
            Monitor.Enter(_root);
                
            _root.FindNearestFwd(position, radius, result);
                
            Monitor.Exit(_root);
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
            Monitor.Enter(_root);
                
            _root.Raycast(ray, result);
                
            Monitor.Exit(_root);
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
            Monitor.Enter(_root);
                
            _root.Linecast(line, result);
                
            Monitor.Exit(_root);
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
    /// Отрисовывает структуру 3D BVH дерева в виде прямоугольников в буферы вершин и треугольников.
    /// Каждый узел дерева отображается как 3D прямоугольник. Операция потокобезопасна.
    /// </summary>
    /// <param name="vertices">Буфер вершин для сохранения координат вершин</param>
    /// <param name="triangles">Буфер индексов для сохранения треугольников</param>
    public void Render(IVertexBuffer<float> vertices, IVertexBuffer<uint> triangles)
    {
        lock (_root)
        {
            Monitor.Enter(_root);
                
            _root.Render(vertices, triangles);
                
            Monitor.Exit(_root);
        }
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
            Monitor.Enter(_root);
                
            _root.CollisionsFwd(aabb, result);
                
            Monitor.Exit(_root);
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
    public FBox3 GetBoundaryBox() => _root.AABB;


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
        protected Node(FBox3 aabb, Branch? parent, Branch root)
        {
            AABB = aabb;
            Parent = parent;
            Root = root;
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
        /// Отрисовка узла и всего его поддерева.
        /// </summary>
        /// <param name="vertices">Буфер вершин</param>
        /// <param name="triangles">Буфер индексов</param>
        public abstract void Render(IVertexBuffer<float> vertices, IVertexBuffer<uint> triangles);
        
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
        public Branch(Branch? parent, Branch root) : base(new FBox3(FVector3.Zero, FVector3.Zero), parent, root) { }
        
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
                    Left = new Leaf(this, Root, value);
                else Left.Add(value);
            }
            else
            {
                if (Right == null)
                    Right = new Leaf(this, Root, value);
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
                    Left = new Leaf(this, Root, value);
                else stack.Push(Left);
            }
            else
            {
                if (Right == null)
                    Right = new Leaf(this, Root, value);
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
                    Left = new Leaf(this, Root, value);
                    Balance();
                    UpdateAABB();
                }
                else if (left <= 0)
                    Left.OptimizedAdd(value);
                else
                {
                    var node = new Branch(this, Root);
                    node.Left = new Leaf(node, Root, value);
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
                    Right = new Leaf(this, Root, value);
                    Balance();
                    UpdateAABB();
                }
                else if (right <= 0)
                    Right.OptimizedAdd(value);
                else
                {
                    var node = new Branch(this, Root);
                    node.Left = new Leaf(node, Root, value);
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
                    Left = new Leaf(this, Root, value);
                else if (left <= 0)
                    stack.Push(Left);
                else
                {
                    var node = new Branch(Left.Parent, Root);
                    node.Left = new Leaf(node, Root, value);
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
                    Right = new Leaf(this, Root, value);
                else if (right <= 0)
                    stack.Push(Right);
                else
                {
                    var node = new Branch(Right.Parent, Root);
                    node.Left = new Leaf(node, Root, value);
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
            if (!FBox3.SphereIntersection(AABB, position, radius)) return;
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
            if (!FBox3.SphereIntersection(AABB, position, radius)) return;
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
            if (Parent == null)
            {
                OptimizedAdd(value);
                return;
            }
            
            if (Parent.AABB.ContainsInclusive(value.AABB))
            {
                Parent.OptimizedAdd(value);
                return;
            }

            Parent.Relocate(value);
        }

        /// <summary>
        /// Отрисовывает эту ветвь и все её подузлы в буферы вершин и индексов.
        /// Каждая ветвь отображается как прямоугольник с координатами и UV координатами.
        /// </summary>
        /// <param name="vertices">Буфер вершин для сохранения координат</param>
        /// <param name="triangles">Буфер индексов для сохранения треугольников</param>
        public override void Render(IVertexBuffer<float> vertices, IVertexBuffer<uint> triangles)
        {
            Left?.Render(vertices, triangles);
            Right?.Render(vertices, triangles);
            var i = vertices.Index >>> 2;
            vertices.Update(new[]
            {
                AABB.Max.X,  AABB.Max.Y, 0.0f, 0.0f,  // top right
                AABB.Max.X,  AABB.Min.Y, 0.0f, 1.0f,  // bottom right
                AABB.Min.X,  AABB.Min.Y, 1.0f, 1.0f,  // bottom left
                AABB.Min.X,  AABB.Max.Y, 1.0f, 0.0f  // top left
            });
            triangles.Update(new[]
            {
                i, i + 1, i + 3,   // first triangle
                i + 1, i + 2, i + 3    // second triangle
            });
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
        public Leaf(Branch? parent, Branch root, T value) : base(value.AABB, parent, root)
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
                Monitor.Enter(Root);

                // if (Parent == null)
                // {
                //     OptimizedAdd(_value);
                //     return;
                // }
                Root.Remove(_value);
                Root.OptimizedAdd(_value);
                // Parent.UpdateAABB();
                //
                // if (Parent.AABB.ContainsInclusive(_value.AABB))
                // {
                //     Parent.OptimizedAdd(_value);
                //     return;
                // }

                Monitor.Exit(Root);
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
                var node = new Branch(Parent, Root);
                node.Left = new Leaf(node, Root, value);
                node.Right = this;
                Parent.Left = node;
                Parent = node;
                node.UpdateAABB();
            }
            else
            {
                var node = new Branch(Parent, Root);
                node.Left = new Leaf(node, Root, value);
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
        /// Отрисовывает листовой узел как прямоугольник с координатами и UV координатами.
        /// </summary>
        /// <param name="vertices">Буфер вершин для сохранения координат</param>
        /// <param name="triangles">Буфер индексов для сохранения треугольников</param>
        public override void Render(IVertexBuffer<float> vertices, IVertexBuffer<uint> triangles)
        {
            var i = vertices.Index >>> 2;
            vertices.Update(new[]
            {
                AABB.Max.X,  AABB.Max.Y, 0.0f, 0.0f,  // top right
                AABB.Max.X,  AABB.Min.Y, 0.0f, 1.0f,  // bottom right
                AABB.Min.X,  AABB.Min.Y, 1.0f, 1.0f,  // bottom left
                AABB.Min.X,  AABB.Max.Y, 1.0f, 0.0f  // top left
            });
            triangles.Update(new[]
            {
                i, i + 1, i + 3,   // first triangle
                i + 1, i + 2, i + 3    // second triangle
            });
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