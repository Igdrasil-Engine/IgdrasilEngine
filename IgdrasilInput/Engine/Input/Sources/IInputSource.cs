namespace IgdrasilEngine.Engine.Input.Sources;

/// <summary>Backend-neutral ordered input producer advanced once per game frame.</summary>
public interface IInputSource { IReadOnlyList<InputEvent> Update(); }
/// <summary>One backend-neutral input event.</summary>
public readonly record struct InputEvent(InputEventType Type, int Code, int Action, double X, double Y);
/// <summary>Input event categories consumed by action and UI adapters.</summary>
public enum InputEventType { Key = 1, MouseButton = 2, PointerMove = 3, Scroll = 4, Text = 5, Focus = 6 }
