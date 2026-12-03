using System;
using System.Collections.Generic;

public class AgentHolder
{
    private Queue<List<Agent>> _agents;

    public Agent GetAgent(int agentPosition)
    {
        List<Agent>  agents = _agents.Dequeue();

        if (agents.Count <= agentPosition)
            throw new ArgumentOutOfRangeException(nameof(agentPosition));
        
        return agents[agentPosition];
    }

    public void AddAgent(List<Agent> newAgents)
    {
        if (newAgents.Count == 0)
            throw new ArgumentOutOfRangeException(nameof(newAgents));
        
        _agents.Enqueue(newAgents);
    }

    public int GetAgentLineCount()
    {
        return _agents.Count;
    }
}
