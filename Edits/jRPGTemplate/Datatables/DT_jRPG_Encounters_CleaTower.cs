using Expedition33_ModCreator.Edits.Base;
using UAssetAPI.PropertyTypes.Structs;

namespace Expedition33_ModCreator.Edits.jRPGTemplate.Datatables;

public class DT_jRPG_Encounters_CleaTower(string filesPath, string modOutputRoot) : DataTableAsset<int>(filesPath, modOutputRoot)
{
    protected override string AssetPath => "Sandfall\\Content\\jRPGTemplate\\Datatables";
    protected override string AssetName => "DT_jRPG_Encounters_CleaTower.uasset";

    public override void Run(int z)
    {
        base.Run(z);

        List<StructPropertyData> entries = DataTable!.Data;

        /*
         * Enemies we should try:
         * ChromaMaelle
         * ChromaVerso
         * ChromaSciel
         * ChromaLune
         * NevronWall
         * TestMichel_Lancelier
         * QUEST_WeaponlessChalier
         * FB_DuallisteLR_ALPHA
        */
    }
}