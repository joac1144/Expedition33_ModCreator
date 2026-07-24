namespace Expedition33_ModCreator.Edits.Gameplay.Battle.ScalingSystem.Content.Normal_Difficulty;

public class DT_EnemyArchetype_Petank : EnemyArchetypeBase
{
    protected override string AssetPath => "Sandfall\\Content\\Gameplay\\Battle\\ScalingSystem\\Content\\Normal_Difficulty";
    protected override string AssetName => "DT_EnemyArchetype_Petank.uasset";

    protected override string Archetype => "Petank";
    protected override Difficulty Difficulty => Difficulty.Normal;

    public DT_EnemyArchetype_Petank(string filesPath, string modOutputRoot) : base(filesPath, modOutputRoot)
    {

    }

    public override void Run(object o)
    {
        base.Run(o);
    }
}
