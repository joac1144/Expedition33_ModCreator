using Expedition33_ModCreator.Edits.Base;
using System.Diagnostics;
using UAssetAPI.PropertyTypes.Objects;
using UAssetAPI.PropertyTypes.Structs;

namespace Expedition33_ModCreator.Edits;

public class EnemiesEditor(string filesPath, string modOutputRoot) : DataTableEditor<List<AlterEnemyInputs>>(filesPath, modOutputRoot)
{
    protected override string AssetPath => "Sandfall\\Content\\jRPGTemplate\\Datatables";
    protected override string AssetName => "DT_jRPG_Enemies.uasset";

    public override void Run(List<AlterEnemyInputs> alterEnemyInputs)
    {
        base.Run(alterEnemyInputs);

        List<StructPropertyData> entries = DataTable!.Data;
        for (int i = 0; i < entries.Count; i++)
        {
            StructPropertyData entry = entries[i];
            for (int j = 0; j < alterEnemyInputs.Count; j++)
            {
                AlterEnemyInputs enemyInputs = alterEnemyInputs[j];
                if (entry.Name.Value.Value == enemyInputs.Enemy)
                {
                    var changes = new List<string>();
                    for (int k = 0; k < entry.Value.Count; k++)
                    {
                        var enemyRowInfo = entry.Value[k];
                        var rowName = enemyRowInfo.Name.Value.Value;
                        if (Helpers.GetRowNameTrimmed(rowName) == nameof(AlterEnemyInputs.BreakBarHPPercent))
                        {
                            if (enemyInputs.BreakBarHPPercent is int newValue)
                            {
                                IntPropertyData valueProp = (IntPropertyData)enemyRowInfo;
                                var oldValue = valueProp.Value;
                                valueProp.Value = newValue;
                                changes.Add($"{nameof(AlterEnemyInputs.BreakBarHPPercent)}: {oldValue} -> {newValue}");
                            }
                        }
                        else if (Helpers.GetRowNameTrimmed(rowName) == nameof(AlterEnemyInputs.EnemyScaling))
                        {
                            StructPropertyData scalingEntry = (StructPropertyData)enemyRowInfo;
                            for (int l = 0; l < scalingEntry.Value.Count; l++)
                            {
                                var scalingStatInfo = scalingEntry.Value[l];
                                var scalingStatRowName = scalingStatInfo.Name.Value.Value;
                                DoublePropertyData statProp = (DoublePropertyData)scalingStatInfo;
                                if (Helpers.GetRowNameTrimmed(scalingStatRowName) == nameof(EnemyScaling.HP))
                                {
                                    if (enemyInputs.EnemyScaling?.HP is double newHPScaling)
                                    {
                                        var oldHpScaling = statProp.Value;
                                        statProp.Value = newHPScaling;
                                        changes.Add($"{nameof(AlterEnemyInputs.EnemyScaling.HP)}: {oldHpScaling} -> {newHPScaling}");
                                    }
                                }
                                else if (Helpers.GetRowNameTrimmed(scalingStatRowName) == nameof(EnemyScaling.PhysicalAttack))
                                {
                                    if (enemyInputs.EnemyScaling?.PhysicalAttack is double newAttackScaling)
                                    {
                                        var oldAttackScaling = statProp.Value;
                                        statProp.Value = newAttackScaling;
                                        changes.Add($"{nameof(AlterEnemyInputs.EnemyScaling.PhysicalAttack)}: {oldAttackScaling} -> {newAttackScaling}");
                                    }
                                }
                                else if (Helpers.GetRowNameTrimmed(scalingStatRowName) == nameof(EnemyScaling.Speed))
                                {
                                    if (enemyInputs.EnemyScaling?.Speed is double newSpeedScaling)
                                    {
                                        var oldSpeedScaling = statProp.Value;
                                        statProp.Value = newSpeedScaling;
                                        changes.Add($"{nameof(AlterEnemyInputs.EnemyScaling.Speed)}: {oldSpeedScaling} -> {newSpeedScaling}");
                                    }
                                }
                            }
                        }
                    }
                    Debug.WriteLine($"Altered enemy {enemyInputs.Enemy}: {string.Join(" | ", changes)}");
                }
            }
        }
    }
}

public record AlterEnemyInputs
{
    public string? Enemy { get; set; }
    public int? BreakBarHPPercent { get; set; }
    public EnemyScaling? EnemyScaling { get; set; }
}

public record EnemyScaling
{
    public double? HP { get; set; }
    public double? PhysicalAttack { get; set; }
    public double? Speed { get; set; }
}