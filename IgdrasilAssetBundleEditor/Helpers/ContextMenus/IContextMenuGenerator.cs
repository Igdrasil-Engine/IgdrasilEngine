using System.Windows.Controls;

namespace IgdrasilEditorLite.Helpers.ContextMenus;

public interface IContextMenuGenerator
{
    public bool TryApply(ContextMenu menu, object? root, Action<string, object?> reqest, Func<string, bool> requestExists);
}