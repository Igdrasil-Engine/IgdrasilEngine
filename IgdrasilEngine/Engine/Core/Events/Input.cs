using IgdrasilEngine.Engine.Graphics;
using SFML.Graphics;
using SFML.System;
using SFML.Window;

namespace IgdrasilEngine.Engine.Events;

public static class Input
{
    private static Keyboard.Key? _keyDown;
    private static Keyboard.Key? _keyUp;
    private static readonly SortedSet<Keyboard.Key> Keys = new();
    private static Keyboard.Key? _key;
    
    private static readonly Dictionary<string, float> TempAxis = new();
    private static readonly Dictionary<string, float> Axis = new();
    
    private static Mouse.Button? _buttonDown;
    private static Mouse.Button? _buttonUp;
    private static readonly SortedSet<Mouse.Button> Buttons = new();
    public static bool System { get; private set; }
    public static bool Alt { get; private set; }
    public static bool Control { get; private set; }
    public static bool Shift { get; private set; }
    
    public static float GetAxis(string type)
    {
        return Axis.TryGetValue(type, out var axis) ? axis : TempAxis.GetValueOrDefault(type);
    }
    
    public static bool GetKey(Keyboard.Key key)
    {
        return Keys.Contains(key);
    }
    public static Keyboard.Key? GetKey()
    {
        return _key;
    }
    public static char GetKeyChar()
    {
        return _key switch
        {
            Keyboard.Key.Enter => '\n',
            Keyboard.Key.Tab => '\t',
            Keyboard.Key.Space => ' ',
            >= Keyboard.Key.A and <= Keyboard.Key.Z => (char)(_key - Keyboard.Key.A + 'a'),
            _ => default
        };
    }
    public static bool IsCharKey()
    {
        return _key is >= Keyboard.Key.A and <= Keyboard.Key.Z;
    }
    public static bool GetKeyDown(Keyboard.Key key)
    {
        return _keyDown == key;
    }
    public static bool GetKeyUp(Keyboard.Key key)
    {
        return _keyUp == key;
    }
    
