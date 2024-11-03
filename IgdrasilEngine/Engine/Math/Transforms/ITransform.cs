namespace IgdrasilEngine.Engine.Math.Transforms;

public interface ITransform<TInput, TOutput>
{
    public TOutput Transform(TInput input);
    public TInput Inverse(TOutput input);
}