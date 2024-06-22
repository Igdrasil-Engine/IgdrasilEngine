using IgdrasilEngine.Engine.Math;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.SceneManagement;

namespace IgdrasilEngine.Engine.Utils;

public class HashTree2D<T> where T : ITransformable
{
    private readonly int _xSize;
    private readonly int _ySize;
    private readonly int _tableSize;
    private readonly Vector2 _cellSize;
    private readonly BranchNode _root;

    public HashTree2D(int xSize, int ySize, int tableSize, Vector2 cellSize)
    {
        _xSize = xSize;
        _ySize = ySize;
        _tableSize = tableSize;
        _cellSize = cellSize;
        _root = new BranchNode(this, null, xSize, ySize, tableSize);
    }

    public void Add(T value)
    {
        var fx = value.Position.X / _cellSize.X;
        var fy = value.Position.Y / _cellSize.Y;
        var cx = (int)fx;
        var cy = (int)fy;
        
        var dx = fx - cx;
        if (dx < 0) dx += 1;
        
        var dy = fy - cy;
        if (dy < 0) dy += 1;
        _root.Add(value, new Vector2(dx, dy));
    }
    public void Remove(T value)
    {
        var fx = value.Position.X / _cellSize.X;
        var fy = value.Position.Y / _cellSize.Y;
        var cx = (int)fx;
        var cy = (int)fy;
        _root.Remove(value, new Vector2(fx - cx, fy - cy));
    }

    public void FindNearest(Vector2 position, float radius, ref HashSet<T> result)
    {
        var completed = new HashSet<Vector2I>();
        var queue = new Queue<Vector2I>();
        queue.Enqueue(new Vector2I((int) (position.X / _cellSize.X), (int) (position.Y / _cellSize.Y)));

        while (queue.Count > 0)
        {
            var index = queue.Dequeue();
            if (!completed.Add(index)) return;
            var pos = new Vector2(index.X * _cellSize.X, index.Y * _cellSize.Y);
            if (!CircleRectIntersection(position, radius, pos, _cellSize)) return;
            _root.FindNearest(position, radius, pos, _cellSize, ref result);
            queue.Enqueue(new Vector2I(index.X + 1, index.Y));
            queue.Enqueue(new Vector2I(index.X - 1, index.Y));
            queue.Enqueue(new Vector2I(index.X, index.Y + 1));
            queue.Enqueue(new Vector2I(index.X, index.Y - 1));
        }
    }

    public HashSet<T> FindNearest(Vector2 position, float radius)
    {
        var list = new HashSet<T>();
        FindNearest(position, radius, ref list);
        return list;
    }

    private static bool CircleRectIntersection(Vector2 origin, float radius, Vector2 rect, Vector2 size)
    {
        var closest = new Vector2(
            MathF.Max(rect.X, MathF.Min(origin.X, rect.X + size.X)),
            MathF.Max(rect.Y, MathF.Min(origin.Y, rect.Y + size.Y))
        );
        return Vector2.DistanceSquared(origin, closest) < radius * radius;
    }
    
    private abstract class Node
    {
        public readonly BranchNode? Parent;
        protected readonly HashTree2D<T> Root;

        protected Node(HashTree2D<T> root, BranchNode? parent)
        {
            Parent = parent;
            Root = root;
        }

        public abstract void Add(T value, Vector2 local);
        public abstract void Remove(T value, Vector2 local);
        public abstract void FindNearest(Vector2 origin, float radius, Vector2 position, Vector2 size, ref HashSet<T> result);
    }
    private class BranchNode : Node
    {
        public readonly Node?[] Branches;
        public readonly int XSize;
        public readonly int YSize;

        public BranchNode(HashTree2D<T> root, BranchNode? parent, int xSize, int ySize, int tableSize) : base(root, parent)
        {
            XSize = xSize;
            YSize = ySize;
            Branches = new Node[tableSize];
        }

        private int GetHash(int x, int y)
        {
            var hash = (x * 17) ^ (y * 13);
            return hash % Branches.Length;
        }

        public override void Add(T value, Vector2 local)
        {
            var fx = local.X * XSize;
            var fy = local.Y * YSize;
            var cx = (int)fx;
            var cy = (int)fy;
            var index = GetHash(cx, cy);
            Branches[index] ??= new LeafNode(Root, this);
            Branches[index]!.Add(value, new Vector2(fx - cx, fy - cy));
        }

        public override void Remove(T value, Vector2 local)
        {
            var fx = local.X * XSize;
            var fy = local.Y * YSize;
            var cx = (int)fx;
            var cy = (int)fy;
            var index = GetHash(cx, cy);
            if (Branches[index] == null) return;
            Branches[index]!.Remove(value, new Vector2(fx - cx, fy - cy));
        }

        public override void FindNearest(Vector2 origin, float radius, Vector2 position, Vector2 size, ref HashSet<T> result)
        {
            var sub = new Vector2(size.X / XSize, size.Y / YSize);
            for (var y = 0; y < YSize; y++)
                for (var x = 0; x < XSize; x++)
                {
                    var branch = Branches[GetHash(x, y)];
                    if (branch == null) continue;
                    var pos = new Vector2(position.X + x * sub.X, position.Y + y * sub.Y);
                    if (!CircleRectIntersection(origin, radius, pos, sub)) continue;
                    branch.FindNearest(origin, radius, pos, sub, ref result);
                }
        }
    }
    private class LeafNode : Node
    {
        private readonly List<T> _data = new();

        public LeafNode(HashTree2D<T> root, BranchNode? parent) : base(root, parent) { }

        public override void Add(T value, Vector2 local)
        {
            _data.Add(value);
            if (Parent == null) return;
            if (_data.Count < Root._xSize * Root._ySize * 0.7f) return;
            var branches = Parent.Branches;
            for (var index = 0; index < branches.Length; index++)
            {
                if (branches[index] != this) continue;
                branches[index] = new BranchNode(Root, Parent, Root._xSize, Root._ySize, Root._tableSize);
                break;
            }
            foreach (var val in _data) Root.Add(val);
            _data.Clear();
        }

        public override void Remove(T value, Vector2 local)
        {
            _data.Remove(value);
        }

        public override void FindNearest(Vector2 origin, float radius, Vector2 position, Vector2 size, ref HashSet<T> result)
        {
            foreach (var value in _data.Where(transformable => 
                         Vector2.Distance(transformable.Position, origin) < radius))
                result.Add(value);
        }
    }
}