using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;

namespace IgdrasilEngine.Engine.Math.Curves;

public abstract class Curve<TOut, TPoint, TTime>
{
    [SerializableField, ShowInInspector] protected readonly List<TPoint> Points;

    protected Curve()
    {
        Points = new List<TPoint>();
    }
    protected Curve(IEnumerable<TPoint> points)
    {
        Points = new List<TPoint>(points);
    }
    

    public int Count => Points.Count;
    public TPoint this[int index] => Points[index];

    public virtual void Add(TPoint point)
    {
        Points.Add(point);
    }

    public virtual void Remove(TPoint point)
    {
        Points.Remove(point);
    }
    public virtual void Remove(int index)
    {
        Points.RemoveAt(index);
    }
    public abstract TOut Compute(TTime t);
}