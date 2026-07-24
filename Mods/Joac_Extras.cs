using Expedition33_ModCreator.Edits.Gameplay.CharacterCustomization.Data;
using Expedition33_ModCreator.Edits.jRPGTemplate.Datatables;
using Expedition33_ModCreator.Edits.StringTables;
using Expedition33_ModCreator.Edits.StringTables.Gameplay;

namespace Expedition33_ModCreator.Mods;

public static class Joac_Extras
{
    private static readonly string filesPath = "C:\\Users\\jak-a\\Desktop\\legacy";

    private static readonly string modOutputPath = Path.Combine(Directory.GetCurrentDirectory(), "output", $"{nameof(Joac_Extras)}_P");

    public static void Run()
    {
        /*IncludeEnemyInternalNameInStringName();
        IncludeEnemySkillInternalNameInDisplayName();*/

        GetAllOutfitsInPrologue();
    }

    private static void IncludeEnemyInternalNameInStringName()
    {
        ST_Enemies_Name enemyNames = new(filesPath, modOutputPath);
        enemyNames.IncludeInternalName2();
        //enemyNames.IncludeInternalName();
        enemyNames.SaveChanges();
    }

    private static void IncludeEnemySkillInternalNameInDisplayName()
    {
        ST_Enemies_Skills enemySkills = new(filesPath, modOutputPath);
        enemySkills.IncludeInternalName();
        enemySkills.SaveChanges();
    }

    private static void GetAllOutfitsInPrologue()
    {
        DT_jRPG_Enemies enemies = new(filesPath, modOutputPath);

        /*foreach (string outfit in DT_CharacterCustomizationItems.GustaveOutfits)
        {
            enemies.AddDropToEnemy("LU_Act1_Mime", outfit);
        }
        foreach (string face in DT_CharacterCustomizationItems.GustaveFaces)
        {
            enemies.AddDropToEnemy("SM_Lancelier", face);
        }

        foreach (string outfit in DT_CharacterCustomizationItems.LuneOutfits)
        {
            enemies.AddDropToEnemy("SM_Portier", outfit);
        }*/
        foreach (string face in DT_CharacterCustomizationItems.LuneFaces)
        {
            enemies.AddDropToEnemy("SM_Volester", face);
        }

        foreach (string outfit in DT_CharacterCustomizationItems.MaelleOutfits)
        {
            enemies.AddDropToEnemy("SM_Abbest", outfit);
        }
        foreach (string face in DT_CharacterCustomizationItems.MaelleFaces)
        {
            enemies.AddDropToEnemy("SM_Lancelier_Alpha", face);
        }

        foreach (string outfit in DT_CharacterCustomizationItems.ScielOutfits)
        {
            enemies.AddDropToEnemy("GO_Luster", outfit);
        }
        foreach (string face in DT_CharacterCustomizationItems.ScielFaces)
        {
            enemies.AddDropToEnemy("GO_Bruler", face);
        }

        foreach (string outfit in DT_CharacterCustomizationItems.VersoOutfits)
        {
            enemies.AddDropToEnemy("GO_Cruler", outfit);
        }
        foreach (string face in DT_CharacterCustomizationItems.VersoFaces)
        {
            enemies.AddDropToEnemy("GO_Demineur", face);
        }

        foreach (string outfit in DT_CharacterCustomizationItems.MonocoOutfits)
        {
            enemies.AddDropToEnemy("GO_Mime", outfit);
        }
        foreach (string face in DT_CharacterCustomizationItems.MonocoFaces)
        {
            enemies.AddDropToEnemy("GO_Bourgeon", face);
        }

        enemies.SaveChanges();
    }
}
