namespace IgdrasilEngine.Engine.Graphics;

public abstract class GraphicsLoadingTask
{
    public bool Loaded { get; private set; }

    public void Load()
    {
        OnLoad();
        Loaded = true;
    }
    public void Unload()
    {
        Loaded = false;
        OnUnload();
    }
    protected abstract void OnLoad();
    protected abstract void OnUnload();
}