namespace Expedition33_ModCreator.Edits.Gameplay.Battle.ScalingSystem.Content.Normal_Difficulty;

public class DT_EnemyArchetype_Strong : EnemyArchetypeBase
{
    protected override string AssetPath => "Sandfall\\Content\\Gameplay\\Battle\\ScalingSystem\\Content\\Normal_Difficulty";
    protected override string AssetName => "DT_EnemyArchetype_Strong.uasset";

    protected override string Archetype => "Strong";
    protected override Difficulty Difficulty => Difficulty.Normal;

    public DT_EnemyArchetype_Strong(string filesPath, string modOutputRoot) : base(filesPath, modOutputRoot)
    {

    }

    public override void Run(object o)
    {
        base.Run(o);
    }
}
