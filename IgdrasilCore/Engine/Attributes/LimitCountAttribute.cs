namespace IgdrasilEngine.Engine.Attributes;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface)]
public class LimitCountAttribute(int count = 1) : Attribute
{
    public int Count { get; } = count;
}