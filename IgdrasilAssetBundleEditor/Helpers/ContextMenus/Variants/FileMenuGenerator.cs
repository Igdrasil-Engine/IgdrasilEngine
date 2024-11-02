using System.IO;
using System.Windows.Controls;
using IgdrasilAssetBundleEditor.Views.Dialogs;
using IgdrasilEditorLite.Helpers.ContextMenus;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Graphics.Projections;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.IO.AssetBundle;
using IgdrasilEngine.Engine.IO.AssetBundle.Serializers;
using IgdrasilEngine.Engine.Math.Vectors;
using IgdrasilEngine.Engine.Physics.Components;
using IgdrasilEngine.Engine.Render.Components;
using IgdrasilEngine.Engine.Render.Systems;
using IgdrasilEngine.Engine.SceneManagement;
using Wpf.Ui.Controls;
using MenuItem = Wpf.Ui.Controls.MenuItem;
using MessageBox = System.Windows.MessageBox;
using MessageBoxButton = System.Windows.MessageBoxButton;

namespace IgdrasilAssetBundleEditor.Helpers.ContextMenus.Variants;

public class FileMenuGenerator : IContextMenuGenerator
{
    public bool TryApply(ContextMenu menu, object? root, Action<string, object?> reqest,
        Func<string, bool> requestExists)
    {
        var state = false;
        if (requestExists("add_folder"))
        {
            AddFolderMenu(menu, reqest);
            state = true;
        }

        if (requestExists("add_file"))
        {
            AddSceneMenu(menu, reqest);
            state = true;
        }

        return state;
    }

    private static void AddSceneMenu(ContextMenu menu, Action<string, object?> reqest)
    {
        var addScene = new MenuItem
        {
            Header = "Add Scene",
            Icon = new SymbolIcon { Symbol = SymbolRegular.CollectionsAdd24 }
        };
        addScene.Click += (_, _) =>
        {
            var dialog = new StringDialog("Set Scene Name");
            if (dialog.ShowDialog() != true) return;
            if (!dialog.Name.Contains('/') && !dialog.Name.Contains('\\'))
            {
                var scene = new Scene();
                scene.Systems.Add(new Renderer());
                var cameraCollection = new Collection();
                cameraCollection.Systems.Add(new Camera());
                var camera = new Entity { Name = "Main Camera" };
                camera.AddComponent(new Transform());
                camera.AddComponent(new CameraState
                {
                    Viewport = new Viewport(CameraProjections.Orthographic,
                        new Vector2I(1280, 720), 1, -10, 10)
                });
                cameraCollection.Entities.Add(camera);
                scene.Collections.Add("camera", cameraCollection);
                var bundle = new AssetBundle();
                bundle.Serialize(scene);
                var data = new AssetBundleYamlSerializer().Serialize(bundle);

                using var stream = new MemoryStream();
                using var writer = new BinaryWriter(stream);
                writer.Write($"{dialog.SelectedValue}.scene");
                writer.Write(data.Length);
                writer.Write(data);
                writer.Write(scene.GUID.ToString());
                reqest("add_file", stream.ToArray());
            }
            else
                MessageBox.Show(
                    "Scene naming error!",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
        };
        menu.Items.Add(addScene);
    }

    private static void AddFolderMenu(ContextMenu menu, Action<string, object?> reqest)
    {

        var addFolder = new MenuItem
        {
            Header = "Add Folder",
            Icon = new SymbolIcon { Symbol = SymbolRegular.FolderAdd24 }
        };
        addFolder.Click += (_, _) =>
        {
            var dialog = new StringDialog("Set Folder Name");
            if (dialog.ShowDialog() != true) return;
            if (!dialog.Name.Contains('/') && !dialog.Name.Contains('\\'))
                reqest("add_folder", dialog.SelectedValue);
            else
                MessageBox.Show(
                    "Folder naming error!",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
        };
        menu.Items.Add(addFolder);
    }
}