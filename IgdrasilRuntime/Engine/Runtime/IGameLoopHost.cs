using IgdrasilEngine.Engine.Bifrost.Forge;
using IgdrasilEngine.Engine.SceneManagement;
using IgdrasilEngine.Engine.Input.Sources;

namespace IgdrasilEngine.Engine.Runtime;

// Internal test seam: the public application owns scheduling/lifecycle; a host owns the native window.
internal interface IGameLoopHost : IDisposable
{
    ForgeContext Context { get; }
    ForgeWindow Window { get; }
    IInputSource InputSource { get; }
    void Initialize();
    bool PumpEvents();
    bool Render(Scene? scene, float delta, Action<ForgeFrame, float>? rendering);
}
