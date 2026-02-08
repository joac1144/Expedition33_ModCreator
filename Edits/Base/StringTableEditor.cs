using System.Diagnostics;
using UAssetAPI.ExportTypes;
using UAssetAPI.UnrealTypes;

namespace Expedition33_ModCreator.Edits.Base;

public abstract class StringTableEditor : BaseAssetEditor
{
    public FStringTable? StringTable { get; set; }

    public StringTableEditor(string filesPath, string modOutputRoot) : base(filesPath, modOutputRoot)
    {
        StringTable = (Exports[0] as StringTableExport)?.Table;
    }

    public void AlterStrings(List<(string, string)> alterStringsInputs)
    {
        if (StringTable is null)
        {
            Debug.WriteLine("StringTable is null.");
            return;
        }

        ICollection<FString> keys = StringTable.Keys;
        foreach (FString key in keys)
        {
            FString oldValue = StringTable[key];
            foreach ((string stringToAlter, string newValue) in alterStringsInputs)
            {
                if (key.Value == stringToAlter)
                {
                    FString newValueFString = (FString)oldValue.Clone();
                    newValueFString.Value = newValue;
                    StringTable[key] = newValueFString;
                    Debug.WriteLine($"Altered {Path.GetFileNameWithoutExtension(AssetName)} string {stringToAlter}: \"{oldValue.Value}\" -> \"{newValue}\"");
                }
            }
        }
    }
}
