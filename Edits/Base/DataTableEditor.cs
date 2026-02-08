using UAssetAPI.ExportTypes;

namespace Expedition33_ModCreator.Edits.Base;

public abstract class DataTableEditor<InputType> : BaseAssetEditor
{
    public UDataTable? DataTable { get; set; }

    public DataTableEditor(string filesPath, string modOutputRoot) : base(filesPath, modOutputRoot)
    {
        DataTable = (Exports[0] as DataTableExport)?.Table;
    }

    public virtual void Run(InputType input)
    {
        if (DataTable is null)
        {
            throw new ArgumentNullException($"{AssetName} {DataTable} is null.");
        }
    }
}
