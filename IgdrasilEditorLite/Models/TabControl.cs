

using System.Windows.Controls;

namespace IgdrasilEditorLite.Models
{
    public abstract class TabControl(string path, ContentControl root) : UserControl
    {
        public string Path { get; protected set; } = path;
        public ContentControl Root { get; protected set; } = root;
    }
}
