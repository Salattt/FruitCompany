public class Agent
{
    public int Id { get; }
    public int WealthBonus { get; }
    public int AttackBonus { get; }
    public int DefenseBonus { get; }
    public int LeftRelationBonus { get; }
    public int RightRelationBonus { get; }

    public Agent(int id, int wealthBonus, int attackBonus, int defenseBonus, int leftRelationBonus, int rightRelationBonus)
    {
        Id = id;
        WealthBonus = wealthBonus;
        AttackBonus = attackBonus;
        DefenseBonus = defenseBonus;
        LeftRelationBonus = leftRelationBonus;
        RightRelationBonus = rightRelationBonus;
    }
}
