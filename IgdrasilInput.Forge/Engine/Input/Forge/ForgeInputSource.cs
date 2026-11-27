using IgdrasilEngine.Engine.Bifrost.Forge;
using IgdrasilEngine.Engine.Input.Sources;
namespace IgdrasilEngine.Engine.Input.Forge;
/// <summary>Translates Forge window events into backend-neutral input events.</summary>
public sealed class ForgeInputSource(ForgeWindow window) : IInputSource
{
    private readonly ForgeWindow _window = window ?? throw new ArgumentNullException(nameof(window));
    /// <inheritdoc />
    public IReadOnlyList<InputEvent> Update() => _window.DrainInput().Select(item => new InputEvent((InputEventType)item.Type, item.Code, item.Action, item.X, item.Y)).ToArray();
}
