using IgdrasilEngine.Engine.Bifrost.Window;

namespace IgdrasilEngine.Engine.Bifrost.Core;

public interface IRenderPresentationContext : IDisposable
{
    public RenderWindow Window { get; }

    public void Invalidate();
}
