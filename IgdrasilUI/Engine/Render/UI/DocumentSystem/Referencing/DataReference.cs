namespace IgdrasilEngine.Engine.Render.UI.DocumentSystem.Referencing;

public class DataReference<T>(DataProcessor<T>? processor, params DataSource<T>[] sources) : DataSource<T>
{
    public List<DataSource<T>> Sources { get; } = [..sources];
    public DataProcessor<T>? Processor { get; set; } = processor;

    public override T? Value
    {
        get
        {
            if (Processor != null) return Processor.Process(sources);
            var source = Sources.FirstOrDefault();
            return source != null ? source.Value : default;
        }
        set
        {
            Sources.Clear();
            if (Processor != null)
                Sources.AddRange(Processor.ExtractSources(value));
        }
    }
}