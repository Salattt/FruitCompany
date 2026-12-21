using System;
using System.Collections.Generic;
using UnityEngine;

public class AgentPresenter : MonoBehaviour
{
    [SerializeField] private AgentFactory _agentFactory;
    private AgentModel _agentModel;
    
    public event Action<List<int>> AgentAdded;
    public event Action<int, int> GroupSelected;
    public event Action<int, int> GroupUnselected;
    public event Action<int, int> GroupChoosen;
    public event Action<Agent, int, int> AgentAppointedOnGroup;
    public event Action PrepareStarted;
    
    public void Prepare(IAgentTechBonuses techBonuses)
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

    public void OnGroupSelected(int islandId, int groupId)
    {
        GroupSelected?.Invoke(islandId, groupId);
    }

    public void OnGroupUnselected(int islandId, int groupId)
    {
        GroupUnselected?.Invoke(islandId, groupId);
    }

    public void OnGroupPicked(int agentId,int islandId, int groupId)
    {
        AgentAppointedOnGroup?.Invoke(_agentFactory.GetAgentById(agentId), islandId, groupId);
    }
    
    private void PrepareAgents()
    {
        _agentFactory.PrepareAgents();
    }
    
    private void OnAgentsAdded(List<int> agents)
    {
        AgentAdded?.Invoke(agents);
    }
    
    private void PrepareAgentController(IAgentTechBonuses techBonuses)
    {
        _agentModel = new AgentModel(new AgentGenerator(techBonuses.PossibleAgents),techBonuses.AgentCount,techBonuses.AgentsRowMaxCount,techBonuses.AgentUpdateFrequency);
    }

    private void SubscribeToAgentController()
    {
        _agentModel.AgentsGenerated += OnAgentsAdded;
    }
}
