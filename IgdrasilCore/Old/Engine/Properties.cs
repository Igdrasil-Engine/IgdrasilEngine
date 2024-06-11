namespace IgdrasilEngine.Engine;

public static class Properties
{
    private static readonly Dictionary<string, object> _properties = new();

    static Properties()
    {
        Set<string>("ScreenX", "ScreenX");
        Set<string>("ScreenY", "ScreenY");
        
        Set<string>("MouseX", "X");
        Set<string>("MouseXDelta", "dX");
        Set<string>("MouseY", "Y");
        Set<string>("MouseYDelta", "dY");
        Set<string>("MouseWheelXDelta", "WheelHorizontal");
        Set<string>("MouseWheelYDelta", "Wheel");
        Set<string>("StandardFont", "StandardFont"); // Standard font name
        Set("StartSceneID", 0);
    }

    internal static void Set<T>(string key, T value)
    {
        if (value == null) return;
        _properties.Add(key, value);
    }
    
    public static T? Get<T>(string key)
    {
        return _properties.TryGetValue(key, out var value) ? (T) value : default;
    }
    public static bool TryGet<T>(string key, out T value)
    {
        if (_properties.TryGetValue(key, out var val) && val is T typed)
        {
            value = typed;
            return true;
        }
        
        value = default;
        return false;
    }
}