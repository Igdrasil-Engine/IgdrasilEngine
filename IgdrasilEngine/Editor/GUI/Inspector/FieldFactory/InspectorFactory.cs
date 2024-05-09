namespace IgdrasilEngine.Editor.GUI.Inspector.FieldFactory;

public static class InspectorFactory
{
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