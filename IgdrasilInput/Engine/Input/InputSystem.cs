using System.Diagnostics.CodeAnalysis;
using IgdrasilEngine.Engine.Attributes;
using IgdrasilLogging.Engine.Logging;
using Silk.NET.Input;
using IgdrasilEngine.Engine.Input.Sources;

namespace IgdrasilEngine.Engine.Input;

public class InputSystem : GameObject
{
    private static ILogger? _logger;
    private static IInputContext _context = null!;
    private static IInputSource? _source;
    private static readonly List<IGamepad> GamepadsList = [];
    private static readonly List<IJoystick> JoysticksList = [];
    private static readonly List<IKeyboard> KeyboardsList = [];
    private static readonly List<IMouse> MiceList = [];
    private static readonly List<IInputDevice> OtherDevicesList = [];

    protected internal static IReadOnlyList<IGamepad> Gamepads => GamepadsList;
    protected internal static IReadOnlyList<IJoystick> Joysticks => JoysticksList;
    protected internal static IReadOnlyList<IKeyboard> Keyboards => KeyboardsList;
    protected internal static IReadOnlyList<IMouse> Mice => MiceList;
    protected internal static IReadOnlyList<IInputDevice> OtherDevices => OtherDevicesList;
    protected internal static event Action? Update;
    /// <summary>Raised in source order for backend-neutral input events.</summary>
    public static event Action<InputEvent>? EventReceived;
    /// <summary>Logical client area used by normalized pointer bindings.</summary>
    public static int ClientWidth { get; private set; } = 1280;
    /// <summary>Logical client area used by normalized pointer bindings.</summary>
    public static int ClientHeight { get; private set; } = 720;
    private static InputSystem? _activeInputSystem;
    
    public static event Action<IInputDevice>? DeviceConnected;
    public static event Action<IInputDevice>? DeviceDisconnected;
    public static List<string> ActiveMappings { get; } = [];

    public static InputSystem? ActiveInputSystem
    {
        get => _activeInputSystem;
        set
        {
            InputSystemChangingStarted?.Invoke(_activeInputSystem);
            _activeInputSystem = value;
            InputSystemChangingCompleted?.Invoke(_activeInputSystem);
            _logger?.Info("Active input system changed!");
        }
    }
    public static event Action<InputSystem?>? InputSystemChangingStarted;
    public static event Action<InputSystem?>? InputSystemChangingCompleted;

    /// <summary>Attaches a backend-neutral event source to the input update phase.</summary>
    public static void Initialize(IInputSource source)
    {
        _source = source ?? throw new ArgumentNullException(nameof(source));
    }
    /// <summary>Detaches the specified source if it is still active, preserving a replacement installed by another owner.</summary>
    /// <param name="source">The source whose owner is shutting down.</param>
    public static void DetachSource(IInputSource source)
    {
        ArgumentNullException.ThrowIfNull(source);
        Interlocked.CompareExchange(ref _source,null,source);
    }
    /// <summary>Attaches a legacy Silk input context without depending on a renderer window.</summary>
    public static void Initialize(IInputContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _context.ConnectionChanged += OnConnectionChanged;
    }
    /// <summary>Sets the logical client size used for pointer normalization.</summary>
    public static void SetClientSize(int width, int height) { ClientWidth = Math.Max(1, width); ClientHeight = Math.Max(1, height); }
    /// <summary>Advances the input system once per game frame.</summary>
    public static void UpdateSystem()
    {
        if (_source is not null) foreach (var input in _source.Update()) EventReceived?.Invoke(input);
        Update?.Invoke();
    }

    private static void OnConnectionChanged(IInputDevice device, bool connected)
    {
        if (connected)
        {
            switch (device)
            {
                case IGamepad gamepad:
                    GamepadsList.Add(gamepad);
                    break;
                case IJoystick joystick:
                    JoysticksList.Add(joystick);
                    break;
                case IKeyboard keyboard:
                    KeyboardsList.Add(keyboard);
                    break;
                case IMouse mouse:
                    MiceList.Add(mouse);
                    break;
                default:
                    OtherDevicesList.Add(device);
                    break;
            }
            DeviceConnected?.Invoke(device);
            _logger?.Info("Device {0} connected!", device.Name);
        }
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
            _logger?.Info("Device {0} disconnected!", device.Name);
        }
    }

    public static int GamepadCount => _context.Gamepads.Count;
    public static string GetGamepadName(int index) => _context.Gamepads[index].Name;
    public static void SelectGamepad(int index) => GamepadsList.Add(_context.Gamepads[index]);
    public static void DeselectGamepad(int index) => GamepadsList.Remove(_context.Gamepads[index]);

    public static int JoystickCount => _context.Joysticks.Count;
    public static string GetJoystickName(int index) => _context.Joysticks[index].Name;
    public static void SelectJoystick(int index) => JoysticksList.Add(_context.Joysticks[index]);
    public static void DeselectJoystick(int index) => JoysticksList.Remove(_context.Joysticks[index]);

    public static int KeyboardCount => _context.Keyboards.Count;
    public static string GetKeyboardName(int index) => _context.Keyboards[index].Name;
    public static void SelectKeyboard(int index) => KeyboardsList.Add(_context.Keyboards[index]);
    public static void DeselectKeyboard(int index) => KeyboardsList.Remove(_context.Keyboards[index]);

    public static int MouseCount => _context.Mice.Count;
    public static string GetMouseName(int index) => _context.Mice[index].Name;
    public static void SelectMouse(int index) => MiceList.Add(_context.Mice[index]);
    public static void DeselectMouse(int index) => MiceList.Remove(_context.Mice[index]);

    public static int OtherDeviceCount => _context.OtherDevices.Count;
    public static string GetOtherDeviceName(int index) => _context.OtherDevices[index].Name;
    public static void SelectOtherDevice(int index) => OtherDevicesList.Add(_context.OtherDevices[index]);
    public static void DeselectOtherDevice(int index) => OtherDevicesList.Remove(_context.OtherDevices[index]);


    [SerializableField] private readonly Dictionary<string, IAction> _actions = new();

    public InputSystem() { }

    public void AddAction<T>(string name, IAction<T> action) => _actions[name] = action;
    public IAction this[string name] => _actions[name];
    
    public bool TryGet<T>(string name, [NotNullWhen(true)] out IAction<T>? action)
    {
        if (_actions[name] is IAction<T> act)
        {
            action = act;
            return true;
        }
        action = null;
        return false;
    }

    public bool IsActionPerforming(string name) => _actions.TryGetValue(name, out var action) && action.IsPerforming;
    public object? ActionValue(string name) => _actions.TryGetValue(name, out var action) ?  action.Value : null;
}
