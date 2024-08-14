using IgdrasilEngine.Editor.Attributes;
using IgdrasilEngine.Engine.Graphics;
using Silk.NET.Input;

namespace IgdrasilEngine.Engine.Input;

public class InputSystem
{
    private static IInputContext _cotext = null!;
    private static List<IGamepad> _gamepads = new();
    private static List<IJoystick> _joysticks = new();
    private static List<IKeyboard> _keyboards = new();
    private static List<IMouse> _mice = new();
    private static List<IInputDevice> _otherDevices = new();

    internal static IReadOnlyList<IGamepad> Gamepads => _gamepads;
    internal static IReadOnlyList<IJoystick> Joysticks => _joysticks;
    internal static IReadOnlyList<IKeyboard> Keyboards => _keyboards;
    internal static IReadOnlyList<IMouse> Mice => _mice;
    internal static IReadOnlyList<IInputDevice> OtherDevices => _otherDevices;
    internal static event Action? Update;
    
    public static event Action<IInputDevice>? DeviceConnected;
    public static event Action<IInputDevice>? DeviceDisconnected;
    public static string? CurrentMapping { get; set; } = null;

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
                    _gamepads.Remove(gamepad);
                    break;
                case IJoystick joystick:
                    _joysticks.Remove(joystick);
                    break;
                case IKeyboard keyboard:
                    _keyboards.Remove(keyboard);
                    break;
                case IMouse mouse:
                    _mice.Remove(mouse);
                    break;
                default:
                    _otherDevices.Remove(device);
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
        _gamepads.Add(_cotext.Gamepads[index]);
    }
    public static void DeselectGamepad(int index)
    {
        _gamepads.Remove(_cotext.Gamepads[index]);
    }

    public static int JoystickCount => _cotext.Joysticks.Count;
    public static string GetJoystickName(int index)
    {
        return _cotext.Joysticks[index].Name;
    }
    public static void SelectJoystick(int index)
    {
        _joysticks.Add(_cotext.Joysticks[index]);
    }
    public static void DeselectJoystick(int index)
    {
        _joysticks.Remove(_cotext.Joysticks[index]);
    }
    
    public static int KeyboardCount => _cotext.Keyboards.Count;
    public static string GetKeyboardName(int index)
    {
        return _cotext.Keyboards[index].Name;
    }
    public static void SelectKeyboard(int index)
    {
        _keyboards.Add(_cotext.Keyboards[index]);
    }
    public static void DeselectKeyboard(int index)
    {
        _keyboards.Remove(_cotext.Keyboards[index]);
    }
    
    public static int MouseCount => _cotext.Mice.Count;
    public static string GetMouseName(int index)
    {
        return _cotext.Mice[index].Name;
    }
    public static void SelectMouse(int index)
    {
        _mice.Add(_cotext.Mice[index]);
    }
    public static void DeselectMouse(int index)
    {
        _mice.Remove(_cotext.Mice[index]);
    }
    
    public static int OtherDeviceCount => _cotext.OtherDevices.Count;
    public static string GetOtherDeviceName(int index)
    {
        return _cotext.OtherDevices[index].Name;
    }
    public static void SelectOtherDevice(int index)
    {
        _otherDevices.Add(_cotext.OtherDevices[index]);
    }
    public static void DeselectOtherDevice(int index)
    {
        _otherDevices.Remove(_cotext.OtherDevices[index]);
    }

    [SerializableField] private readonly Dictionary<string, IAction> _actions = new();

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