using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.ECS;

namespace IgdrasilEngine.Engine.Audio.Components;

public class AudioListenerData : Component
{
    public override Entity? Entity { get; internal set; }
    [SerializableField] public float ZIndex = 0;
    // TODO: Audio Listener
}