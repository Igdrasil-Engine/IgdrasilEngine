namespace IgdrasilAssetBundleEditor.Helpers.DragDropTools;

public static class DragDropHelper
{
    public static void Invoke<T>(UIElement element, T data, DragDropEffects effects, Action<T?> after) where T : class
    {
        var content = new DragRequest(data);
        DragDrop.DoDragDrop(element, content, effects);
        after.Invoke(content.Content as T);
    }

    public static void Drop<T>(UIElement element, Func<T?, T?> callback) where T : class
    {
        element.AllowDrop = true;
        element.Drop += (_, e) =>
        {
            if (e.Data.GetData(typeof(DragRequest)) is DragRequest data && data.Type == typeof(T))
                data.Content = callback.Invoke(data.Content as T);
        };
    }

    public static void DragEnter<T>(UIElement element, Action<DragEventArgs> callback) where T : class =>
        element.DragEnter += (_, e) =>
        {
            if (e.Data.GetData(typeof(DragRequest)) is DragRequest data && data.Type == typeof(T)) 
                callback.Invoke(e);
        };
    public static void DragLeave<T>(UIElement element, Action<DragEventArgs> callback) where T : class =>
        element.DragLeave += (_, e) =>
        {
            if (e.Data.GetData(typeof(DragRequest)) is DragRequest data && data.Type == typeof(T)) 
                callback.Invoke(e);
        };

    private class DragRequest(object content)
    {
        public readonly Type Type = content.GetType();
        public object? Content = content;
    }
}