using UnityEngine;

internal enum Outcome { Hit, Block, Counter }

internal static class Clash
{
    internal static Outcome Roll(int advantage = 0) => Resolve(Random.value, advantage);

    internal static Outcome Resolve(float roll, int advantage)
    {
        if (roll < .5f)
            return Outcome.Block;
        return roll < .75f + .07f * advantage ? Outcome.Hit : Outcome.Counter;
    }

    internal static void AgainstMonster(BlockZillaBehaviour monster, IMonsterRival rival, bool monsterAttacks)
    {
        if (!monster.IsThreat || monster.isSpawning || !rival.IsStanding)
            return;
        int advantage = rival is Citizen_Blockman ? 1 : 0;
        Contact(monster, rival, monsterAttacks, Roll(monsterAttacks ? -advantage : advantage));
    }

    static void Contact(BlockZillaBehaviour monster, IMonsterRival rival, bool monsterAttacks, Outcome outcome)
    {
        bool hero = rival is Citizen_Blockman;
        var up = monster.transform.up;
        Vector3 chest = monster.transform.position + up * .95f;
        Vector3 opponent = rival.Place + up * (hero ? .09f : .91f);
        ClashEffect.Show(outcome, monsterAttacks ? chest : opponent, monsterAttacks ? opponent : chest, up);
        if (outcome == Outcome.Block)
            return;
        bool monsterScores = monsterAttacks == (outcome == Outcome.Hit);
        if (monsterScores)
        {
            float strength = rival is Citizen_Blockman defender ? defender.stats.MaxHealth : Military.RobotRules.Health;
            rival.TakeHit(strength / 5f);
            return;
        }
        if (hero)
            ComicPunch.Show(chest, up);
        Military.ArmyRules.Hurt(monster, monster.MaxHealth / 5f);
        if (rival is Citizen_Blockman winner && !monster.IsThreat)
            winner.Interventions.TryUse();
    }
}
