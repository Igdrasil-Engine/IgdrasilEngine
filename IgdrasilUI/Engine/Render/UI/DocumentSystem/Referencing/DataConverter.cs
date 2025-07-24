namespace IgdrasilEngine.Engine.Render.UI.DocumentSystem.Referencing;

public abstract class DataConverter<TInput, TOutput>(DataSource<TInput> source) : DataSource<TOutput>
{
    public DataSource<TInput> Source { get; set; } = source;

    public override TOutput? Value
    {
        get => Convert(Source.Value);
        set => Source.Value = Convert(value);
    }
    public abstract TOutput? Convert(TInput? input);
    public abstract TInput? Convert(TOutput? input);
}