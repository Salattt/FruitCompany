using System;
using System.Collections.Generic;
using UnityEngine;
public class IslandModel
{
    private readonly GroupHandler _groupHandler;
    private float _groupTimer = 0;
    private float _groupUpdateFrequency = 1;
    private float _companyUpdateFrequency;

    public event Action<List<int>> AgentsAdded;
    public event Action<int> GroupDefeated;
    public event Action<(int group1Id,int group2Id,int newRelationId)> RelationsUpdated;
    public event Action <IReadOnlyGroupModel> GroupUpdated;
    public event Action <IReadOnlyList<IReadOnlyGroupModel>> GroupsUpdated;
    public event Action LastGroupRemains;
    
    public IslandModel( GroupHandler groupHandler)
    {
        _groupHandler = groupHandler;

        _groupHandler.GroupDefeated += OnGroupDefeated;
        _groupHandler.RelationChanged += OnRelationsUpdated;
        _groupHandler.LastGroupRemains += OnLastGroupRemains;
    }
    
    public IReadOnlyList<IReadOnlyGroupModel> GetGroups()
    {
        return _groupHandler.GetActiveGroups();
    }

    public void CallAllRelations()
    {
        _groupHandler.CallAllRelations();
    }
    
    public void OnBonusApplied(int groupId, int leftRelationChange, int rightRelationChange, int attackBonus, int defenseBonus,int wealthBonus)
    {
        _groupHandler.OnBonusApplied(groupId,leftRelationChange, rightRelationChange, attackBonus, defenseBonus, wealthBonus);
    }

    public void Update(float deltaTime)
    {
        UpdateGroups(deltaTime);
    }

    public void Stop()
    {
        _groupHandler.GroupDefeated -= OnGroupDefeated;
        _groupHandler.RelationChanged -= OnRelationsUpdated;
        _groupHandler.LastGroupRemains -= OnLastGroupRemains;
    }

    private void OnAgentAdded(List<int> agentsId)
    {
        AgentsAdded?.Invoke(agentsId);
    }

    private void OnGroupDefeated(int groupId)
    {
        GroupDefeated?.Invoke(groupId);
    }

    private void OnRelationsUpdated((int group1Id, int group2Id, int newRelationId) newRelation)
    {
        RelationsUpdated?.Invoke((newRelation.group1Id, newRelation.group2Id, newRelation.newRelationId));
    }

    private void OnLastGroupRemains()
    {
        Stop();
        LastGroupRemains?.Invoke();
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
}
