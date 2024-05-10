using IgdrasilEngine.Editor.GUI.Inspector.FieldFactory.Variants;

namespace IgdrasilEngine.Editor.GUI.Inspector.FieldFactory;

public static class InspectorFactory
{
    static InspectorFactory()
    {
        var textInspector = new TextInspector();
        AddFactory<sbyte>(textInspector);
        AddFactory<short>(textInspector);
        AddFactory<int>(textInspector);
        AddFactory<long>(textInspector);
        
        AddFactory<byte>(textInspector);
        AddFactory<ushort>(textInspector);
        AddFactory<uint>(textInspector);
        AddFactory<ulong>(textInspector);
        
        AddFactory<float>(textInspector);
        AddFactory<double>(textInspector);
        AddFactory<string>(textInspector);
        
        
    }
    
    private static readonly Dictionary<Type, InspectorField> FieldFactories = new();
    public static void AddFactory<T>(InspectorField factory)
    {
        FieldFactories[typeof(T)] = factory;
    }

    public static InspectorField? Get(object value)
    {
        return FieldFactories.GetValueOrDefault(value.GetType());
    }
}