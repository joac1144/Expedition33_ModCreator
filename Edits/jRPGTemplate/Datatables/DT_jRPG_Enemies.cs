using Expedition33_ModCreator.Edits.Base;
using System.Diagnostics;
using UAssetAPI.PropertyTypes.Objects;
using UAssetAPI.PropertyTypes.Structs;
using UAssetAPI.UnrealTypes;

namespace Expedition33_ModCreator.Edits.jRPGTemplate.Datatables;

public class DT_jRPG_Enemies(string filesPath, string modOutputRoot) : DataTableAsset<List<AlterEnemyInputs>>(filesPath, modOutputRoot)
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
                            if (enemyInputs.BreakBarHPPercent is { } breakBarModifier)
                            {
                                IntPropertyData valueProp = (IntPropertyData)enemyRowInfo;
                                var oldValue = valueProp.Value;
                                var newValue = breakBarModifier.IsMultiplier ? (int)(oldValue * breakBarModifier.Value) : (int)breakBarModifier.Value;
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
                                    if (enemyInputs.EnemyScaling?.HP is { } hpModifier)
                                    {
                                        var oldHpScaling = statProp.Value;
                                        var newHPScaling = hpModifier.IsMultiplier ? oldHpScaling * hpModifier.Value : hpModifier.Value;
                                        statProp.Value = newHPScaling;
                                        changes.Add($"{nameof(AlterEnemyInputs.EnemyScaling.HP)}: {oldHpScaling} -> {newHPScaling}");
                                    }
                                }
                                else if (Helpers.GetRowNameTrimmed(scalingStatRowName) == nameof(EnemyScaling.PhysicalAttack))
                                {
                                    if (enemyInputs.EnemyScaling?.PhysicalAttack is { } attackModifier)
                                    {
                                        var oldAttackScaling = statProp.Value;
                                        var newAttackScaling = attackModifier.IsMultiplier ? oldAttackScaling * attackModifier.Value : attackModifier.Value;
                                        statProp.Value = newAttackScaling;
                                        changes.Add($"{nameof(AlterEnemyInputs.EnemyScaling.PhysicalAttack)}: {oldAttackScaling} -> {newAttackScaling}");
                                    }
                                }
                                else if (Helpers.GetRowNameTrimmed(scalingStatRowName) == nameof(EnemyScaling.Speed))
                                {
                                    if (enemyInputs.EnemyScaling?.Speed is { } speedModifier)
                                    {
                                        var oldSpeedScaling = statProp.Value;
                                        var newSpeedScaling = speedModifier.IsMultiplier ? oldSpeedScaling * speedModifier.Value : speedModifier.Value;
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

    public void AddDropToEnemy(string enemy, string item)
    {
        foreach (StructPropertyData entry in DataTable!.Data)
        {
            if (entry.Name.Value.Value == enemy)
            {
                ArrayPropertyData lootData = (ArrayPropertyData)entry["PossibleLoot_49_4083979C4864530BB4DB9EB51A43C8AA"];

                StructPropertyData newLoot = GetEnemyLootCopy();
                StructPropertyData itemStruct = (StructPropertyData)newLoot.Value[0];
                FName? itemFName;
                if (FName.IsFromStringValid(_uAsset, item))
                {
                    itemFName = FName.FromString(_uAsset, item);
                }
                else
                {
                    itemFName = new FName(_uAsset, item);
                }
                ((NamePropertyData)itemStruct.Value[1]).Value = itemFName;
                lootData.Value = lootData.Value.Append(newLoot).ToArray();
                Debug.WriteLine($"Added item loot {item} to enemy {enemy}");
            }
        }
    }

    private StructPropertyData GetEnemyLootCopy()
    {
        foreach (StructPropertyData entry in DataTable!.Data)
        {
            if (entry.Name.Value.Value == "SI_Glissando")
            {
                ArrayPropertyData lootData = (ArrayPropertyData)entry["PossibleLoot_49_4083979C4864530BB4DB9EB51A43C8AA"];
                if (lootData.Value.Length > 0)
                    return (StructPropertyData)lootData.Value[0].Clone();
            }
        }

        return null!;
    }
}

public record AlterEnemyInputs
{
    public string? Enemy { get; set; }
    public StatModifier? BreakBarHPPercent { get; set; }
    public EnemyScaling? EnemyScaling { get; set; }
}

public record EnemyScaling
{
    public StatModifier? HP { get; set; }
    public StatModifier? PhysicalAttack { get; set; }
    public StatModifier? Speed { get; set; }
}

public record StatModifier(double Value, bool IsMultiplier = false)
{
    public static implicit operator StatModifier(double value) => new(value, false);
}
