using Expedition33_ModCreator.Edits;

namespace Expedition33_ModCreator.Mods;

public static class Joac_Rebalance
{
    private static readonly string filesPath = "C:\\Users\\jak-a\\Desktop\\legacy";

    private static readonly string modOutputPath = Path.Combine(Directory.GetCurrentDirectory(), "output", $"{nameof(Joac_Rebalance)}_P");

    private static readonly List<AlterEnemyInputs> alterEnemyInputs =
    [
        new AlterEnemyInputs
        {
            Enemy = "SM_Boss_Eveque",
            BreakBarHPPercent = 50,
            EnemyScaling = new()
            {
                HP = 1.5,
                PhysicalAttack = 1.25
            }
        },
        new AlterEnemyInputs
        {
            Enemy = "SM_Boss_EvequeLuneScript",
            BreakBarHPPercent = 50,
            EnemyScaling = new()
            {
                HP = 1.5,
                PhysicalAttack = 1.25
            }
        },
        new AlterEnemyInputs
        {
            Enemy = "AS_PotatoBag_Boss",
            EnemyScaling = new()
            {
                HP = 1.1,
                PhysicalAttack = 1.1
            }
        },
        new AlterEnemyInputs
        {
            Enemy = "GO_Goblu",
            BreakBarHPPercent = 70,
            EnemyScaling = new()
            {
                HP = 2,
                PhysicalAttack = 1.5
            }
        },
        new AlterEnemyInputs
        {
            Enemy = "EN_Francois",
            EnemyScaling = new()
            {
                HP = 3
            }
        },
        new AlterEnemyInputs
        {
            Enemy = "FB_DuallisteLR",
            BreakBarHPPercent = 75,
            EnemyScaling = new()
            {
                HP = 1.1
            }
        },
        new AlterEnemyInputs
        {
            Enemy = "FB_Dualliste_Phase1",
            BreakBarHPPercent = 70,
            EnemyScaling = new()
            {
                HP = 0.6,
                PhysicalAttack = 1.2
            }
        },
        new AlterEnemyInputs
        {
            Enemy = "MM_MirrorRenoir",
            BreakBarHPPercent = 80,
            EnemyScaling = new()
            {
                HP = 2,
                PhysicalAttack = 1.3,
                Speed = 1.1
            }
        },
        new AlterEnemyInputs
        {
            Enemy = "L_LumiereCitizen",
            EnemyScaling = new()
            {
                HP = 2,
                PhysicalAttack = 0.75
            }
        },
        new AlterEnemyInputs
        {
            Enemy = "SI_Axon_Sirene",
            EnemyScaling = new()
            {
                HP = 1.8
            }
        },
        new AlterEnemyInputs
        {
            Enemy = "RC_Alicia",
            EnemyScaling = new()
            {
                HP = 1.25
            }
        },
        new AlterEnemyInputs
        {
            Enemy = "L_LumiereCitizen_Fleuret_Female",
            EnemyScaling = new()
            {
                HP = 2,
                PhysicalAttack = 0.75
            }
        },
        new AlterEnemyInputs
        {
            Enemy = "L_LumiereCitizen_Fleuret_Male",
            EnemyScaling = new()
            {
                HP = 2,
                PhysicalAttack = 0.75
            }
        },
        new AlterEnemyInputs
        {
            Enemy = "L_LumiereCitizen_Mage_Female",
            EnemyScaling = new()
            {
                HP = 2,
                PhysicalAttack = 0.75
            }
        },
        new AlterEnemyInputs
        {
            Enemy = "L_LumiereCitizen_Mage_Male",
            EnemyScaling = new()
            {
                HP = 2,
                PhysicalAttack = 0.75
            }
        },
        new AlterEnemyInputs
        {
            Enemy = "L_LumiereCitizen_GunSword_Female",
            EnemyScaling = new()
            {
                HP = 2,
                PhysicalAttack = 0.75
            }
        },
        new AlterEnemyInputs
        {
            Enemy = "L_LumiereCitizen_GunSword_Male",
            EnemyScaling = new()
            {
                HP = 2,
                PhysicalAttack = 0.75
            }
        },
        new AlterEnemyInputs
        {
            Enemy = "L_LumiereCitizen_GunSword_Female",
            EnemyScaling = new()
            {
                HP = 2,
                PhysicalAttack = 0.75
            }
        },
        new AlterEnemyInputs
        {
            Enemy = "L_Boss_Curator",
            BreakBarHPPercent = 80
        },
        new AlterEnemyInputs
        {
            Enemy = "FB_Dualliste_Phase2",
            EnemyScaling = new()
            {
                HP = 4.5,
                PhysicalAttack = 1.1
            }
        },
        new AlterEnemyInputs
        {
            Enemy = "MF_MoissonneuseMaskJoy",
            EnemyScaling = new()
            {
                HP = 0.8
            }
        },
        new AlterEnemyInputs
        {
            Enemy = "MF_Chapelier_MaskSadness",
            EnemyScaling = new()
            {
                HP = 0.5
            }
        },
        new AlterEnemyInputs
        {
            Enemy = "MF_Boucheclier_MaskAnger",
            EnemyScaling = new()
            {
                HP = 1
            }
        },
        new AlterEnemyInputs
        {
            Enemy = "FinalBoss_Verso",
            EnemyScaling = new()
            {
                HP = 7,
                PhysicalAttack = 0.4
            }
        },
        new AlterEnemyInputs
        {
            Enemy = "FinalBoss_Maelle",
            EnemyScaling = new()
            {
                HP = 7,
                PhysicalAttack = 0.4
            }
        },
        new AlterEnemyInputs
        {
            Enemy = "MF_Axon_MaskKeeper_VisagesPhase2",
            EnemyScaling = new()
            {
                HP = 1.1,
                PhysicalAttack = 1.05
            }
        },
        new AlterEnemyInputs
        {
            Enemy = "OL_MirrorRenoir_FirstFight",
            BreakBarHPPercent = 80,
            EnemyScaling = new()
            {
                HP = 1.5,
                PhysicalAttack = 1.1,
                Speed = 1.1
            }
        },
        new AlterEnemyInputs
        {
            Enemy = "GV_Sciel_Arena",
            EnemyScaling = new()
            {
                HP = 1.25,
                PhysicalAttack = 0.875
            }
        },
        new AlterEnemyInputs
        {
            Enemy = "MM_Stalact_GradientAttackTutorial",
            EnemyScaling = new()
            {
                HP = 1.5,
                Speed = 1
            }
        },
        new AlterEnemyInputs
        {
            Enemy = "SC_LampMaster",
            BreakBarHPPercent = 80,
            EnemyScaling = new()
            {
                HP = 1.1,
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
            BreakBarHPPercent = 50,
            EnemyScaling = new()
            {
                HP = 1.5,
                PhysicalAttack = 1.25
            }
        }
    ];

    private static readonly List<(string, double)> alterEnemySkillsInputs =
    [
        ("AS_PotatoBag_Boss_FreeAimExplosion", 0.25),
        ("SC_Lampmaster_Skill6", 0.3),
        ("SC_Lampmaster_Skill7", 0.25),
        ("SC_Lampmaster_Skill7_simple", 0.3),
        ("FB_DuallisteLR_Telluriforce", 0.4),
        ("FB_DuallisteLR_StormBlood", 0.45),
        ("FB_DuallisteLR_Combo1", 0.45),
        ("FB_DuallisteLR_Combo2", 0.5),
        ("MM_MirrorRenoir_Skill6_Masks", 0.15),
        ("MM_MirrorRenoir_Skill8_ChromaWaves", 0.18)
    ];

    private static readonly List<AlterLevelDataInputs> alterLevelDataInputs =
    [
        new AlterLevelDataInputs
        {
            LevelName = "Lumiere",
            ScalingMinLevel = 50,
            ScalingMaxLevel = 70
        }
    ];

    public static void Run()
    {
        AlterExpNeeded();
        AlterEnemies();
        AlterEnemySkills();
        AlterLevelData();
    }

    private static void AlterExpNeeded()
    {
        ExpNeededEditor expNeededEditor = new(filesPath, modOutputPath);
        expNeededEditor.Run((oldValue) => Math.Ceiling(oldValue * 1.2));
        expNeededEditor.SaveChanges();
    }

    private static void AlterEnemies()
    {
        EnemiesEditor enemiesEditor = new(filesPath, modOutputPath);
        enemiesEditor.Run(alterEnemyInputs);
        enemiesEditor.SaveChanges();
    }

    private static void AlterEnemySkills()
    {
        EnemySkillsEditor enemySkillsEditor = new(filesPath, modOutputPath);
        enemySkillsEditor.Run(alterEnemySkillsInputs);
        enemySkillsEditor.SaveChanges();
    }

    private static void AlterLevelData()
    {
        LevelDataEditor levelDataEditor = new(filesPath, modOutputPath);
        levelDataEditor.Run(alterLevelDataInputs);
        levelDataEditor.SaveChanges();
    }
}
