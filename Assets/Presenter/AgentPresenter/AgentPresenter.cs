using System;
using System.Collections.Generic;
using UnityEngine;

public class AgentPresenter : MonoBehaviour
{
    [SerializeField] private AgentFactory _agentFactory;
    private AgentModelController _agentModel;
    public event Action<List<int>> AgentAdded;
    public event Action<int, int> GroupSelected;
    public event Action<int, int> GroupChoosen;
    public event Action PrepareStarted;
    
    public void Prepare(TechBonuses techBonuses)
    {
        PrepareAgents();
        PrepareAgentController(techBonuses);
        SubscribeToAgentController();
        
        PrepareStarted?.Invoke();
    }
    
    public void UpdateModel(float deltaTime)
    {
        _agentModel.Update(deltaTime);
    }

    public void OnAgentRowDeleted()
    {
        _agentModel.AgentsRowDeleted();
    }

    public IReadOnlyList<AgentView> GetAgentsViews()
    {
        return _agentFactory.GetAgentViews();
    }
    
    private void PrepareAgents()
    {
        _agentFactory.PrepareAgents();
    }
    
    private void OnAgentsAdded(List<int> agents)
    {
        AgentAdded?.Invoke(agents);
    }
    
    private void PrepareAgentController(TechBonuses techBonuses)
    {
        _agentModel = new AgentModelController(new AgentGenerator(techBonuses.PossibleAgents),techBonuses.AgentCount,techBonuses.AgentsRowMaxCount,techBonuses.AgentUpdateFrequency);
    }

    private void SubscribeToAgentController()
    {
        _agentModel.AgentsGenerated += OnAgentsAdded;
    }
}
