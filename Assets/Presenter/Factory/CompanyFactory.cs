using UnityEngine;

public class CompanyFactory : MonoBehaviour
{
    public Company Generate(TechBonuses techBonuses)
    {
        return new Company(techBonuses.BananaTechMultiplicator, techBonuses.BananaCost, techBonuses.BananaTimeMultiplicatorBonus, 
            techBonuses.BaseBananaTimeMultiplicator,techBonuses.AgentCount,techBonuses.AgentsRowMaxCount);
    }
}
