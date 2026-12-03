using System;
using Random = UnityEngine.Random;

public class GroupEconomy
{
    public void Invest(GroupModel group)
    {
        int randomResult = Random.Range(0, (group.AttackInvestChance + group.DefenseInvestChance + group.WealthInvestChance));

        if (randomResult < group.AttackInvestChance)
        {
            group.ChangeStats((int)(group.Wealth * EconomyConf.WealthToStatsMultiplicator),0,0);
            return;
        }

        if (randomResult < group.DefenseInvestChance + group.AttackInvestChance)
        {
            group.ChangeStats(0,(int)(group.Wealth * EconomyConf.WealthToStatsMultiplicator),0);
            return;
        }

        if (randomResult < group.DefenseInvestChance + group.AttackInvestChance + group.WealthInvestChance)
        {
            group.ChangeStats(0,0,(int)(group.Wealth * EconomyConf.WealthToStatsMultiplicator));
            return;
        }

        throw new ArgumentOutOfRangeException(nameof(randomResult));
    }
}
