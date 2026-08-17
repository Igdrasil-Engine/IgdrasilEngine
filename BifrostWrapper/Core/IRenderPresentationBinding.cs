using IgdrasilEngine.Engine.Bifrost.Window;

namespace IgdrasilEngine.Engine.Bifrost.Core;

public interface IRenderPresentationBinding : IDisposable
{
    public RenderWindow Window { get; }
}
