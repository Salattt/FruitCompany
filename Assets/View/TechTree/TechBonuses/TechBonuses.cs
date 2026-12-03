using System.Collections.Generic;

public class TechBonuses
{
    public IReadOnlyList<int> PossibleAgents { get; }
    public float BananaTechMultiplicator { get;}
    public float BaseBananaTimeMultiplicator { get; private set; }
    public float BananaTimeMultiplicatorBonus { get; private set; }
    public int BananaCost { get;}
    public int AgentCount { get;}
    public int AgentsRowMaxCount { get;}
    public float AgentUpdateFrequency { get; }
    
    public TechBonuses(float  bananaTechMultiplicator, int bananaCost, float bananaTimeMultiplicatorBonus, 
        float baseBananaTimeMultiplicatorBonus, int agentCount, int agentsRowMaxCount,float agentUpdateFrequency,List<int> possibleAgents)
    {
        BananaTechMultiplicator = bananaTechMultiplicator;
        BananaCost = bananaCost;
        BaseBananaTimeMultiplicator = baseBananaTimeMultiplicatorBonus;
        AgentCount = agentCount;
        BananaTimeMultiplicatorBonus =  bananaTimeMultiplicatorBonus;
        PossibleAgents = possibleAgents;
        AgentsRowMaxCount = agentsRowMaxCount;
        AgentUpdateFrequency = agentUpdateFrequency;
    }
}
