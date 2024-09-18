namespace IgdrasilEngine.Engine.Math.Noises;

public interface INoise<in TIn, out TOut> where TIn : struct where TOut : struct 
{
    public TOut Generate(TIn value);
}