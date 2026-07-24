using Expedition33_ModCreator.Edits;
using Expedition33_ModCreator.Edits.Gameplay.Battle.ScalingSystem.BalancingTables.Content;
using Expedition33_ModCreator.Edits.Gameplay.Battle.ScalingSystem.Content.Normal_Difficulty;
using Expedition33_ModCreator.Edits.Gameplay.LevelData;
using Expedition33_ModCreator.Edits.jRPGTemplate.Datatables;

namespace Expedition33_ModCreator.Mods;

public static class Joac_Rebalance
{
    private static readonly string filesPath = "C:\\Users\\jak-a\\Desktop\\legacy";

    private static readonly string modOutputPath = Path.Combine(Directory.GetCurrentDirectory(), "output", $"{nameof(Joac_Rebalance)}_3_P");

    private static readonly AlterEnemyInputs SM_Boss_Eveque = new()
    {
        BreakBarHPPercent = 50,
        EnemyScaling = new()
        {
            HP = new(1.1, true),
            PhysicalAttack = 1.25
        }
    };
    private static readonly AlterEnemyInputs L_LumiereCitizen = new()
    {
        EnemyScaling = new()
        {
            HP = new(1.1, true),
            PhysicalAttack = 0.75
        }
    };
    private static readonly List<AlterEnemyInputs> alterEnemyInputs =
    [
        new AlterEnemyInputs
        {
            Enemy = "SM_Boss_Eveque",
            BreakBarHPPercent = SM_Boss_Eveque.BreakBarHPPercent,
            EnemyScaling = SM_Boss_Eveque.EnemyScaling
        },
        new AlterEnemyInputs
        {
            Enemy = "SM_Boss_EvequeLuneScript",
            BreakBarHPPercent = SM_Boss_Eveque.BreakBarHPPercent,
            EnemyScaling = SM_Boss_Eveque.EnemyScaling
        },
        new AlterEnemyInputs
        {
            Enemy = "AS_PotatoBag_Boss",
            EnemyScaling = new()
            {
                //HP = 1.35,
                PhysicalAttack = 1.1
            }
        },
        new AlterEnemyInputs
        {
            Enemy = "GO_Goblu",
            BreakBarHPPercent = 70,
            EnemyScaling = new()
            {
                //HP = 2.5,
                PhysicalAttack = 1.35
            }
        },
        new AlterEnemyInputs
        {
            Enemy = "EN_Francois",
            EnemyScaling = new()
            {
                //HP = 2.5
            }
        },
        new AlterEnemyInputs
        {
            Enemy = "FB_DuallisteLR",
            //BreakBarHPPercent = 75,
            EnemyScaling = new()
            {
                //HP = 1.4
            }
        },
        new AlterEnemyInputs
        {
            Enemy = "FB_Dualliste_Phase1",
            BreakBarHPPercent = 70,
            EnemyScaling = new()
            {
                //HP = 0.6,
                PhysicalAttack = 1.2
            }
        },
        new AlterEnemyInputs
        {
            Enemy = "MM_MirrorRenoir",
            BreakBarHPPercent = 80,
            EnemyScaling = new()
            {
                HP = new(1.1, true),
                PhysicalAttack = 1.35,
                Speed = 1.1
            }
        },
        new AlterEnemyInputs
        {
            Enemy = "L_LumiereCitizen",
            EnemyScaling = L_LumiereCitizen.EnemyScaling
        },
        new AlterEnemyInputs
        {
            Enemy = "SI_Axon_Sirene",
            EnemyScaling = new()
            {
                //HP = new(1.1, true)
            }
        },
        new AlterEnemyInputs
        {
            Enemy = "MF_Axon_Visages",
            EnemyScaling = new()
            {
                //HP = 1.5
            }
        },
        new AlterEnemyInputs
        {
            Enemy = "RC_Alicia",
            EnemyScaling = new()
            {
                HP = new(1.2, true)
            }
        },
        new AlterEnemyInputs
        {
            Enemy = "L_LumiereCitizen_Fleuret_Female",
            EnemyScaling = L_LumiereCitizen.EnemyScaling
        },
        new AlterEnemyInputs
        {
            Enemy = "L_LumiereCitizen_Fleuret_Male",
            EnemyScaling = L_LumiereCitizen.EnemyScaling
        },
        new AlterEnemyInputs
        {
            Enemy = "L_LumiereCitizen_Mage_Female",
            EnemyScaling = L_LumiereCitizen.EnemyScaling
        },
        new AlterEnemyInputs
        {
            Enemy = "L_LumiereCitizen_Mage_Male",
            EnemyScaling = L_LumiereCitizen.EnemyScaling
        },
        new AlterEnemyInputs
        {
            Enemy = "L_LumiereCitizen_GunSword_Female",
            EnemyScaling = L_LumiereCitizen.EnemyScaling
        },
        new AlterEnemyInputs
        {
            Enemy = "L_LumiereCitizen_GunSword_Male",
            EnemyScaling = L_LumiereCitizen.EnemyScaling
        },
        new AlterEnemyInputs
        {
            Enemy = "L_LumiereCitizen_GunSword_Female",
            EnemyScaling = L_LumiereCitizen.EnemyScaling
        },
        new AlterEnemyInputs
        {
            Enemy = "MO_Boss_Paintress",
            EnemyScaling = new()
            {
                //HP = 2.4375,
                PhysicalAttack = 1.3,
                Speed = 1.25
            }
        },
        new AlterEnemyInputs
        {
            Enemy = "L_Boss_Curator",
            BreakBarHPPercent = 70
        },
        new AlterEnemyInputs
        {
            Enemy = "FB_Dualliste_Phase2",
            EnemyScaling = new()
            {
                //HP = 4.5,
                PhysicalAttack = 1.1
            }
        },
        new AlterEnemyInputs
        {
            Enemy = "MF_MoissonneuseMaskJoy",
            EnemyScaling = new()
            {
                //HP = 1.1
                HP = new(1.15, true)
            }
        },
        new AlterEnemyInputs
        {
            Enemy = "MF_Chapelier_MaskSadness",
            EnemyScaling = new()
            {
                //HP = 0.8,
                HP = new(1.2, true),
                Speed = 1.1
            }
        },
        new AlterEnemyInputs
        {
            Enemy = "MF_Boucheclier_MaskAnger",
            EnemyScaling = new()
            {
                //HP = 1.3,
                Speed = 1.1
            }
        },
        new AlterEnemyInputs
        {
            Enemy = "FinalBoss_Verso",
            EnemyScaling = new()
            {
                //HP = 7,
                HP = new(1.2, true),
                PhysicalAttack = 0.4
            }
        },
        new AlterEnemyInputs
        {
            Enemy = "FinalBoss_Maelle",
            EnemyScaling = new()
            {
                //HP = 7,
                HP = new(1.2, true),
                PhysicalAttack = 0.4
            }
        },
        new AlterEnemyInputs
        {
            Enemy = "ML_PaintressIntro",
            EnemyScaling = new()
            {
                Speed = 1
            }
        },
        new AlterEnemyInputs
        {
            Enemy = "MF_Axon_MaskKeeper_VisagesPhase2",
            EnemyScaling = new()
            {
                //HP = 1.875,
                PhysicalAttack = 1.05
            }
        },
        new AlterEnemyInputs
        {
            Enemy = "OL_MirrorRenoir_FirstFight",
            BreakBarHPPercent = 80,
            EnemyScaling = new()
            {
                //HP = 1.875,
                PhysicalAttack = 1.1,
                Speed = 1.1
            }
        },
        new AlterEnemyInputs
        {
            Enemy = "GV_Sciel_Arena",
            EnemyScaling = new()
            {
                //HP = 1.25
            }
        },
        new AlterEnemyInputs
        {
            Enemy = "MM_Stalact_GradientAttackTutorial",
            EnemyScaling = new()
            {
                //HP = 1.5,
                Speed = 1.1
            }
        },
        new AlterEnemyInputs
        {
            Enemy = "SC_LampMaster",
            BreakBarHPPercent = 80,
            EnemyScaling = new()
            {
                //HP = 1.1,
                Speed = 1
            }
        },
        new AlterEnemyInputs
        {
            Enemy = "SC_MirrorRenoir_GustaveEnd",
            EnemyScaling = new()
            {
                Speed = 0.6
            }
        },
        new AlterEnemyInputs
        {
            Enemy = "SM_Boss_Eveque_ShieldTutorial",
            BreakBarHPPercent = SM_Boss_Eveque.BreakBarHPPercent,
            EnemyScaling = SM_Boss_Eveque.EnemyScaling
        }
    ];

