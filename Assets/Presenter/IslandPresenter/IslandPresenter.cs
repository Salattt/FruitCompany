using System;
using System.Collections.Generic;
using UnityEngine;

public class IslandPresenter : MonoBehaviour
{
    [SerializeField] private GroupFactory _groupFactory;
    
    private IslandModel _islandModel;
    private GroupHandlerGenerator _groupHandlerGenerator;
    
    public event Action<IReadOnlyGroupModel> GroupDefeated;
    public event Action <IReadOnlyGroupModel> GroupUpdated;
    public event Action<IReadOnlyList<IReadOnlyGroupModel>> GroupsUpdated;
    public event Action<(int group1Id,int group2Id,int newRelationId)> RelationsUpdated;
    public event Action<int> IslandIdSetted;
    public event Action PrepareStarted;
    
    public void UpdateModel(float deltaTime)
    {
        _islandModel.Update(deltaTime);
    }
    
    public void Prepare(TechBonuses techBonuses)
    {
        PrepareGroups();
        PrepareIslandModel( techBonuses );
        SubscribeToIslandModel();
        
        PrepareStarted?.Invoke();
    }

    public void SetUpIslandId(int islandId)
    {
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

    private void PrepareGroups()
    {
        _groupFactory.PrepareGroups();
        _groupHandlerGenerator = new GroupHandlerGenerator(_groupFactory.GetGroupModels());
    }    
    
    private void PrepareIslandModel(TechBonuses techBonuses)
    {
        _islandModel = new IslandModel(_groupHandlerGenerator.Generate());
    }
    
    private void SubscribeToIslandModel()
    {
        _islandModel.GroupDefeated += OnGroupDefeated;
        _islandModel.GroupUpdated += OnGroupUpdated;
        _islandModel.GroupsUpdated += OnGroupsUpdated;
        _islandModel.RelationsUpdated += OnRelationsUpdated;
    }

    private void UnsubscribeFromIslandModel()
    {
        _islandModel.GroupDefeated -= OnGroupDefeated;
        _islandModel.GroupUpdated -= OnGroupUpdated;
        _islandModel.GroupsUpdated -= OnGroupsUpdated;
        _islandModel.RelationsUpdated -= OnRelationsUpdated;
    }
    
    
    private void OnGroupDefeated(IReadOnlyGroupModel group)
    {
        GroupDefeated?.Invoke(group);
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
}
