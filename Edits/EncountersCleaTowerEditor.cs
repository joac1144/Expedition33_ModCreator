using Expedition33_ModCreator.Edits.Base;
using System.Diagnostics;
using UAssetAPI.ExportTypes;
using UAssetAPI.PropertyTypes.Structs;

namespace Expedition33_ModCreator.Edits;

public class EncountersCleaTowerEditor : BaseAssetEditor
{
    public UDataTable? DataTable { get; set; }

    protected override string AssetPath => "";
    protected override string AssetName => "";

    public EncountersCleaTowerEditor(string filesPath, string modOutputRoot) : base(filesPath, modOutputRoot)
    {
        DataTable = (Exports[0] as DataTableExport)?.Table;
    }

    public void AlterEncounters()
    {
        if (DataTable is null)
        {
            Debug.WriteLine("DataTable is null.");
            return;
        }

        List<StructPropertyData> entries = DataTable.Data;
        
        /*
         * Enemies we should try:
         * ChromaMaelle
         * ChromaVerso
         * ChromaSciel
         * ChromaLune
         * NevronWall
         * TestMichel_Lancelier
        */
    }
}