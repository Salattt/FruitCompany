using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class GroupFactory : MonoBehaviour
{
    [SerializeField] private List<GroupBlueprint> _groupsBlueprints;
    
    private List<GroupView> _groupViews;
    private List<GroupModel> _groupModels;

    public void PrepareGroups()
    {
        if(_groupsBlueprints.Count == 0)
            throw new ArgumentException(nameof(_groupsBlueprints));
        
        _groupViews = new List<GroupView>();
        _groupModels = new List<GroupModel>();
        
        int currentGroupId = 0;
        
        foreach (var blueprint in _groupsBlueprints)
        {
            _groupViews.Add(new GroupView(blueprint.Color,blueprint.Name,blueprint.GroupMenPrefab,currentGroupId));
            _groupModels.Add(new GroupModel(currentGroupId,blueprint.InvestInAttackChance,blueprint.InvestInDefenceChance,
                blueprint.InvestInfrastructureChance,GetRandomStartingValue(),GetRandomStartingValue(),GetRandomStartingValue()));
            
            currentGroupId++;
        }
    }
    
    public List<GroupModel> GetGroupModels()
    {
        if(_groupModels == null)
            PrepareGroups();
        
        return _groupModels;
    }

    public List<GroupView> GetGroupViews()
    {
        if(_groupModels == null)
            PrepareGroups();
        
        return _groupViews;
    }

    private int GetRandomStartingValue()
    {
        return Random.Range(EconomyConf.minStartingValue, EconomyConf.maxStartingValue);
    }
}
