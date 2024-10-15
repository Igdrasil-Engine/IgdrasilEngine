using System.Windows.Controls;
using TabControl = IgdrasilEditorLite.Models.TabControl;

namespace IgdrasilEditorLite.Views.Elements;

public partial class AssetBundleEditor : TabControl
{
    public AssetBundleEditor(string path, ContentControl root) : base(path, root)
    {
        InitializeComponent();
    }
}