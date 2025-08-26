namespace IgdrasilEngine.Engine.Scripting.Modules;

public class ECSModule<T> : Module<T> where T : IModuleInterface
{
    public override string Name => "ECS";
    public override void Initialize(T moduleInterface)
    {
        
    }
}