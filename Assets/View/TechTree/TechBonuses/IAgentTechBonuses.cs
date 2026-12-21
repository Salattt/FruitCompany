using System.Collections.Generic;

public interface IAgentTechBonuses
{
    public IReadOnlyList<int> PossibleAgents { get; }
    
    public int AgentCount { get;}
    public int AgentsRowMaxCount { get;}
    public float AgentUpdateFrequency { get; }
    
}
