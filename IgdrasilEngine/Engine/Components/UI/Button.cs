using IgdrasilEngine.Engine.Core.ECS;
using IgdrasilEngine.Engine.Core.Events;

namespace IgdrasilEngine.Engine.Components.UI;

public class Button : Component
{
    public GameEvent OnClick;
}