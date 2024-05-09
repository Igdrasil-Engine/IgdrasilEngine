using IgdrasilEngine.Engine.Events;

namespace IgdrasilEngine.Engine.Utils;

public class SortedTree<T>
{
    private Node<T>? _root;
    private Comparer<T> _comparer;

    public SortedTree(Comparer<T> comparer)
    {
        _comparer = comparer;
    }

    public void Execute(GameAction<T> action)
    {
        Execute(_root, action);
    }
    private static void Execute(Node<T>? node, GameAction<T> action)
    {
        if (node == null) return;
        Execute(node.Left, action);
        action.Invoke(node.Value);
        Execute(node.Right, action);
    }
    
    public void Add(T value)
    {
        _root = Add(_root, value);
    }
    private Node<T>? Add(Node<T>? n, T value)
    {
        if (n == null) return new Node<T>(value);
        if (_comparer.Compare(value, n.Value) < 0)
            n.Left = Add(n.Left, value);
        else
            n.Right = Add(n.Right, value);
        return Balance(n);
    }

    public void Remove(T value)
    {
        _root = Remove(_root, value);
    }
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
    
    private static uint Height(Node<T>? n)
    {
        return n?.Height ?? 0;
    }
    private static int BalanceFactor(Node<T>? n)
    {
        if (n == null) return 0;
        return (int) Height(n.Right) - (int) Height(n.Left);
    }
    private static void FixHeight(Node<T>? n)
    {
        if (n == null) return;
        var hl = Height(n.Left);
        var hr = Height(n.Right);
        n.Height = (hl > hr ? hl : hr) + 1;
    }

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

    private static Node<T> FindMin(Node<T> n)
    {
        while (true)
        {
            if (n.Left == null) 
                return n;
            n = n.Left;
        }
    }

    private static Node<T>? RemoveMin(Node<T> n)
    {
        if(n.Left == null)
            return n.Right;
        n.Left = RemoveMin(n.Left);
        return Balance(n);
    }
}

internal class Node<T>
{
    public uint Height;
    
    public Node<T>? Left;
    public Node<T>? Right;
    
    public T Value;

    public Node(T value)
    {
        Value = value;
    }
}