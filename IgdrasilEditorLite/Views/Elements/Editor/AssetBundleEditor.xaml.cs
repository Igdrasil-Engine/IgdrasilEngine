using System.Windows.Controls;

namespace IgdrasilEditorLite.Views.Elements.Editor;

public partial class AssetBundleEditor : EditorControl
{
    public AssetBundleEditor(ContentControl root, Grid inspector, string path) : base(root, inspector, path)
    {
        InitializeComponent();
    }
}