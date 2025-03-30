namespace IgdrasilEngine.Engine.AstraBaker.Bakery;

public interface IBakery<in TI, out TO>
{
    public void Bake(TI value, string path);
    public TO Load(string path);
}