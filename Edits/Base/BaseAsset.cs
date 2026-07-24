using System.Diagnostics;
using UAssetAPI;
using UAssetAPI.ExportTypes;
using UAssetAPI.UnrealTypes;
using UAssetAPI.Unversioned;

namespace Expedition33_ModCreator.Edits.Base;

public abstract class BaseAsset
{
    public List<Export> Exports { get; set; }

    protected readonly string FilesPath;

    protected abstract string AssetPath { get; }
    protected abstract string AssetName { get; }

    protected readonly Usmap _usmap;
    protected readonly UAsset _uAsset;

    private readonly string _modOutputRoot;

    public BaseAsset(string filesPath, string modOutputRoot)
    {
        FilesPath = filesPath;
        _modOutputRoot = modOutputRoot;
        _usmap = new Usmap("C:\\Users\\jak-a\\AppData\\Local\\UAssetGUI\\Mappings\\Expedition33Mappings-1.5.6.usmap");
        _uAsset = new UAsset(Path.Combine(filesPath, AssetPath, AssetName), EngineVersion.VER_UE5_4, _usmap);

        Exports = _uAsset.Exports;
    }

    public void SaveChanges(string? assetNameSuffix = null)
    {
        string fullAssetPath = Path.Combine(_modOutputRoot, AssetPath);

        Directory.CreateDirectory(fullAssetPath);

        string assetName = string.IsNullOrWhiteSpace(assetNameSuffix)
            ? AssetName
            : $"{Path.GetFileNameWithoutExtension(AssetName)}_{assetNameSuffix}.uasset";

        string savedFilePath = Path.Combine(fullAssetPath, assetName);
        _uAsset.Write(savedFilePath);
        Debug.WriteLine($"Saved new file to {savedFilePath}");
    }
}
