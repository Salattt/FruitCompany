using System.Collections.Generic;

public class TechBonuses : IAgentTechBonuses,ICompanyTechBonuses,IIslandTechBonuses
{
    public IReadOnlyList<int> PossibleAgents { get; }
    public float BananaTechMultiplicator { get;}
    public float BaseBananaTimeMultiplicator { get; }
    public float BananaTimeMultiplicatorBonus { get;  }
    public int BaseBananaProduction { get;}
    public float BananaProductionFrequency { get; }
    public int AgentCount { get;}
    public int AgentsRowMaxCount { get;}
    public float AgentUpdateFrequency { get; }
    
    public TechBonuses(float  bananaTechMultiplicator, int baseBananaProduction, float bananaTimeMultiplicatorBonus, 
        float baseBananaTimeMultiplicatorBonus, int agentCount, int agentsRowMaxCount,float agentUpdateFrequency,float bananaProductionFrequency,List<int> possibleAgents)
    {
        BananaTechMultiplicator = bananaTechMultiplicator;
        BaseBananaProduction = baseBananaProduction;
        BaseBananaTimeMultiplicator = baseBananaTimeMultiplicatorBonus;
        AgentCount = agentCount;
        BananaTimeMultiplicatorBonus =  bananaTimeMultiplicatorBonus;
        PossibleAgents = possibleAgents;
        AgentsRowMaxCount = agentsRowMaxCount;
        AgentUpdateFrequency = agentUpdateFrequency;
        BananaProductionFrequency = bananaProductionFrequency;
    }
}
