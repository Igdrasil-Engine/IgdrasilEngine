

using System.Windows.Controls;

namespace IgdrasilEditorLite.Models
{
    public abstract class FileControl(string path) : UserControl
    {
        public string Path { get; protected set; } = path;
    }
}
