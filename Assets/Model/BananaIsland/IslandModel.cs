using System;
using System.Collections.Generic;
using UnityEngine;
public class IslandModel
{
    private readonly GroupHandler _groupHandler;
    private readonly Company _company;
    private float _groupTimer = 0;
    private float _companyTimer = 0;
    private float _groupUpdateFrequency = 1;
    private float _companyUpdateFrequency;

    public event Action<List<int>> AgentsAdded;
    public event Action<IReadOnlyGroupModel> GroupDefeated;
    public event Action<(int group1Id,int group2Id,int newRelationId)> RelationsUpdated;
    public event Action <IReadOnlyGroupModel> GroupUpdated;
    public event Action <IReadOnlyList<IReadOnlyGroupModel>> GroupsUpdated;
    
    public IslandModel( GroupHandler groupHandler)
    {
        _groupHandler = groupHandler;

        _groupHandler.GroupDefeated += OnGroupDefeated;
        _groupHandler.RelationChanged += OnRelationsUpdated;
    }
    
    public IReadOnlyList<IReadOnlyGroupModel> GetGroups()
    {
        return _groupHandler.GetActiveGroups();
    }

    public void CallAllRelations()
    {
        _groupHandler.CallAllRelations();
    }
    
    public void OnAgentAppointed(Agent agent, int groupId)
    {
        _groupHandler.OnAgentAppointed(agent, groupId);
    }

    public void Update(float deltaTime)
    {
        UpdateGroups(deltaTime);
        //UpdateCompany(deltaTime);
    }

    public void Stop()
    {
        
    }

    private void OnAgentAdded(List<int> agentsId)
    {
        AgentsAdded?.Invoke(agentsId);
    }

    private void OnGroupDefeated(GroupModel groupModel)
    {
        GroupDefeated?.Invoke(groupModel);
    }

    private void OnRelationsUpdated((int group1Id, int group2Id, int newRelationId) newRelation)
    {
        RelationsUpdated?.Invoke((newRelation.group1Id, newRelation.group2Id, newRelation.newRelationId));
    }
    
    private void UpdateGroups(float deltaTime)
    {
        _groupTimer += deltaTime;

        if (_groupTimer < _groupUpdateFrequency) 
            return;
        
        _groupTimer = 0;
            
        _groupHandler.Update();
        GroupsUpdated?.Invoke(_groupHandler.GetActiveGroups());
    }

    private void UpdateCompany(float deltaTime)
    {
        _companyTimer += deltaTime;

        if (_companyTimer < _companyUpdateFrequency) 
            return;
        
        _companyTimer = 0;
        _company.Update();
    }
}
