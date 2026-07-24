using Expedition33_ModCreator.Edits.Base;

namespace Expedition33_ModCreator.Edits.StringTables.UI;

public class ST_UI_MainMenu(string filesPath, string modOutputRoot) : StringTableAsset(filesPath, modOutputRoot)
{
    protected override string AssetPath => "Sandfall\\Content\\StringTables\\UI";
    protected override string AssetName => "ST_UI_MainMenu.uasset";
}
