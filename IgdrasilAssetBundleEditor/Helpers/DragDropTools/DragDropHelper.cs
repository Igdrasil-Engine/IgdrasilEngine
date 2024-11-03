namespace IgdrasilAssetBundleEditor.Helpers.DragDropTools;

public static class DragDropHelper
{
    public static void Invoke<T>(UIElement element, T data, DragDropEffects effects, Action<T?>? after)
    {
        var content = new DragRequest(data);
        DragDrop.DoDragDrop(element, content, effects);
        after?.Invoke((T)content.Content);
    }

    public static void TestDrag<T>(DragEventArgs e, Func<T?, T?> callback)
    {
        if (e.Data.GetData(typeof(DragRequest)) is DragRequest data && data.Type == typeof(T))
            data.Content = callback.Invoke((T)data.Content);
    }

    private class DragRequest(object content)
    {
        public readonly Type Type = content.GetType();
        public object? Content = content;
    }
}