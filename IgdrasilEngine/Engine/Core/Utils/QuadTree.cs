using OpenTK.Mathematics;


namespace IgdrasilEngine.Engine.Utils;

public class QuadTree<T>
{
    protected readonly Vector2 _pos;
    protected readonly float _size;
    public readonly List<T> Components = new();
    
    private readonly QuadTree<T>?[] _branches = new QuadTree<T>?[4];

    public QuadTree(Vector2 pos, float size)
    {
        _pos = pos;
        _size = size;
    }
    
    public virtual QuadTree<T>? Add(Vector2 position)
    {
        var cords = (position - _pos) * 2 / _size;
        var x = (int)cords.X;
        var y = (int)cords.Y;
        if (x is < 0 or > 1 || y is < 0 or > 1) return null;
        
        var half = _size * 0.5f;
        var branch = new QuadTree<T>(_pos + new Vector2(x * half, y * half), half);
        _branches[x + y * 2] = branch;
        return branch;
    }
    
    public virtual QuadTree<T>? Get(Vector2 position)
    {
        var cords = (position - _pos) * 2 / _size;
        var x = (int)cords.X;
        var y = (int)cords.Y;
        if (x is < 0 or > 1 || y is < 0 or > 1) return null;
        return _branches[x + y * 2];
    }
    
    public virtual QuadTree<T>? Remove(Vector2 position)
    {
        var cords = (position - _pos) * 2 / _size;
        var x = (int)cords.X;
        var y = (int)cords.Y;
        if (x is < 0 or > 1 || y is < 0 or > 1) return null;
        
        var branch = _branches[x + y * 2];
        _branches[x + y * 2] = null;
        return branch;
    }
}