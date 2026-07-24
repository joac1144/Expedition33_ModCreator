using Expedition33_ModCreator.Edits.Base;
using Expedition33_ModCreator.Edits.jRPGTemplate.Datatables;
using System.Diagnostics;
using System.Text;
using UAssetAPI.PropertyTypes.Objects;
using UAssetAPI.PropertyTypes.Structs;
using UAssetAPI.UnrealTypes;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Expedition33_ModCreator.Edits.StringTables.Gameplay;

public class ST_Enemies_Name : StringTableAsset
{
    protected override string AssetPath => "Sandfall\\Content\\StringTables\\Gameplay";
    protected override string AssetName => "ST_Enemies_Name.uasset";

    private readonly string _filesPath;
    private readonly string _modOutputRoot;

    public ST_Enemies_Name(string filesPath, string modOutputRoot) : base(filesPath, modOutputRoot)
    {
        _filesPath = filesPath;
        _modOutputRoot = modOutputRoot;
    }

    public void IncludeInternalName()
    {
        DT_jRPG_Enemies enemies = new(_filesPath, _modOutputRoot);
        List<StructPropertyData> enemiesDataTableData = enemies.DataTable!.Data;

        ICollection<FString> keys = StringTable!.Keys;
        foreach (FString fStringKey in keys)
        {
            FString fStringValue = StringTable[fStringKey];
            foreach (StructPropertyData enemyEntry in enemiesDataTableData)
            {
                TextPropertyData displayNameProperty = (TextPropertyData)enemyEntry.Value[1];
                if (displayNameProperty.Value is null) continue;
                string enemyInternalName = displayNameProperty.Value.Value;
                if (enemyInternalName == fStringKey.Value)
                {
                    string newEnemyDisplayNameValue = $"{fStringValue.Value} [{enemyInternalName}]";
                    //Debug.WriteLine($"{0}");
                    var newEnemyDisplayNameValueFString = (FString)fStringValue.Clone();
                    newEnemyDisplayNameValueFString.Value = newEnemyDisplayNameValue;
                    StringTable[fStringKey] = newEnemyDisplayNameValueFString;
                    Debug.WriteLine($"Altered display name for enemy '{enemyInternalName}': '{fStringValue.Value}' -> '{newEnemyDisplayNameValue}'");
                    break;
                }
            }
        }
    }

    public void IncludeInternalName2()
    {
        if (StringTable is null) return;
        List<StructPropertyData> enemies = new DT_jRPG_Enemies(_filesPath, _modOutputRoot).DataTable!.Data;

        Dictionary<FString, FString> originalDisplayKey = new();

        foreach (StructPropertyData enemyEntry in enemies)
        {
            TextPropertyData displayNameProperty =
                (TextPropertyData)enemyEntry.Value[1];

            if (displayNameProperty.Value is null)
                continue;

            originalDisplayKey[enemyEntry.Name.Value] =
                displayNameProperty.Value;
        }

        foreach (StructPropertyData enemyEntry in enemies)
        {
            TextPropertyData displayNameProperty = (TextPropertyData)enemyEntry.Value[1];
            if (displayNameProperty.Value is null)
                continue;

            FString enemyKey = enemyEntry.Name.Value;
            FString originalDisplayNameKey = originalDisplayKey[enemyKey];

            if (!StringTable.TryGetValue(originalDisplayNameKey, out FString originalText))
                continue;

            string newDisplayText = $"{originalText.Value} [{enemyKey.Value}]";

            FString clonedValue = (FString)originalText.Clone();
            clonedValue.Value = newDisplayText;

            FString clonedKey = (FString)enemyKey.Clone();

            if (!StringTable.ContainsKey(clonedKey))
            {
                StringTable.Add(clonedKey, clonedValue);
            }

            displayNameProperty.Value = clonedKey;
            Debug.WriteLine($"Altered display name for enemy '{enemyKey.Value}': '{originalText.Value}' -> '{newDisplayText}'");
        }
    }
}
