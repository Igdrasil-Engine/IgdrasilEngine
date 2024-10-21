using System.Windows.Controls;
using IgdrasilEditorLite.Views.Dialogs;

namespace IgdrasilEditorLite.Views.Elements.Packages;

public class PackageViewControl(PackageDialog dialog) : UserControl
{
    protected PackageDialog Dialog { get; } = dialog;
}