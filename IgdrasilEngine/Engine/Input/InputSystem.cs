using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Graphics;
using IgdrasilEngine.Engine.Math.Vectors;
using Silk.NET.Input;

namespace IgdrasilEngine.Engine.Input;

public class InputSystem
{
    private static IInputContext _cotext = null!;
    private static readonly List<IGamepad> GamepadsList = new();
    private static readonly List<IJoystick> JoysticksList = new();
    private static readonly List<IKeyboard> KeyboardsList = new();
    private static readonly List<IMouse> MiceList = new();
    private static readonly List<IInputDevice> OtherDevicesList = new();

    protected internal static IReadOnlyList<IGamepad> Gamepads => GamepadsList;
    protected internal static IReadOnlyList<IJoystick> Joysticks => JoysticksList;
    protected internal static IReadOnlyList<IKeyboard> Keyboards => KeyboardsList;
    protected internal static IReadOnlyList<IMouse> Mice => MiceList;
    protected internal static IReadOnlyList<IInputDevice> OtherDevices => OtherDevicesList;
    protected internal static event Action? Update;
    private static InputSystem? _activeInputSystem = null;
    
    public static event Action<IInputDevice>? DeviceConnected;
    public static event Action<IInputDevice>? DeviceDisconnected;
    public static string? CurrentMapping { get; set; } = null;

    public static InputSystem? ActiveInputSystem
    {
        get => _activeInputSystem;
        set
        {
            InputSystemChangingStarted?.Invoke(_activeInputSystem);
            _activeInputSystem = value;
            InputSystemChangingCompleted?.Invoke(_activeInputSystem);
        }
    }
    public static event Action<InputSystem?>? InputSystemChangingStarted;
    public static event Action<InputSystem?>? InputSystemChangingCompleted;

    public static void Initialize(GameWindow window)
    {
        _cotext = window.Window.CreateInput();
        _cotext.ConnectionChanged += OnConnectionChanged;
    }

    public static void UpdateSystem()
    {
        Update?.Invoke();
    }

    private static void OnConnectionChanged(IInputDevice device, bool connected)
    {
        if (connected)
            DeviceConnected?.Invoke(device);
        else
        {
            switch (device)
            {
                case IGamepad gamepad:
                    GamepadsList.Remove(gamepad);
                    break;
                case IJoystick joystick:
                    JoysticksList.Remove(joystick);
                    break;
                case IKeyboard keyboard:
                    KeyboardsList.Remove(keyboard);
                    break;
                case IMouse mouse:
                    MiceList.Remove(mouse);
                    break;
                default:
                    OtherDevicesList.Remove(device);
                    break;
            }
            DeviceDisconnected?.Invoke(device);
        }
    }

    public static int GamepadCount => _cotext.Gamepads.Count;
    public static string GetGamepadName(int index)
    {
        return _cotext.Gamepads[index].Name;
    }
    public static void SelectGamepad(int index)
    {
        GamepadsList.Add(_cotext.Gamepads[index]);
    }
    public static void DeselectGamepad(int index)
    {
        GamepadsList.Remove(_cotext.Gamepads[index]);
    }

    public static int JoystickCount => _cotext.Joysticks.Count;
    public static string GetJoystickName(int index)
    {
        return _cotext.Joysticks[index].Name;
    }
    public static void SelectJoystick(int index)
    {
        JoysticksList.Add(_cotext.Joysticks[index]);
    }
    public static void DeselectJoystick(int index)
    {
        JoysticksList.Remove(_cotext.Joysticks[index]);
    }
    
    public static int KeyboardCount => _cotext.Keyboards.Count;
    public static string GetKeyboardName(int index)
    {
        return _cotext.Keyboards[index].Name;
    }
    public static void SelectKeyboard(int index)
    {
        KeyboardsList.Add(_cotext.Keyboards[index]);
    }
    public static void DeselectKeyboard(int index)
    {
        KeyboardsList.Remove(_cotext.Keyboards[index]);
    }
    
    public static int MouseCount => _cotext.Mice.Count;
    public static string GetMouseName(int index)
    {
        return _cotext.Mice[index].Name;
    }
    public static void SelectMouse(int index)
    {
        MiceList.Add(_cotext.Mice[index]);
    }
    public static void DeselectMouse(int index)
    {
        MiceList.Remove(_cotext.Mice[index]);
    }
    
    public static int OtherDeviceCount => _cotext.OtherDevices.Count;
    public static string GetOtherDeviceName(int index)
    {
        return _cotext.OtherDevices[index].Name;
    }
    public static void SelectOtherDevice(int index)
    {
        OtherDevicesList.Add(_cotext.OtherDevices[index]);
    }
    public static void DeselectOtherDevice(int index)
    {
        OtherDevicesList.Remove(_cotext.OtherDevices[index]);
    }
    

    [SerializableField] private readonly Dictionary<string, IAction> _actions = new();
    public Vector2 ScreenPosition { get; private set; } = Vector2.Zero;

    public InputSystem()
    {
        
    }

    public void AddAction(string name, IAction action)
    {
        _actions[name] = action;
    }
    public IAction this[string name] => _actions[name];

    public bool IsActionPerforming(string name)
    {
        return _actions.TryGetValue(name, out var action) && action.IsPerforming();
    }
}