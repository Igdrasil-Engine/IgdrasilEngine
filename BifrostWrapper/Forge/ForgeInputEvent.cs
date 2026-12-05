namespace IgdrasilEngine.Engine.Bifrost.Forge;
/// <summary>One ordered input event emitted by the Forge window.</summary>
public readonly record struct ForgeInputEvent(ForgeInputEventType Type, int Code, int Action, double X, double Y);
/// <summary>Native-window event categories supported by Forge.</summary>
public enum ForgeInputEventType { Key = 1, MouseButton = 2, PointerMove = 3, Scroll = 4, Text = 5, Focus = 6 }
