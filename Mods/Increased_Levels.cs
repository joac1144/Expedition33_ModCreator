using Expedition33_ModCreator.Edits.Gameplay.LevelData;
using Expedition33_ModCreator.Edits.jRPGTemplate.Datatables;

namespace Expedition33_ModCreator.Mods;

public static class Increased_Levels
{
    private static readonly string filesPath = "C:\\Users\\jak-a\\Desktop\\legacy";

    private static readonly string modOutputPath = Path.Combine(Directory.GetCurrentDirectory(), "output", $"{nameof(Increased_Levels)}_P");

    private static readonly Dictionary<string, AlterLevelDataInputs> alterLevelDataInputs = new()
    {
        { "SpringMeadows", new AlterLevelDataInputs() { ScalingMinLevel = 8, ScalingMaxLevel = 8 } },
        { "GoblusLair", new AlterLevelDataInputs() { ScalingMinLevel = 14, ScalingMaxLevel = 14 } },
        { "AncientSanctuary", new AlterLevelDataInputs() { ScalingMinLevel = 19, ScalingMaxLevel = 19 } },
        { "GestralVillage", new AlterLevelDataInputs() { ScalingMinLevel = 23, ScalingMaxLevel = 23 } },
        { "EsquieNest", new AlterLevelDataInputs() { ScalingMinLevel = 25, ScalingMaxLevel = 25 } },
        { "SeaCliff", new AlterLevelDataInputs() { ScalingMinLevel = 29, ScalingMaxLevel = 29 } },
        { "ForgottenBattlefield", new AlterLevelDataInputs() { ScalingMinLevel = 33, ScalingMaxLevel = 33 } },
        { "MonocoStation", new AlterLevelDataInputs() { ScalingMinLevel = 36, ScalingMaxLevel = 36 } },
        { "OldLumiere", new AlterLevelDataInputs() { ScalingMinLevel = 40, ScalingMaxLevel = 40 } },
        { "Visages", new AlterLevelDataInputs() { ScalingMinLevel = 45, ScalingMaxLevel = 45 } },
        { "Sirene", new AlterLevelDataInputs() { ScalingMinLevel = 51, ScalingMaxLevel = 51 } },
        { "Monolith_Interior_Climb", new AlterLevelDataInputs() { ScalingMinLevel = 58, ScalingMaxLevel = 58 } },
        { "Monolith_Exterior_Peak", new AlterLevelDataInputs() { ScalingMinLevel = 59, ScalingMaxLevel = 59 } },
        { "Lumiere", new AlterLevelDataInputs() { ScalingMinLevel = 60, ScalingMaxLevel = 75 } }
    };

    public static void Run()
    {
        AlterExpNeeded();
        AlterLevelData();
    }

    private static void AlterExpNeeded()
    {
        DT_jRPG_Levels levels = new(filesPath, modOutputPath);
        levels.Run((oldValue) => Math.Ceiling(oldValue * 1.25));
        levels.SaveChanges();
    }

    private static void AlterLevelData()
    {
        DT_LevelData levelData = new(filesPath, modOutputPath);
        levelData.ChangeAll(level => level + 5, alterLevelDataInputs);
        levelData.SaveChanges();
    }
}
