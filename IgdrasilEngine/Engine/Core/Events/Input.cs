using OpenTK.Windowing.Common;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace IgdrasilEngine.Engine.Events;

public static class Input
{
    private static Keys? _keyDown;
    private static Keys? _keyUp;
    private static readonly SortedSet<Keys> ActiveKeys = new();
    private static Keys? _key;
    
    private static readonly Dictionary<string, float> TempAxis = new();
    private static readonly Dictionary<string, float> Axis = new();
    
    private static MouseButton? _buttonDown;
    private static MouseButton? _buttonUp;
    private static readonly SortedSet<MouseButton> ActiveButtons = new();
    public static bool System { get; private set; }
    public static bool Alt { get; private set; }
    public static bool Control { get; private set; }
    public static bool Shift { get; private set; }
    
    
    
    
    internal static void Initialize()
    {
        var window = IgdrasilEngine.GetWindow();
        if (window == null) return;
        window.KeyDown += DetectKeyPressed;
        window.KeyUp += DetectKeyReleased;
        
        window.MouseMove += DetectMouseMove;
        window.MouseWheel += DetectMouseWheelScrolled;
        window.MouseDown += DetectMouseButtonPressed;
        window.MouseUp += DetectMouseButtonReleased;
        
        
        window.JoystickConnected += DetectJoystickConnection;
        // window.JoystickDisconnected += DetectJoystickDisconnection;
        // window.JoystickMoved += DetectJoystickMoved;
        // window.JoystickButtonPressed += DetectJoystickButtonPressed;
        // window.JoystickButtonReleased += DetectJoystickButtonReleased;

    }
    
    internal static void AfterUpdate()
    {
        _buttonDown = null;
        _buttonUp = null;
        
        _keyDown = null;
        _keyUp = null;
        
        _key = null;
        
        TempAxis.Clear();
        
        System = false;
        Alt = false;
        Control = false;
        Shift = false;
    }
    
    public static float GetAxis(string type)
    {
        return Axis.TryGetValue(type, out var axis) ? axis : TempAxis.GetValueOrDefault(type);
    }
    
    public static bool GetKey(Keys key)
    {
        return ActiveKeys.Contains(key);
    }
    public static Keys? GetKey()
    {
        return _key;
    }
    public static char GetKeyChar()
    {
        return _key switch
        {
            Keys.Enter => '\n',
            Keys.Tab => '\t',
            Keys.Space => ' ',
            >= Keys.A and <= Keys.Z => (char)(_key - Keys.A + 'a'),
            _ => default
        };
    }
    public static bool IsCharKey()
    {
        return _key is >= Keys.A and <= Keys.Z;
    }
    public static bool GetKeyDown(Keys key)
    {
        return _keyDown == key;
    }
    public static bool GetKeyUp(Keys key)
    {
        return _keyUp == key;
    }
    
    public static bool GetButton(MouseButton button)
    {
        return ActiveButtons.Contains(button);
    }
    public static bool GetButtonDown(MouseButton button)
    {
        return _buttonDown == button;
    }
    public static bool GetButtonUp(MouseButton button)
    {
        return _buttonUp == button;
    }
    private static void DetectKeyPressed(KeyboardKeyEventArgs e)
    {
        System = e.Command;
        Alt = e.Alt;
        Control = e.Control;
        Shift = e.Shift;
        _key = e.Key;
        
        if (ActiveKeys.Contains(e.Key)) return;
        _keyDown = e.Key;
        ActiveKeys.Add(e.Key);
    }
    private static void DetectKeyReleased(KeyboardKeyEventArgs e)
    {
        _keyUp = e.Key;
        ActiveKeys.Remove(e.Key);
    }

    private static void DetectMouseMove(MouseMoveEventArgs e)
    {
        var window = IgdrasilEngine.GetRenderWindow();
        if (window != null)
        {
            // TODO: Rewrite to remapper
            // var coords = window.MapPixelToCoords(
            //     new Vector2i(mouseMoveEventArgs.X, mouseMoveEventArgs.Y));
            // if (Properties.TryGet<string>("ScreenX", out var xScreen))
            //     Axis[xScreen] = coords.X;
            //
            // if (Properties.TryGet<string>("ScreenY", out var yScreen))
            //     Axis[yScreen] = coords.Y;
        }

        if (Properties.TryGet<string>("MouseX", out var xPos))
        {
            var prev = Axis.GetValueOrDefault(xPos);
            Axis[xPos] = e.X;

            if (!Properties.TryGet<string>("MouseXDelta", out var xDelta)) return;
            TempAxis[xDelta] = e.X - prev;
        }
        if (Properties.TryGet<string>("MouseY", out var yPos))
        {
            var prev = Axis.GetValueOrDefault(yPos);
            Axis[yPos] = e.Y;

            if (!Properties.TryGet<string>("MouseYDelta", out var yDelta)) return;
            TempAxis[yDelta] = e.Y - prev;
        }
    }
    private static void DetectMouseWheelScrolled(MouseWheelEventArgs e)
    {
        
        if (Properties.TryGet<string>("MouseWheelYDelta", out var yDelta))
            TempAxis[yDelta] = e.OffsetY;
        
        if (Properties.TryGet<string>("MouseWheelXDelta", out var xDelta))
            TempAxis[xDelta] = e.OffsetX;
    }
    private static void DetectMouseButtonPressed(MouseButtonEventArgs e)
    {
        if (ActiveButtons.Contains(e.Button)) return;
        _buttonDown = e.Button;
        ActiveButtons.Add(e.Button);
    }
    private static void DetectMouseButtonReleased(MouseButtonEventArgs e)
    { 
        _buttonUp = e.Button;
        ActiveButtons.Remove(e.Button);
    }
    
    private static void DetectJoystickConnection(JoystickEventArgs e)
    {
        // TODO: Implement Method
    }

    // private static void DetectJoystickDisconnection(object? sender, JoystickConnectEventArgs e)
    // {
    //     // TODO: Implement Method
    // }
    //
    // private static void DetectJoystickMoved(object? sender, JoystickMoveEventArgs e)
    // {
    //     // TODO: Implement Method
    // }
    //
    // private static void DetectJoystickButtonPressed(object? sender, JoystickButtonEventArgs e)
    // {
    //     // TODO: Implement Method
    // }
    //
    // private static void DetectJoystickButtonReleased(object? sender, JoystickButtonEventArgs e)
    // {
    //     // TODO: Implement Method
    // }
    
}