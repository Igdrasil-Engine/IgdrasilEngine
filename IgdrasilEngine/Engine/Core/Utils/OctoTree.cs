using OpenTK.Mathematics;

namespace IgdrasilEngine.Engine.Utils;

public class OctoTree<T>
{
    private readonly Vector3 _pos;
    private readonly float _size;
    private readonly OctoTree<T>?[] _branches = new OctoTree<T>?[8];
    public readonly List<T> Components = new();

    public OctoTree(Vector3 pos, float size)
    {
        _pos = pos;
        _size = size;
    }

    public virtual OctoTree<T>? Add(Vector3 position)
    {
        var cords = (position - _pos) * 2 / _size;
        var x = (int)cords.X;
        var y = (int)cords.Y;
        var z = (int)cords.Z;
        if (x is < 0 or > 1 || y is < 0 or > 1 || z is < 0 or > 1) return null;
        
        var half = _size * 0.5f;
        var branch = new OctoTree<T>(_pos + new Vector3(x * half, y * half, z * half), half);
        _branches[x + y * 2 + z * 4] = branch;
        return branch;
    }
    
    public virtual OctoTree<T>? Get(Vector3 position)
    {
        var cords = (position - _pos) * 2 / _size;
        var x = (int)cords.X;
        var y = (int)cords.Y;
        var z = (int)cords.Z;
        if (x is < 0 or > 1 || y is < 0 or > 1 || z is < 0 or > 1) return null;
        return _branches[x + y * 2 + z * 4];
    }
    
    public virtual OctoTree<T>? Remove(Vector3 position)
    {
        var cords = (position - _pos) * 2 / _size;
        var x = (int)cords.X;
        var y = (int)cords.Y;
        var z = (int)cords.Z;
        if (x is < 0 or > 1 || y is < 0 or > 1 || z is < 0 or > 1) return null;
        var index = x + y * 2 + z * 4;
        var branch = _branches[index];
        _branches[index] = null;
        return branch;
    }
}