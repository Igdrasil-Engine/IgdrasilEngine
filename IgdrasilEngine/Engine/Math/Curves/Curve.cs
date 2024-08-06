namespace IgdrasilEngine.Engine.Math.Curves;

public abstract class Curve<TOut, TPoint>
{
    private List<TPoint> _points;

    public int Count => _points.Count;
    public TPoint this[int index] => _points[index];

    public void Add(TPoint point)
    {
        _points.Add(point);
    }

    public void Remove(TPoint point)
    {
        _points.Remove(point);
    }
    public void Remove(int index)
    {
        _points.RemoveAt(index);
    }
    public abstract TOut Compute(float t);
}