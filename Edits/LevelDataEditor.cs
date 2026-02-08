using Expedition33_ModCreator.Edits.Base;
using System.Diagnostics;
using UAssetAPI.PropertyTypes.Objects;
using UAssetAPI.PropertyTypes.Structs;

namespace Expedition33_ModCreator.Edits;

public class LevelDataEditor(string filesPath, string modOutputRoot) : DataTableEditor<List<AlterLevelDataInputs>>(filesPath, modOutputRoot)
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
                        var rowName = levelRowInfo.Name.Value.Value;
                        if (Helpers.GetRowNameTrimmed(rowName) == nameof(AlterLevelDataInputs.ScalingMinLevel))
                        {
                            if (levelDataInputs.ScalingMinLevel is int newScalingMin)
                            {
                                IntPropertyData scalingMinLevelProp = (IntPropertyData)levelRowInfo;
                                var oldValue = scalingMinLevelProp.Value;
                                scalingMinLevelProp.Value = newScalingMin;
                                changes.Add($"ScalingMinLevel: {oldValue} -> {newScalingMin}");
                            }
                        }
                        else if (Helpers.GetRowNameTrimmed(rowName) == nameof(AlterLevelDataInputs.ScalingMaxLevel))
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
}

public record AlterLevelDataInputs
{
    public string? LevelName {  get; set; }
    public int? ScalingMinLevel { get; set; }
    public int? ScalingMaxLevel { get; set; }
}