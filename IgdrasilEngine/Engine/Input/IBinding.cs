using Silk.NET.Input;

namespace IgdrasilEngine.Engine.Input;

public interface IBinding
{
    public event Action<IInputDevice, object?>? Changed;
}