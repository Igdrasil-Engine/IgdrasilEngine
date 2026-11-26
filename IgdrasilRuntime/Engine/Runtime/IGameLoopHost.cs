using IgdrasilEngine.Engine.Bifrost.Forge;
using IgdrasilEngine.Engine.SceneManagement;

namespace IgdrasilEngine.Engine.Runtime;

// Internal test seam: the public application owns scheduling/lifecycle; a host owns the native window.
internal interface IGameLoopHost : IDisposable
{
    ForgeContext Context { get; }
    ForgeWindow Window { get; }
    void Initialize();
    bool PumpEvents();
    bool Render(Scene? scene, float delta, Action<ForgeFrame, float>? rendering);
}
