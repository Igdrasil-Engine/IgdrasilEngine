using IgdrasilEngine.Engine.Utils.Compilation;

namespace IgdrasilEngine.Engine.Render.UI.DocumentSystem.Referencing;

public class DataProcessor<T>
{
    public T? Process(params DataSource<T>[] sources)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<DataSource<T>> ExtractSources(T? value)
    {
        throw new NotImplementedException();
    }
    
}