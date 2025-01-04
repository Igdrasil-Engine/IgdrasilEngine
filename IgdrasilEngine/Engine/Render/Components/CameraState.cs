using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Math.Box;
using IgdrasilEngine.Engine.Math.Matrices;

namespace IgdrasilEngine.Engine.Render.Components;

[Serializable, LimitCount]
public class CameraState : Component
{
    public override Entity? Entity { get; internal set; }
    [SerializableField] [ShowInInspector] public Viewport? Viewport;
}