    private static readonly List<(string, double)> alterEnemySkillsInputs =
    [
        ("SM_Boss_Eveque_AoEGround", 0.7),
        ("SM_Boss_Eveque_CastUltimate", 0.45),
        ("AS_PotatoBag_Boss_FreeAimExplosion", 0.25),
        ("SC_Lampmaster_Skill6", 0.3),
        ("SC_Lampmaster_Skill7", 0.25),
        ("SC_Lampmaster_Skill7_simple", 0.3),
        ("SC_Lampmaster_Skill9", 0.9),
        ("FB_DuallisteLR_Telluriforce", 0.4),
        ("FB_DuallisteLR_StormBlood", 0.45),
        ("FB_DuallisteLR_Combo1", 0.45),
        ("FB_DuallisteLR_Combo2", 0.5),
        ("MM_MirrorRenoir_Skill6_Masks", 0.15),
        ("MM_MirrorRenoir_Skill8_ChromaWaves", 0.24),
        ("MM_MirrorRenoir_BernastRoar", 0.42),
        ("MF_MaskKeeper_Skill3_IcyRage", 0.18),
        ("MF_MaskKeeper_Skill6B_FleuretDanse", 0.18)
    ];

    private static readonly List<AlterLevelDataInputs> alterLevelDataInputs =
    [
        new AlterLevelDataInputs
        {
            LevelName = "Lumiere",
            ScalingMinLevel = 48,
            ScalingMaxLevel = 70
        }/*,
        new AlterLevelDataInputs
        {
            LevelName = "ForgottenBattlefield",
            ScalingMinLevel = 20
        }*/
    ];

