using IgdrasilEngine.Engine.Render.UI.Documents;
using IgdrasilEngine.Engine.Render.UI.Runtime;

namespace IgdrasilEngine.Engine.Render.UI.Rendering;

public sealed class UiRenderCache(UiRuntime runtime)
{
    private readonly Dictionary<Element, IReadOnlyList<IUiRenderCommand>> _commands = [];

    public IReadOnlyList<IUiRenderCommand> GetCommands(Element element)
    {
        if (_commands.TryGetValue(element, out var commands) &&
            !runtime.Invalidation.IsDirty(element, UiDirtyFlags.Paint))
            return commands;

        commands = [];
        _commands[element] = commands;
        runtime.Invalidation.Clear(element, UiDirtyFlags.Paint);
        return commands;
    }

    public void SetCommands(Element element, IReadOnlyList<IUiRenderCommand> commands)
    {
        _commands[element] = commands;
        runtime.Invalidation.Clear(element, UiDirtyFlags.Paint);
    }

    public void Invalidate(Element element) => _commands.Remove(element);

    public void Clear() => _commands.Clear();
}
