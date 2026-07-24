using System.Diagnostics;
using UAssetAPI.ExportTypes;

namespace Expedition33_ModCreator.Edits.Base;

public abstract class DataTableAsset<InputType> : BaseAsset
{
    public UDataTable? DataTable { get; set; }

    public DataTableAsset(string filesPath, string modOutputRoot) : base(filesPath, modOutputRoot)
    {
        DataTable = (Exports[0] as DataTableExport)?.Table;
    }

    public virtual void Run(InputType input)
    {
        try
        {
            if (DataTable is null)
            {
                throw new ArgumentNullException($"{AssetName} DataTable is null.");
            }
        }
        catch (ArgumentNullException ex)
        {
            Debug.WriteLine(ex.Message);
        }
    }
}
