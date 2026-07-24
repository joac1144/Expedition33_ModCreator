using Expedition33_ModCreator.Edits.Base;
using Expedition33_ModCreator.Edits.Gameplay.Battle.ScalingSystem.BalancingTables.Content;
using System.Diagnostics;
using UAssetAPI.PropertyTypes.Objects;
using UAssetAPI.PropertyTypes.Structs;
using UAssetAPI.UnrealTypes;

namespace Expedition33_ModCreator.Edits.StringTables;

public class ST_Enemies_Skills : StringTableAsset
{
    protected override string AssetPath => "Sandfall\\Content\\StringTables";
    protected override string AssetName => "ST_Enemies_Skills.uasset";

    private readonly string _filesPath;
    private readonly string _modOutputRoot;

    public ST_Enemies_Skills(string filesPath, string modOutputRoot) : base(filesPath, modOutputRoot)
    {
        _filesPath = filesPath;
        _modOutputRoot = modOutputRoot;
    }

    public void IncludeInternalName()
    {
        DT_Balancing_EnemySkills enemiesSkills = new(_filesPath, _modOutputRoot);
        List<StructPropertyData> enemiesSkillsDataTableData = enemiesSkills.DataTable!.Data;

        int changes = 0;
        ICollection<FString> keys = StringTable!.Keys;
        foreach (FString fStringKey in keys)
        {
            FString fStringValue = StringTable[fStringKey];
            foreach (StructPropertyData enemySkillEntry in enemiesSkillsDataTableData)
            {
                string skillInternalName = enemySkillEntry.Name.Value.Value;
                string test = fStringKey.Value.Split("ST_")[1];
                if (skillInternalName == test)
                {
                    //DoublePropertyData skillDamageScale = (DoublePropertyData)enemySkillEntry.Value[0];
                    string newSkillDisplayNameValue = $"{fStringValue.Value} [{skillInternalName}]";
                    var newSkillDisplayNameValueFString = (FString)fStringValue.Clone();
                    newSkillDisplayNameValueFString.Value = newSkillDisplayNameValue;
                    StringTable[fStringKey] = newSkillDisplayNameValueFString;
                    Debug.WriteLine($"Altered display name for skill '{skillInternalName}': '{fStringValue.Value}' -> '{newSkillDisplayNameValueFString}'");
                    changes++;
                    break;
                }
            }
        }
        Debug.WriteLine($"Total changes made to {AssetName}: {changes}");
    }
}
