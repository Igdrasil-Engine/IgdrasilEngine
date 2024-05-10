using System.Reflection;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.SceneManagement;
using SFML.System;
using Transform = IgdrasilEngine.Engine.Objects.Components.Transform;

namespace IgdrasilEngine.Editor.GUI.Inspector.FieldFactory;

public abstract class InspectorField
{
    public abstract Collection Generate(object obj, FieldInfo field, 
        Transform parent, float position, float width, bool editable);
    public abstract float Size(bool editable);
}