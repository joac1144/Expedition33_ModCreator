using Expedition33_ModCreator.Edits.Base;
using System.Diagnostics;
using UAssetAPI.PropertyTypes.Objects;
using UAssetAPI.PropertyTypes.Structs;

namespace Expedition33_ModCreator.Edits.Gameplay.Battle.ScalingSystem.BalancingTables.Content;

public class DT_Balancing_EnemySkills(string filesPath, string modOutputRoot) : DataTableAsset<List<(string skillName, double newValue)>>(filesPath, modOutputRoot)
{
    protected override string AssetPath => "Sandfall\\Content\\Gameplay\\Battle\\ScalingSystem\\BalancingTables\\Content";
    protected override string AssetName => "DT_Balancing_EnemySkills.uasset";

    public override void Run(List<(string skillName, double newValue)> alterEnemySkillsInputs)
    {
        base.Run(alterEnemySkillsInputs);

        if (DataTable is null) return;

        foreach (StructPropertyData entry in DataTable!.Data)
        {
            foreach ((string skillName, double newValue) in alterEnemySkillsInputs)
            {
                if (entry.Name.Value.Value == skillName)
                {
                    DoublePropertyData skillProp = (DoublePropertyData)entry.Value[0];
                    var oldValue = skillProp.Value;
                    skillProp.Value = newValue;
                    Debug.WriteLine($"Altered skill {skillName}: {oldValue} -> {newValue}");
                    break;
                }
            }
        }
    }
}