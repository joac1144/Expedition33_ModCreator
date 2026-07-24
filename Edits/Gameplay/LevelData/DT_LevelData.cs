using Expedition33_ModCreator.Edits.Base;
using System.Diagnostics;
using UAssetAPI.PropertyTypes.Objects;
using UAssetAPI.PropertyTypes.Structs;

namespace Expedition33_ModCreator.Edits.Gameplay.LevelData;

public class DT_LevelData(string filesPath, string modOutputRoot) : DataTableAsset<List<AlterLevelDataInputs>>(filesPath, modOutputRoot)
{
    protected override string AssetPath => "Sandfall\\Content\\Gameplay\\LevelData";
    protected override string AssetName => "DT_LevelData.uasset";

    public override void Run(List<AlterLevelDataInputs> alterLevelDataInputs)
    {
        base.Run(alterLevelDataInputs);

        foreach (StructPropertyData entry in DataTable!.Data)
        {
            foreach (AlterLevelDataInputs levelDataInputs in alterLevelDataInputs)
            {
                if (entry.Name.Value.Value == levelDataInputs.LevelName)
                {
                    List<string> changes = [];
                    foreach (PropertyData levelRowInfo in entry.Value)
                    {
                        var rowName = Helpers.GetRowNameTrimmed(levelRowInfo.Name.Value.Value);
                        if (rowName == nameof(AlterLevelDataInputs.ScalingMinLevel))
                        {
                            if (levelDataInputs.ScalingMinLevel is int newScalingMin)
                            {
                                IntPropertyData scalingMinLevelProp = (IntPropertyData)levelRowInfo;
                                var oldValue = scalingMinLevelProp.Value;
                                scalingMinLevelProp.Value = newScalingMin;
                                changes.Add($"ScalingMinLevel: {oldValue} -> {newScalingMin}");
                            }
                        }
                        else if (rowName == nameof(AlterLevelDataInputs.ScalingMaxLevel))
                        {
                            if (levelDataInputs.ScalingMaxLevel is int newScalingMax)
                            {
                                IntPropertyData scalingMaxLevelProp = (IntPropertyData)levelRowInfo;
                                var oldValue = scalingMaxLevelProp.Value;
                                scalingMaxLevelProp.Value = newScalingMax;
                                changes.Add($"ScalingMaxLevel: {oldValue} -> {newScalingMax}");
                            }
                        }
                    }
                    Debug.WriteLine($"Altered level {levelDataInputs.LevelName}: {string.Join(" | ", changes)}");
                }
            }
        }
    }

    public void ChangeAll(Func<int, int> func, Dictionary<string, AlterLevelDataInputs>? dict = null)
    {
        foreach (StructPropertyData entry in DataTable!.Data)
        {
            var inputs = dict?.GetValueOrDefault(entry.Name.Value.Value);

            foreach (PropertyData levelRowInfo in entry.Value)
            {
                var rowName = Helpers.GetRowNameTrimmed(levelRowInfo.Name.Value.Value);
                if (rowName == nameof(AlterLevelDataInputs.ScalingMinLevel))
                {
                    IntPropertyData scalingMinLevelProp = (IntPropertyData)levelRowInfo;
                    AlterData(entry.Name.Value.Value, scalingMinLevelProp, scalingMinLevelProp.Value, inputs?.ScalingMinLevel ?? func(scalingMinLevelProp.Value));
                }
                else if (rowName == nameof(AlterLevelDataInputs.ScalingMaxLevel))
                {
                    IntPropertyData scalingMaxLevelProp = (IntPropertyData)levelRowInfo;
                    AlterData(entry.Name.Value.Value, scalingMaxLevelProp, scalingMaxLevelProp.Value, inputs?.ScalingMaxLevel ?? func(scalingMaxLevelProp.Value));
                }
            }
        }
        Console.WriteLine("Finished altering all level data entries.");
    }

    private static void AlterData(string entry, PropertyData levelRowInfo, int oldValue, int newValue)
    {
        ((IntPropertyData)levelRowInfo).Value = newValue;
        Debug.WriteLine($"Changed {Helpers.GetRowNameTrimmed(levelRowInfo.Name.Value.Value)} for {entry}: {oldValue} -> {newValue}");
    }
}

public record AlterLevelDataInputs
{
    public string? LevelName {  get; set; }
    public int? ScalingMinLevel { get; set; }
    public int? ScalingMaxLevel { get; set; }
}