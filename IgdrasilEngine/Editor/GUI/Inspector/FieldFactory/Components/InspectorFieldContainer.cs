using System.Reflection;
using IgdrasilEngine.Engine.ECS;

namespace IgdrasilEngine.Editor.GUI.Inspector.FieldFactory.Components;

public class InspectorFieldContainer : Component
{
    public readonly object Object;
    public readonly FieldInfo Info;

    public InspectorFieldContainer(object obj, FieldInfo info)
    {
        Object = obj;
        Info = info;
    }
}