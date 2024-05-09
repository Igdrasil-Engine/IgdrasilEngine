using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Events;

namespace IgdrasilEngine.Engine.Components.UI;

public class Button : Component
{
    public GameEvent OnClick;
}