using System.IO;
using System.Windows.Controls;
using IgdrasilEditorLite.Views.Dialogs;

namespace IgdrasilEditorLite.Views.Elements.Packages;

public partial class FilePackages
{
    private readonly string _extension;
    private readonly Action<string, string> _add;
    private Dictionary<string, string> _history = new();

    public FilePackages(PackageDialog dialog, string extension, Action<string, string> add) : base(dialog)
    {
        _extension = extension;
        _add = add;
        InitializeComponent();
        // Directory.GetCurrentDirectory()
            
    }

    private void FileView_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        
    }
}