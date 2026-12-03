using System;
using System.Collections.Generic;

public class GroupHandler
{
    private readonly List<GroupModel> _activeGroups;
    private readonly Dictionary<int,GroupModel> _activeGroupById;
    
    private readonly GroupDiplomacy _diplomacy;
    private readonly GroupWar _war;
    private readonly GroupEconomy _economy;
    
    public event Action<GroupModel> GroupDefeated;
    public event Action<(int group1Id,int group2Id, int newRelation)> RelationChanged;
    
    public int ActiveGroupsCount => _activeGroups.Count;

    public GroupHandler(List<GroupModel> activeGroups)
    {
        _activeGroups = activeGroups;
        _diplomacy = new GroupDiplomacy(_activeGroups);
        _war = new GroupWar();
        _activeGroupById = new Dictionary<int,GroupModel>();
        _economy = new GroupEconomy();
        _diplomacy.RelationChanged += OnRelationChanged;
        
        foreach (var group in _activeGroups)
        {
            if(_activeGroupById.TryAdd(group.Id, group) == false)
                throw new Exception($"Group {group.Id} has already been added");
            
            group.GetDefeated += OnGroupDefeated;
        }
    }
    
    public void Update()
    {
        WarUpdate();
        EconomyUpdate();
        DiplomacyUpdate();
    }

    public IReadOnlyList<IReadOnlyGroupModel> GetActiveGroups()
    {
        return _activeGroups;
    }
    
    public void OnAgentAppointed(Agent agent,int groupId)
    {
        if (agent.LeftRelationBonus != 0)
        {
            ChangeGroupDiplomacy(groupId, FindLeftGroupId(groupId), agent.LeftRelationBonus);
        }

        if (agent.RightRelationBonus != 0)
        {
            ChangeGroupDiplomacy(groupId, FindRightGroupId(groupId), agent.RightRelationBonus);
        }

        if (agent.AttackBonus != 0 || agent.DefenseBonus != 0 || agent.WealthBonus != 0)
        {
            ChangeGroupStats(_activeGroupById[groupId], agent.WealthBonus,agent.AttackBonus,agent.DefenseBonus);
        }
    }

    public void CallAllRelations()
    {
        _diplomacy.CallAllRelations();
    }
    
    private void OnRelationChanged((int group1Id, int group2Id, int newRelationId) relation)
    {
        RelationChanged?.Invoke(relation);
    }
    
    private void WarUpdate()
    {
        _war.Update(_activeGroupById, _diplomacy.GetWars());
    }

    private void EconomyUpdate()
    {
        foreach (var group in _activeGroups)
        {
            _economy.Invest(group);
        }
    }

    private void DiplomacyUpdate()
    {
        _diplomacy.Update(_activeGroups);
    }
    
    private void OnGroupDefeated(GroupModel groupModel)
    {
        groupModel.GetDefeated -= OnGroupDefeated;
        
        _activeGroups.Remove(groupModel);
        _diplomacy.OnGroupDeleted(groupModel.Id);
        GroupDefeated?.Invoke(groupModel);
    }

    private void ChangeGroupStats(GroupModel groupModel, int wealthChange,int attackChange,int defenseChange)
    {
        groupModel.ChangeStats(attackChange, defenseChange, wealthChange);
    }

    private void ChangeGroupDiplomacy(int group1Id, int group2Id, int relationChange)
    {
        _diplomacy.DiplomacyChange(group1Id, group2Id, relationChange);
    }

    private int FindLeftGroupId(int groupId)
    {
        int groupNumber = _activeGroups.IndexOf(_activeGroupById[groupId]);

        if (groupNumber > 0)
            return _activeGroups[groupNumber - 1].Id;
        
        return _activeGroups[^1].Id;
    }

    private int FindRightGroupId(int groupId)
    {
        int groupNumber = _activeGroups.IndexOf(_activeGroupById[groupId]);

        if (groupNumber < _activeGroups.Count - 1)
            return _activeGroups[groupNumber + 1].Id;
        
        return _activeGroups[0].Id;
    }
}
