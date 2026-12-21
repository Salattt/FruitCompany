using System;
using System.Collections.Generic;
using UnityEngine;

public class IslandPresenter : MonoBehaviour
{
    [SerializeField] private GroupFactory _groupFactory;
    

    private IslandModel _islandModel;
    private GroupHandlerGenerator _groupHandlerGenerator;
    
    public int IslandId{get; private set;}
    
    public event Action<int,int> GroupDefeated;
    public event Action <IReadOnlyGroupModel> GroupUpdated;
    public event Action<IReadOnlyList<IReadOnlyGroupModel>> GroupsUpdated;
    public event Action<(int group1Id,int group2Id,int newRelationId)> RelationsUpdated;
    public event Action<int> IslandIdSetted;
    public event Action PrepareStarted;
    public event Action<int> LastGroupRemeins;
    public event Action<int> GroupSelected;
    public event Action<int> GroupUnselected;
    
    public void UpdateModel(float deltaTime)
    {
        _islandModel.Update(deltaTime);
    }
    
    public void Prepare()
    {
        PrepareGroups();
        PrepareIslandModel();
        SubscribeToIslandModel();
        
        PrepareStarted?.Invoke();
        
        _islandModel.CallAllRelations();
    }

    public void SetUpIslandId(int islandId)
    {
        IslandId = islandId;
        IslandIdSetted?.Invoke(islandId);
    }
    
    public IReadOnlyList<IReadOnlyGroupModel> GetGroupModels()
    {
        return _islandModel.GetGroups();
    }
    
    public IReadOnlyList<GroupView> GetGroupsViews()
    {
        return _groupFactory.GetGroupViews();
    }

    public void SelectGroup(int groupId)
    {
        GroupSelected?.Invoke(groupId);
    }

    public void UnselectGroup(int groupId)
    {
        GroupUnselected?.Invoke(groupId);
    }

    public void OnBonusApplied(int groupId, int leftRelationChange, int rightRelationChange, int attackBonus, int defenseBonus,int wealthBonus)
    {
        _islandModel.OnBonusApplied(groupId, leftRelationChange, rightRelationChange, attackBonus, defenseBonus, wealthBonus);
    }
    
    private void PrepareGroups()
    {
        _groupFactory.PrepareGroups();
        _groupHandlerGenerator = new GroupHandlerGenerator(_groupFactory.GetGroupModels());
    }    
    
    private void PrepareIslandModel()
    {
        _islandModel = new IslandModel(_groupHandlerGenerator.Generate());
    }
    
    private void SubscribeToIslandModel()
    {
        _islandModel.GroupDefeated += OnGroupDefeated;
        _islandModel.GroupUpdated += OnGroupUpdated;
        _islandModel.GroupsUpdated += OnGroupsUpdated;
        _islandModel.RelationsUpdated += OnRelationsUpdated;
        _islandModel.LastGroupRemains += OnLastGroupRemains;
    }

    private void UnsubscribeFromIslandModel()
    {
        _islandModel.GroupDefeated -= OnGroupDefeated;
        _islandModel.GroupUpdated -= OnGroupUpdated;
        _islandModel.GroupsUpdated -= OnGroupsUpdated;
        _islandModel.RelationsUpdated -= OnRelationsUpdated;
        _islandModel.LastGroupRemains -= OnLastGroupRemains;
    }
    
    
    private void OnGroupDefeated(int groupId)
    {
        GroupDefeated?.Invoke(IslandId, groupId);
        GroupsUpdated?.Invoke(_islandModel.GetGroups());
        
        _islandModel.CallAllRelations();
    }

    private void OnGroupUpdated(IReadOnlyGroupModel groups)
    {
        GroupUpdated?.Invoke(groups);
    }
    
    private void OnGroupsUpdated(IReadOnlyList<IReadOnlyGroupModel> groups)
    {
        GroupsUpdated?.Invoke(groups);
    }

    private void OnRelationsUpdated((int group1Id,int group2Id,int newRelationId) relation)
    {
        RelationsUpdated?.Invoke(relation);
    }

    private void OnLastGroupRemains()
    {
        LastGroupRemeins?.Invoke(IslandId);
    }
}
