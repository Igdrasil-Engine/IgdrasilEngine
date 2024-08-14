namespace IgdrasilEngine.Engine.Input;

public interface IBinding
{
    public event Action<object?>? Changed;
}