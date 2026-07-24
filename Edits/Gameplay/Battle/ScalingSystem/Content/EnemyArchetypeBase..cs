using Expedition33_ModCreator.Edits.Base;
using System.Diagnostics;
using UAssetAPI;
using UAssetAPI.ExportTypes;
using UAssetAPI.PropertyTypes.Objects;
using UAssetAPI.PropertyTypes.Structs;
using UAssetAPI.UnrealTypes;

namespace Expedition33_ModCreator.Edits.Gameplay.Battle.ScalingSystem.Content;

public abstract class EnemyArchetypeBase : DataTableAsset<object>
{
    protected abstract string Archetype { get; }
    protected abstract Difficulty Difficulty { get; }

    public EnemyArchetypeBase(string filesPath, string modOutputRoot) : base(filesPath, modOutputRoot)
    {

    }

    public void SetToOtherDifficultyValues(Difficulty fromDifficulty)
    {
        // Load the HP value for each level into a dictionary
        string fromDifficultyAssetPath = $"Sandfall\\Content\\Gameplay\\Battle\\ScalingSystem\\Content\\{fromDifficulty}_Difficulty";
        string fromDifficultyAssetName = GetDifficultyAssetName(fromDifficulty);
        UAsset fromDiffAsset = new(Path.Combine(FilesPath, fromDifficultyAssetPath, fromDifficultyAssetName), EngineVersion.VER_UE5_4, _usmap);
        var fromDiffExports = fromDiffAsset.Exports;
        var export1 = fromDiffExports[0];
        var fromDiffDataTable = (export1 as DataTableExport)!.Table;

        Dictionary<int, int> fromDiffHPValues = [];

        foreach (StructPropertyData entry in fromDiffDataTable.Data)
        {
            IntPropertyData lvl = (IntPropertyData)entry["Level_26_C91160174BDDE0B34E9F96AAE366C0D5"];
            IntPropertyData hp = (IntPropertyData)entry["HP_27_9B8F0EF14EBC6DBDE30E86A7FFE48646"];
            fromDiffHPValues[lvl.Value] = hp.Value;
        }

        double latestMultiplier = 0;
        // Now, iterate through the current DataTable and set the HP values to the target difficulty values
        foreach (StructPropertyData entry in DataTable!.Data)
        {
            IntPropertyData lvl = (IntPropertyData)entry["Level_26_C91160174BDDE0B34E9F96AAE366C0D5"];
            if (fromDiffHPValues.TryGetValue(lvl.Value, out int newHp))
            {
                IntPropertyData hpData = (IntPropertyData)entry["HP_27_9B8F0EF14EBC6DBDE30E86A7FFE48646"];
                var oldHp = hpData.Value;
                if (newHp != 1)
                {
                    hpData.Value = newHp;
                    latestMultiplier = (double)newHp / (double)oldHp;
                    Debug.WriteLine($"Altered HP for [{Archetype} | {Difficulty} -> {fromDifficulty}] for level {lvl.Value}: {oldHp} -> {newHp} ({latestMultiplier})");
                }
                else
                {
                    var roundedMultipler = Math.Round(latestMultiplier, 3);
                    newHp = (int)Math.Round(oldHp * roundedMultipler);
                    hpData.Value = newHp;
                    Debug.WriteLine($"Altered HP for [{Archetype} | {Difficulty} -> {fromDifficulty}] for level {lvl.Value}: {oldHp} -> {newHp} ({(double)newHp / (double)oldHp})");
                    //Debug.WriteLine($"Skipped altering HP for [{Archetype} | {Difficulty} -> {fromDifficulty}] for level {lvl.Value}: {oldHp} -> {newHp}");
                }
            }
        }
    }

    private string GetDifficultyAssetName(Difficulty difficulty)
    {
        return difficulty switch
        {
            Difficulty.Easy => $"DT_EnemyArchetype_{Archetype}_Easy.uasset",
            Difficulty.Normal => $"DT_EnemyArchetype_{Archetype}.uasset",
            Difficulty.Hard => $"DT_EnemyArchetype_{Archetype}_Hard.uasset",
            _ => throw new ArgumentException($"Invalid difficulty: {difficulty}")
        };
    }
}
