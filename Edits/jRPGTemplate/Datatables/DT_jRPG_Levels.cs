using Expedition33_ModCreator.Edits.Base;
using System.Diagnostics;
using UAssetAPI.PropertyTypes.Objects;
using UAssetAPI.PropertyTypes.Structs;

namespace Expedition33_ModCreator.Edits.jRPGTemplate.Datatables;

public class DT_jRPG_Levels(string filesPath, string modOutputRoot) : DataTableAsset<Func<double, double>>(filesPath, modOutputRoot)
{
    protected override string AssetPath => "Sandfall\\Content\\jRPGTemplate\\Datatables";
    protected override string AssetName => "DT_jRPG_Levels.uasset";

    public override void Run(Func<double, double> function)
    {
        base.Run(function);

        List<StructPropertyData> entries = DataTable!.Data;
        for (int i = 1; i <= entries.Count; i++)
        {
            StructPropertyData entry = entries[i - 1];
            IntPropertyData expNeededPropertyData = (IntPropertyData)entry["ExperienceNeededToReachThisLevel_2_34A827D0478AC7DA58357FA2F3884115"];
            int expNeeded = expNeededPropertyData.Value;
            var newExpNeeded = function(expNeeded);
            expNeededPropertyData.Value = Convert.ToInt32(newExpNeeded);
            Debug.WriteLine($"Altered ExpNeeded for level {i}: {expNeeded} -> {newExpNeeded}");
        }
    }

    public void AlterWithSpecialFuntion()
    {
        List<StructPropertyData> entries = DataTable!.Data;
        for (int i = 1; i <= entries.Count; i++)
        {
            StructPropertyData entry = entries[i - 1];
            IntPropertyData expNeededPropertyData = (IntPropertyData)entry["ExperienceNeededToReachThisLevel_2_34A827D0478AC7DA58357FA2F3884115"];
            int expNeeded = expNeededPropertyData.Value;
            var multiplier = SimpleFormula(i);
            var newExpNeeded = Math.Round(expNeeded * multiplier);
            expNeededPropertyData.Value = Convert.ToInt32(newExpNeeded);
            Debug.WriteLine($"Altered ExpNeeded for level {i}: {expNeeded} -> {newExpNeeded} (multiplier: {multiplier})");
        }
    }

    private static double SimpleFormula(int level)
    {
        if (level >= 60) return 1;
        else if (level >= 25) return 1.1;
        else if (level >= 15) return 1.15;
        return 1;
    }
}
