namespace IgdrasilEngine.Engine.Mathematics.Operators;

public interface IOperator<TIn, in TData, out TOut> where TIn : struct where TData : struct where TOut : struct
{
    public TOut Apply(TIn position, Func<TIn, TData> selector);
}