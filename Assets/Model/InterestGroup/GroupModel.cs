using System;

public class GroupModel : IReadOnlyGroupModel
{
    public event Action<GroupModel> GetDefeated;
    
    public int Id{get;}
    public int AttackInvestChance { get; }
    public int DefenseInvestChance { get; }
    public int WealthInvestChance { get; }
    public int Attack{get; private set;}
    public int Wealth{get; private set;}
    public int Defense{get; private set;}
    
    
    
    public GroupModel(int id,int attackInvestChance,int defenseInvestChance,int wealthInvestChance, 
        int startAttackValue, int startDefenseValue, int startWealthValue)
    {
        Id = id;
        AttackInvestChance = attackInvestChance;
        DefenseInvestChance = defenseInvestChance;
        WealthInvestChance = wealthInvestChance;
        Attack = startAttackValue;
        Defense = startDefenseValue;
        Wealth = startWealthValue;
    }

    public void GetAttacked(int enemyAttack)
    {
        if (enemyAttack <= Defense) 
            return;
        
        Wealth -= enemyAttack - Defense;
            
        CheckDefeated();
    }

    public void ChangeStats(int attackChange, int defenseChange,int wealthChange)
    {
        Attack += attackChange;
        Defense += defenseChange;
        Wealth += wealthChange;

        if (Attack < 0)
            Attack = 0;
        
        if (Defense < 0)
            Defense = 0;
        
        CheckDefeated();
    }
    
    private void CheckDefeated()
    {
        if(Wealth < 0)
            GetDefeated?.Invoke(this);
    }
}
