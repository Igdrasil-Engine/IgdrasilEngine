
namespace IgdrasilEngine.Engine.Utils.Structures;

/// <summary>
/// Самобалансирующееся двоичное дерево поиска (AVL дерево) для хранения отсортированных элементов.
/// Поддерживает быстрый поиск, добавление и удаление элементов с временной сложностью O(log n).
/// Использует компаратор для определения порядка сортировки элементов.
/// </summary>
/// <typeparam name="T">Тип элементов, хранящихся в дереве</typeparam>
public class SortedTree<T>
{
    /// <summary>
    /// Корневой узел дерева. Null, если дерево пусто.
    /// </summary>
    private Node<T>? _root;
    
    /// <summary>
    /// Компаратор для сравнения элементов при добавлении и удалении.
    /// Определяет порядок сортировки в дереве.
    /// </summary>
    private Comparer<T> _comparer;

    /// <summary>
    /// Инициализирует новое пустое отсортированное дерево с заданным компаратором.
    /// </summary>
    /// <param name="comparer">Компаратор для сравнения элементов</param>
    public SortedTree(Comparer<T> comparer)
    {
        _comparer = comparer;
    }

    /// <summary>
    /// Выполняет обход дерева в порядке сортировки (in-order) и вызывает действие для каждого элемента.
    /// Гарантирует, что элементы обрабатываются в отсортированном порядке.
    /// </summary>
    /// <param name="action">Действие, выполняемое для каждого элемента</param>
    public void Execute(Action<T> action)
    {
        Execute(_root, action);
    }
    
    /// <summary>
    /// Рекурсивный вспомогательный метод для обхода поддерева в порядке сортировки (in-order).
    /// </summary>
    /// <param name="node">Текущий узел для обхода</param>
    /// <param name="action">Действие, выполняемое для каждого элемента</param>
    private static void Execute(Node<T>? node, Action<T> action)
    {
        if (node == null) return;
        Execute(node.Left, action);
        action.Invoke(node.Value);
        Execute(node.Right, action);
    }
    
    /// <summary>
    /// Добавляет новый элемент в дерево.
    /// Если элемент уже существует, он будет добавлен как отдельный узел.
    /// Дерево автоматически балансируется для поддержания O(log n) производительности.
    /// </summary>
    /// <param name="value">Элемент для добавления</param>
    public void Add(T value)
    {
        _root = Add(_root, value);
    }
    
    /// <summary>
    /// Рекурсивный вспомогательный метод для добавления элемента в поддерево.
    /// Балансирует дерево после добавления для поддержания AVL-свойства.
    /// </summary>
    /// <param name="n">Корневой узел поддерева</param>
    /// <param name="value">Элемент для добавления</param>
    /// <returns>Новый или перестроенный корневой узел поддерева</returns>
    private Node<T>? Add(Node<T>? n, T value)
    {
        if (n == null) return new Node<T>(value);
        if (_comparer.Compare(value, n.Value) < 0)
            n.Left = Add(n.Left, value);
        else
            n.Right = Add(n.Right, value);
        return Balance(n);
    }

    /// <summary>
    /// Удаляет элемент из дерева.
    /// Если элемент не найден, дерево остаётся неизменным.
    /// Дерево автоматически балансируется для поддержания O(log n) производительности.
    /// </summary>
    /// <param name="value">Элемент для удаления</param>
    public void Remove(T value)
    {
        _root = Remove(_root, value);
    }
    
    /// <summary>
    /// Рекурсивный вспомогательный метод для удаления элемента из поддерева.
    /// Использует алгоритм с заменой на минимальный элемент из правого поддерева.
    /// Балансирует дерево после удаления.
    /// </summary>
    /// <param name="n">Корневой узел поддерева</param>
    /// <param name="value">Элемент для удаления</param>
    /// <returns>Новый или перестроенный корневой узел поддерева</returns>
    private Node<T>? Remove(Node<T>? n, T value)
    {
        if (n == null) return null;
        var compare = _comparer.Compare(value, n.Value);
        switch (compare)
        {
            case < 0:
                n.Left = Remove(n.Left, value);
                return Balance(n);
            case > 0:
                n.Right = Remove(n.Right, value);
                return Balance(n);
            default:
                var q = n.Left;
                var r = n.Right;
                n.Left = null;
                n.Right = null;
                if (r == null) return q;
                var min = FindMin(r);
                min.Right = RemoveMin(r);
                min.Left = q;
                return Balance(min);
        }
    }

    /// <summary>
    /// Перестраивает дерево, пересортировав все элементы.
    /// Полезно если компаратор изменился или элементы были изменены внешне.
    /// Все элементы остаются в дереве, но переупорядочиваются согласно текущему компаратору.
    /// </summary>
    public void Update()
    {
        // Create recursive back traversal autoarrangement alghorithm
        Node<T>? root = null;
        while (_root != null)
        {
            root = Add(root, _root.Value);
            Remove(_root.Value);
        }
        _root = root;
    }
    
