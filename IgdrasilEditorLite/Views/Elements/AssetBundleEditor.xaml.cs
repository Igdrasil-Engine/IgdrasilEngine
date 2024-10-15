using System.Windows.Controls;
using IgdrasilEditorLite.Models;

namespace IgdrasilEditorLite.Views.Elements;

public partial class AssetBundleEditor : EditorControl
{
    public AssetBundleEditor(ContentControl root, Grid inspector, string path) : base(root, inspector, path)
    {
        InitializeComponent();
    }
}