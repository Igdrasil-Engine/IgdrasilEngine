namespace IgdrasilEngine.Engine;

public class GameObject
{
    public Guid GUID { get; set; }

    public GameObject()
    {
        GUID = GUID = Guid.NewGuid();
    }
    public GameObject(Guid GUID)
    {
        this.GUID = GUID;
    }
}