    /// <summary>
    /// Получает высоту узла (количество рёбер от узла до листа).
    /// Null узлы имеют высоту 0.
    /// </summary>
    /// <param name="n">Узел для проверки высоты</param>
    /// <returns>Высота узла</returns>
    private static uint Height(Node<T>? n)
    {
        return n?.Height ?? 0;
    }
    
    /// <summary>
    /// Вычисляет коэффициент баланса узла (разница между высотой правого и левого поддеревьев).
    /// Значение в диапазоне [-2, 2] указывает на дисбаланс, требующий ротации.
    /// </summary>
    /// <param name="n">Узел для проверки коэффициента баланса</param>
    /// <returns>Коэффициент баланса (-2 до +2)</returns>
    private static int BalanceFactor(Node<T>? n)
    {
        if (n == null) return 0;
        return (int) Height(n.Right) - (int) Height(n.Left);
    }
    
    /// <summary>
    /// Обновляет высоту узла на основе высот его подузлов.
    /// Должна вызываться после любых операций над поддеревьями.
    /// </summary>
    /// <param name="n">Узел для обновления высоты</param>
    private static void FixHeight(Node<T>? n)
    {
        if (n == null) return;
        var hl = Height(n.Left);
        var hr = Height(n.Right);
        n.Height = (hl > hr ? hl : hr) + 1;
    }

    /// <summary>
    /// Выполняет правый поворот для балансировки дерева.
    /// Используется когда левое поддерево слишком тяжелое.
    /// </summary>
    /// <param name="n">Узел для правого поворота</param>
    /// <returns>Новый корень после поворота</returns>
    private static Node<T>? RotateRight(Node<T> n)
    {
        var q = n.Left;
        n.Left = q?.Right;
        if (q != null)
        {
            q.Right = n;
            FixHeight(q);
        }
        FixHeight(n);
        return q;
    }

    /// <summary>
    /// Выполняет левый поворот для балансировки дерева.
    /// Используется когда правое поддерево слишком тяжелое.
    /// </summary>
    /// <param name="n">Узел для левого поворота</param>
    /// <returns>Новый корень после поворота</returns>
    private static Node<T>? RotateLeft(Node<T> n)
    {
        var q = n.Right;
        n.Right = q?.Left;
        if (q != null)
        {
            q.Left = n;
            FixHeight(q);
        }
        FixHeight(n);
        return q;
    }
    
    /// <summary>
    /// Балансирует узел, выполняя необходимые ротации.
    /// Проверяет коэффициент баланса и применяет одинарные или двойные ротации при необходимости.
    /// </summary>
    /// <param name="n">Узел для балансировки</param>
    /// <returns>Сбалансированный узел (может быть другим, чем входной)</returns>
    private static Node<T>? Balance(Node<T> n)
    {
        FixHeight(n);
        if(BalanceFactor(n) == 2)
        {
            if(BalanceFactor(n.Right) < 0)
                n.Right = RotateRight(n.Right);
            return RotateLeft(n);
        }
        if(BalanceFactor(n)==-2 )
        {
            if(BalanceFactor(n.Left) > 0)
                n.Left = RotateLeft(n.Left);
            return RotateRight(n);
        }
        return n;
    }

    /// <summary>
    /// Находит узел с минимальным значением в поддереве.
    /// Всегда находится в самом левом узле поддерева.
    /// </summary>
    /// <param name="n">Корневой узел поддерева</param>
    /// <returns>Узел с минимальным значением</returns>
    private static Node<T> FindMin(Node<T> n)
    {
        while (true)
        {
            if (n.Left == null) 
                return n;
            n = n.Left;
        }
    }

    /// <summary>
    /// Удаляет минимальный элемент из поддерева и возвращает новый корень.
    /// Используется при удалении элемента, имеющего двух потомков.
    /// </summary>
    /// <param name="n">Корневой узел поддерева</param>
    /// <returns>Новый корень поддерева после удаления минимума</returns>
    private static Node<T>? RemoveMin(Node<T> n)
    {
        if(n.Left == null)
            return n.Right;
        n.Left = RemoveMin(n.Left);
        return Balance(n);
    }
}

/// <summary>
/// Внутренний класс узла для AVL дерева.
/// Содержит значение, ссылки на левое и правое поддеревья, а также высоту узла.
/// </summary>
/// <typeparam name="T">Тип значения, хранящегося в узле</typeparam>
internal class Node<T>
{
    /// <summary>
    /// Высота узла (расстояние до самого дальнего листа в поддереве).
    /// Используется для балансировки AVL дерева.
    /// </summary>
    public uint Height;
    
    /// <summary>
    /// Ссылка на левый подузел (содержит элементы меньше текущего узла).
    /// </summary>
    public Node<T>? Left;
    
    /// <summary>
    /// Ссылка на правый подузел (содержит элементы больше текущего узла).
    /// </summary>
    public Node<T>? Right;
    
    /// <summary>
    /// Значение, хранящееся в этом узле.
    /// </summary>
    public T Value;

    /// <summary>
    /// Инициализирует новый узел с заданным значением.
    /// Высота инициализируется 1, оба подузла - null.
    /// </summary>
    /// <param name="value">Значение для хранения в узле</param>
    public Node(T value)
    {
        Value = value;
    }
}