using SFML.Window;
using YamlDotNet.Core.Tokens;

namespace IgdrasilEngine.Engine.Core.Events;

public static class Input
{
    private static readonly SortedSet<Keyboard.Key> KeysDown = new();
    private static readonly SortedSet<Keyboard.Key> KeysUp = new();
    private static readonly SortedSet<Keyboard.Key> Keys = new();
    private static readonly Dictionary<string, float> TempAxis = new();
    private static readonly Dictionary<string, float> Axis = new();
    private static readonly SortedSet<Mouse.Button> Buttons = new();
    private static readonly SortedSet<Mouse.Button> ButtonsDown = new();
    private static readonly SortedSet<Mouse.Button> ButtonsUp = new();
    
    public static float GetAxis(string type)
    {
        return Axis.TryGetValue(type, out var axis) ? axis : TempAxis.GetValueOrDefault(type);
    }
    
    public static bool GetKey(Keyboard.Key key)
    {
        return Keys.Contains(key);
    }
    public static bool GetKeyDown(Keyboard.Key key)
    {
        return KeysDown.Contains(key);
    }
    public static bool GetKeyUp(Keyboard.Key key)
    {
        return KeysUp.Contains(key);
    }
    
    public static bool GetButton(Mouse.Button button)
    {
        return Buttons.Contains(button);
    }
    public static bool GetButtonDown(Mouse.Button button)
    {
        return ButtonsDown.Contains(button);
    }
    public static bool GetButtonUp(Mouse.Button button)
    {
        return ButtonsUp.Contains(button);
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
        ButtonsDown.Clear();
        ButtonsUp.Clear();
        
        KeysDown.Clear();
        KeysUp.Clear();
        
        TempAxis.Clear();
    }


    private static void DetectKeyPressed(object? sender, KeyEventArgs e)
    {
        KeysDown.Add(e.Code);
        Keys.Add(e.Code);
    }
    private static void DetectKeyReleased(object? sender, KeyEventArgs e)
    {
        KeysUp.Add(e.Code);
        Keys.Remove(e.Code);
    }

    private static void DetectMouseMove(object? sender, MouseMoveEventArgs mouseMoveEventArgs)
    {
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
        if (Properties.TryGet<string>("MouseX", out var xPos))
            Axis[xPos] = mouseButtonEventArgs.X;
        
        if (Properties.TryGet<string>("MouseY", out var yPos))
            Axis[yPos] = mouseButtonEventArgs.Y;

        ButtonsDown.Add(mouseButtonEventArgs.Button);
        Buttons.Add(mouseButtonEventArgs.Button);
    }
    private static void DetectMouseButtonReleased(object? sender, MouseButtonEventArgs mouseButtonEventArgs)
    { 
        if (Properties.TryGet<string>("MouseX", out var xPos))
            Axis[xPos] = mouseButtonEventArgs.X;
        
        if (Properties.TryGet<string>("MouseY", out var yPos))
            Axis[yPos] = mouseButtonEventArgs.Y;
        
        ButtonsUp.Add(mouseButtonEventArgs.Button);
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