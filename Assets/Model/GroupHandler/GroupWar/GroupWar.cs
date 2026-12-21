using System.Collections.Generic;

public class GroupWar
{
    public void Update(IReadOnlyDictionary<int,GroupModel> groupsById, List<(int,int)> wars)
    {
        PerformAttack(groupsById, CalculateAttackOnGroup(wars, groupsById));
    }

    private void PerformAttack(IReadOnlyDictionary<int,GroupModel> groupsById, Dictionary<int, int> attacks)
    {
        foreach (var attack in attacks)
        {
            groupsById[attack.Key].GetAttacked(attack.Value);
        }
    }
    
    private Dictionary<int, int> CalculateAttackOnGroup(List<(int,int)> wars, IReadOnlyDictionary<int,GroupModel> groupsById)
    {
        Dictionary<int, int> attacks = new Dictionary<int, int>();
        
        foreach (var war in wars)
        {
            if (attacks.ContainsKey(war.Item1))
                attacks[war.Item1] += groupsById[war.Item2].Attack;
            else
                attacks.Add(war.Item1, groupsById[war.Item2].Attack);
        }
        
        return attacks;
    }
}