    public static bool GetButton(Mouse.Button button)
    {
        return Buttons.Contains(button);
    }
    public static bool GetButtonDown(Mouse.Button button)
    {
        return _buttonDown == button;
    }
    public static bool GetButtonUp(Mouse.Button button)
    {
        return _buttonUp == button;
    }
    
    
    internal static void Initialize()
    {
        var window = IgdrasilEngine.GetWindow();
        if (window == null) return;
        window.KeyPressed += DetectKeyPressed;
        window.KeyReleased += DetectKeyReleased;
        
        window.MouseMoved += DetectMouseMove;
        window.MouseWheelScrolled += DetectMouseWheelScrolled;
        window.MouseButtonPressed += DetectMouseButtonPressed;
        window.MouseButtonReleased += DetectMouseButtonReleased;
        
        
        window.JoystickConnected += DetectJoystickConnection;
        window.JoystickDisconnected += DetectJoystickDisconnection;
        window.JoystickMoved += DetectJoystickMoved;
        window.JoystickButtonPressed += DetectJoystickButtonPressed;
        window.JoystickButtonReleased += DetectJoystickButtonReleased;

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
    private static void DetectKeyPressed(object? sender, KeyEventArgs e)
    {
        System = e.System;
        Alt = e.Alt;
        Control = e.Control;
        Shift = e.Shift;
        _key = e.Code;
        
        if (Keys.Contains(e.Code)) return;
        _keyDown = e.Code;
        Keys.Add(e.Code);
    }
    private static void DetectKeyReleased(object? sender, KeyEventArgs e)
    {
        _keyUp = e.Code;
        Keys.Remove(e.Code);
    }

    private static void DetectMouseMove(object? sender, MouseMoveEventArgs mouseMoveEventArgs)
    {
        var window = IgdrasilEngine.GetRenderWindow();
        if (window != null)
        {
            var coords = window.MapPixelToCoords(
                new Vector2i(mouseMoveEventArgs.X, mouseMoveEventArgs.Y));
            if (Properties.TryGet<string>("ScreenX", out var xScreen))
                Axis[xScreen] = coords.X;
            
            if (Properties.TryGet<string>("ScreenY", out var yScreen))
                Axis[yScreen] = coords.Y;
        }

        if (Properties.TryGet<string>("MouseX", out var xPos))
        {
            var prev = Axis.GetValueOrDefault(xPos);
            Axis[xPos] = mouseMoveEventArgs.X;

            if (!Properties.TryGet<string>("MouseXDelta", out var xDelta)) return;
            TempAxis[xDelta] = mouseMoveEventArgs.X - prev;
        }
        if (Properties.TryGet<string>("MouseY", out var yPos))
        {
            var prev = Axis.GetValueOrDefault(yPos);
            Axis[yPos] = mouseMoveEventArgs.Y;

            if (!Properties.TryGet<string>("MouseYDelta", out var yDelta)) return;
            TempAxis[yDelta] = mouseMoveEventArgs.Y - prev;
        }
    }
    private static void DetectMouseWheelScrolled(object? sender, MouseWheelScrollEventArgs e)
    {
        switch (e.Wheel)
        {
            case Mouse.Wheel.VerticalWheel:
                if (Properties.TryGet<string>("MouseWheelYDelta", out var yDelta))
                    TempAxis[yDelta] = e.Delta;
                break;
            case Mouse.Wheel.HorizontalWheel:
                if (Properties.TryGet<string>("MouseWheelXDelta", out var xDelta))
                    TempAxis[xDelta] = e.Delta;
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }
    private static void DetectMouseButtonPressed(object? sender, MouseButtonEventArgs mouseButtonEventArgs)
    {
        if (Buttons.Contains(mouseButtonEventArgs.Button)) return;
        
        var window = IgdrasilEngine.GetRenderWindow();
        if (window != null)
        {
            var coords = window.MapPixelToCoords(
                new Vector2i(mouseButtonEventArgs.X, mouseButtonEventArgs.Y));
            if (Properties.TryGet<string>("ScreenX", out var xScreen))
                Axis[xScreen] = coords.X;
            
            if (Properties.TryGet<string>("ScreenY", out var yScreen))
                Axis[yScreen] = coords.Y;
        }
        
        if (Properties.TryGet<string>("MouseX", out var xPos))
            Axis[xPos] = mouseButtonEventArgs.X;
        
        if (Properties.TryGet<string>("MouseY", out var yPos))
            Axis[yPos] = mouseButtonEventArgs.Y;

        _buttonDown = mouseButtonEventArgs.Button;
        Buttons.Add(mouseButtonEventArgs.Button);
    }
    private static void DetectMouseButtonReleased(object? sender, MouseButtonEventArgs mouseButtonEventArgs)
    { 
        var window = IgdrasilEngine.GetRenderWindow();
        if (window != null)
        {
            var coords = window.MapPixelToCoords(
                new Vector2i(mouseButtonEventArgs.X, mouseButtonEventArgs.Y));
            if (Properties.TryGet<string>("ScreenX", out var xScreen))
                Axis[xScreen] = coords.X;
            
            if (Properties.TryGet<string>("ScreenY", out var yScreen))
                Axis[yScreen] = coords.Y;
        }
        
        if (Properties.TryGet<string>("MouseX", out var xPos))
            Axis[xPos] = mouseButtonEventArgs.X;
        
        if (Properties.TryGet<string>("MouseY", out var yPos))
            Axis[yPos] = mouseButtonEventArgs.Y;
        
        _buttonUp = mouseButtonEventArgs.Button;
        Buttons.Remove(mouseButtonEventArgs.Button);
    }
    
    private static void DetectJoystickConnection(object? sender, JoystickConnectEventArgs e)
    {
        // TODO: Implement Method
    }

    private static void DetectJoystickDisconnection(object? sender, JoystickConnectEventArgs e)
    {
        // TODO: Implement Method
    }

    private static void DetectJoystickMoved(object? sender, JoystickMoveEventArgs e)
    {
        // TODO: Implement Method
    }

    private static void DetectJoystickButtonPressed(object? sender, JoystickButtonEventArgs e)
    {
        // TODO: Implement Method
    }

    private static void DetectJoystickButtonReleased(object? sender, JoystickButtonEventArgs e)
    {
        // TODO: Implement Method
    }
    
}