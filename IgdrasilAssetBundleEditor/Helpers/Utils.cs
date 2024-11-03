using System.Windows.Controls;

namespace IgdrasilAssetBundleEditor.Helpers;


public static class Utils
{
    public static bool IsSelectedRecursively(this TreeViewItem item)
    {
        return item.ItemsSource != null && item.ItemsSource.OfType<TreeViewItem>()
            .Any(i => i.IsSelected || i.IsSelectedRecursively());
    }
}