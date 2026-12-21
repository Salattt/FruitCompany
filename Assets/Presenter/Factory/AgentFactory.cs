using System;
using System.Collections.Generic;
using UnityEngine;

public class AgentFactory : MonoBehaviour
{
    [SerializeField] private List<AgentBlueprint> _agentsBlueprints;
    
    private Dictionary<int,Agent> _possibleAgents;
    private List<AgentView> _possibleAgentViews;
    
    public void PrepareAgents()
    {
        if(_agentsBlueprints.Count == 0)
            throw new ArgumentException(nameof(_agentsBlueprints));
        
        int id = 0;

        _possibleAgents = new Dictionary<int, Agent>();
        _possibleAgentViews = new List<AgentView>();
        
        foreach (AgentBlueprint agentBlueprint in _agentsBlueprints)
        {
            _possibleAgents.Add(id,new Agent(id,agentBlueprint.WealthBonus,agentBlueprint.AttackBonus,
                agentBlueprint.DefenseBonus,agentBlueprint.LeftRelationBonus,agentBlueprint.RightRelationBonus));
            
            _possibleAgentViews.Add(new AgentView(id,agentBlueprint.Name,agentBlueprint.Description,agentBlueprint.Sprite));

            id++;
        }
    }

    public IReadOnlyList<AgentView> GetAgentViews()
    {
        if(_possibleAgentViews == null)
            throw new ArgumentException(nameof(_possibleAgentViews));
        
        return _possibleAgentViews;
    }
    
    public Agent GetAgentById(int id)
    {
        if(_possibleAgents == null)
            throw new ArgumentException(nameof(_possibleAgents));
        
        if(_possibleAgents.ContainsKey(id))
            return _possibleAgents[id];
        
        throw new ArgumentException("Not found agent by Id");
    }
}
