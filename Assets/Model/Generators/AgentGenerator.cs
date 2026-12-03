using System;
using System.Collections.Generic;
using Random = UnityEngine.Random;

public class AgentGenerator
{
    private IReadOnlyList<int> _possibleAgentsId;

    public AgentGenerator(IReadOnlyList<int> possibleAgentsId)
    {
        _possibleAgentsId = possibleAgentsId;  
    }
    
    public List<int> GenerateAgents(int agentCount)
    {
        if (agentCount <= 0)
            throw new ArgumentOutOfRangeException(nameof(agentCount));
        
        List<int> agents = new List<int>();

        for (int i = 0; i < agentCount; i++)
        {
            agents.Add(_possibleAgentsId[Random.Range(0, _possibleAgentsId.Count)]);
        }
        
        return agents;
    }
}
