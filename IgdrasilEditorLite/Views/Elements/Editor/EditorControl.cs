

using System.Windows.Controls;

namespace IgdrasilEditorLite.Views.Elements.Editor
{
    public abstract class EditorControl(ContentControl root, Grid inspector, string path) : UserControl
    {
        public ContentControl Root { get; protected set; } = root;
        public Grid Inspector { get; } = inspector;
        public string Path { get; protected set; } = path;

        public virtual void OnShow() {}
        public virtual void OnHide() {}
        public virtual void OnClose() {}
    }
}
