using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.Render.Structures;

namespace IgdrasilEngine.Engine.Render.Components;

[Serializable]
public class CameraState : Component
{
    public override Entity? Entity { get; protected  set; }
    [SerializableField, ShowInInspector] public Vector4 BackgroundColor = Colors.Black;
    [SerializableField, ShowInInspector] public Viewport? Viewport;
    [SerializableField, ShowInInspector] public RenderTexture? Texture;
}