    public static void Run()
    {
        AlterExpNeeded();
        AlterEnemies();
        AlterEnemySkills();
        AlterLevelData();
        AlterEnemyDifficultyStats();
    }

    private static void AlterExpNeeded()
    {
        DT_jRPG_Levels levels = new(filesPath, modOutputPath);
        //levels.Run((oldValue) => Math.Ceiling(oldValue * 1.15));
        levels.AlterWithSpecialFuntion();
        levels.SaveChanges();
    }

    private static void AlterEnemies()
    {
        DT_jRPG_Enemies enemies = new(filesPath, modOutputPath);
        enemies.Run(alterEnemyInputs);
        enemies.SaveChanges();
    }

    private static void AlterEnemySkills()
    {
        DT_Balancing_EnemySkills enemySkills = new(filesPath, modOutputPath);
        enemySkills.Run(alterEnemySkillsInputs);
        enemySkills.SaveChanges();
    }

    private static void AlterLevelData()
    {
        DT_LevelData levelData = new(filesPath, modOutputPath);
        levelData.Run(alterLevelDataInputs);
        levelData.SaveChanges();
    }

    private static void AlterEnemyDifficultyStats()
    {
        DT_EnemyArchetype_Alpha enemyArchetype_Alpha = new(filesPath, modOutputPath);
        enemyArchetype_Alpha.SetToOtherDifficultyValues(Difficulty.Hard);
        enemyArchetype_Alpha.SaveChanges();

        DT_EnemyArchetype_Boss enemyArchetype_Boss = new(filesPath, modOutputPath);
        enemyArchetype_Boss.SetToOtherDifficultyValues(Difficulty.Hard);
        enemyArchetype_Boss.SaveChanges();

        DT_EnemyArchetype_Elite enemyArchetype_Elite = new(filesPath, modOutputPath);
        enemyArchetype_Elite.SetToOtherDifficultyValues(Difficulty.Hard);
        enemyArchetype_Elite.SaveChanges();

        DT_EnemyArchetype_Elusive enemyArchetype_Elusive = new(filesPath, modOutputPath);
        enemyArchetype_Elusive.SetToOtherDifficultyValues(Difficulty.Hard);
        enemyArchetype_Elusive.SaveChanges();

        DT_EnemyArchetype_Petank enemyArchetype_Petank = new(filesPath, modOutputPath);
        enemyArchetype_Petank.SetToOtherDifficultyValues(Difficulty.Hard);
        enemyArchetype_Petank.SaveChanges();

        DT_EnemyArchetype_Regular enemyArchetype_Regular = new(filesPath, modOutputPath);
        enemyArchetype_Regular.SetToOtherDifficultyValues(Difficulty.Hard);
        enemyArchetype_Regular.SaveChanges();

        DT_EnemyArchetype_Strong enemyArchetype_Strong = new(filesPath, modOutputPath);
        enemyArchetype_Strong.SetToOtherDifficultyValues(Difficulty.Hard);
        enemyArchetype_Strong.SaveChanges();

        DT_EnemyArchetype_Weak enemyArchetype_Weak = new(filesPath, modOutputPath);
        enemyArchetype_Weak.SetToOtherDifficultyValues(Difficulty.Hard);
        enemyArchetype_Weak.SaveChanges();
    }
}
