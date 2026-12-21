using System;
using System.Collections.Generic;
using Random = UnityEngine.Random;

public class GroupDiplomacy
{
    private readonly RelationHolder _relationHolder;

    public event Action<(int  group1Id, int group2Id, int newRelation)> RelationChanged;
    
    public GroupDiplomacy(IReadOnlyList<IReadOnlyGroupModel> groups)
    {
        _relationHolder = new RelationHolder(groups);

        _relationHolder.RelationChanged += OnRelationChanged;
    }

    public void TurnOff()
    {
        _relationHolder.RelationChanged -= OnRelationChanged;
    }
    
    public List<(int, int)> GetWars()
    {
        return _relationHolder.GetWars();
    }

    public void Update(IReadOnlyList<IReadOnlyGroupModel> groups)
    {
        if(groups.Count > 1)
            RandomRelationChange(groups[0].Id, groups[^1].Id);

        for (int i =1; i < groups.Count; i++)
        {
            RandomRelationChange(groups[i].Id, groups[i - 1].Id);
        }
    }
    
    public void DiplomacyChange(int group1Id, int group2Id,int relationChange)
    {
        _relationHolder.ChangeRelation(group1Id, group2Id, relationChange);
    }

    public void OnGroupDeleted(int groupId)
    {
        _relationHolder.RemoveGroupRelation(groupId);
    }

    public void CallAllRelations()
    {
        _relationHolder.CallAllRelations();
    }
    
    private void OnRelationChanged((int  group1Id, int group2Id, int newRelation) relation)
    {
        RelationChanged?.Invoke(relation);
    }

    private void RandomRelationChange(int group1Id, int group2Id)
    {
        int change;
        int random = Random.Range(0, 100);

        if (random < RelationConf.DecreaseRelationChance)
        {
            change = -1;
        }
        else if (random < RelationConf.IncreaseRelationChance + RelationConf.DecreaseRelationChance)
        {
            change = 1;
        }
        else
        {
            return;
        }
        
        _relationHolder.ChangeRelation(group1Id, group2Id,change);
    }
}
