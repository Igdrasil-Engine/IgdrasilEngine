using System.Reflection;
using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Editor.GUI.Inspector.FieldFactory;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.SceneManagement;
using Transform = IgdrasilEngine.Engine.Objects.Components.Transform;

namespace IgdrasilEngine.Editor.GUI.Inspector;

public class InspectorData : Component
{
    private object? _object;

    public object? Object
    {
        get => _object;
        set
        {
            if (_object == value) return;
            _object = value;
            if (_object == null)
            {
                InspectorFields = null;
                Updated = true;
                return;
            }
            InspectorFields = _object.GetType().GetFields().Where(field => 
                Attribute.IsDefined(field, typeof(ShowInInspectorAttribute))).ToArray();
            Updated = true;
        }
    }

    internal bool Updated;
    public FieldInfo[]? InspectorFields { get; private set; }
    [EditInInspector] public Collection InspectorRoot;
    [EditInInspector] public float LenBetweenFields = 1;
    [EditInInspector] public float SpaceLen = 3;
}