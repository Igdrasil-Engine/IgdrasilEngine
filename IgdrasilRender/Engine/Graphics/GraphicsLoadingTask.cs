namespace IgdrasilEngine.Engine.Graphics;

public abstract class GraphicsLoadingTask
{
    public bool Loaded { get; private set; }

    public void Load()
    {
        if (Loaded) return;
        OnLoad();
        Loaded = true;
    }
    public void Unload()
    {
        if (!Loaded) return;
        Loaded = false;
        OnUnload();
    }
    protected abstract void OnLoad();
    protected abstract void OnUnload();
}