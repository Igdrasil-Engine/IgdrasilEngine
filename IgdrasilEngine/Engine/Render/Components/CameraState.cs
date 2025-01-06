using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Graphics.Core;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Render.Structures;

namespace IgdrasilEngine.Engine.Render.Components;

[Serializable]
public class CameraState : Component
{
    public override Entity? Entity { get; internal set; }
    [SerializableField, ShowInInspector] public Viewport? Viewport;
    [SerializableField, ShowInInspector] public RenderTexture? Texture;
}