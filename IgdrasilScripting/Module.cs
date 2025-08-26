namespace IgdrasilEngine.Engine.Scripting;

public abstract class Module<TInterface> where TInterface : IModuleInterface
{
    public abstract string Name { get; }
    public abstract void Initialize(TInterface moduleInterface);
}