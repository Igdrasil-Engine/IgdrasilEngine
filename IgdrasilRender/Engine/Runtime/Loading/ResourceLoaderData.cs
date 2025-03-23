using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilEngine.Engine.ECS;

namespace IgdrasilEngine.Engine.Runtime.Loading;

public class ResourceLoaderData<T> : Component
{
    [SerializableField, ShowInInspector] public string ResourcePath { get; set; }
    [SerializableField, ShowInInspector] public GameEvent<T> OnLoad { get; private set; } = new();
    [SerializableField, ShowInInspector] public bool DestroyAfterLoad { get; set; } = true;
}