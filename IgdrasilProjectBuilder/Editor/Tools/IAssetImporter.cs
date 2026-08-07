namespace IgdrasilEngine.Editor.Tools;

public interface IAssetImporter
{
    bool CanImport(AssetImportContext context);
    AssetImportResult Import(AssetImportContext context);
}
