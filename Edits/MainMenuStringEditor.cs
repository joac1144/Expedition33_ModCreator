using Expedition33_ModCreator.Edits.Base;

namespace Expedition33_ModCreator.Edits;

public class MainMenuStringEditor : StringTableEditor
{
    protected override string AssetPath => "Sandfall\\Content\\StringTables\\UI";
    protected override string AssetName => "ST_UI_MainMenu.uasset";

    public MainMenuStringEditor(string filesPath, string modOutputRoot) : base(filesPath, modOutputRoot)
    {
    }
}
