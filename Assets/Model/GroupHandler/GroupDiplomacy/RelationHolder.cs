using System;
using System.Collections.Generic;

public class RelationHolder
{
    private List<Relation> _relations;
    
    public event Action<(int  group1Id, int group2Id, int newRelation)> RelationChanged;

    public RelationHolder(IReadOnlyList<IReadOnlyGroupModel> groups)
    {
        _relations = new List<Relation>();
        
        _relations.Add(new Relation(PossibleRelationStatus.GetDefault(),groups[0].Id, groups[^1].Id));

        if (groups.Count >= 3)
        {
            for (int i = 1; i < groups.Count; i++)
            {
                _relations.Add(new Relation(PossibleRelationStatus.GetDefault(),groups[i].Id, groups[i - 1].Id));
            }
        }
    }
    
    public List<(int, int)> GetWars()
    {
        List<(int,int)> wars = new List<(int,int)>();

        foreach (var relation in _relations)
        {
            if (relation.IsInWar)
            {
                wars.Add((relation.Group1Id, relation.Group2Id));
                wars.Add((relation.Group2Id, relation.Group1Id));
            }
        }
        
        return wars;
    }

    public void ChangeRelation(int groupId1, int groupId2, int change)
    {
        foreach (var relation in _relations)
        {
            if ((relation.Group1Id == groupId1 && relation.Group2Id == groupId2) ||
                (relation.Group2Id == groupId1 && relation.Group1Id == groupId2))
            {
                relation.ChangeStatus(change);
                
                RelationChanged?.Invoke((relation.Group1Id, relation.Group2Id, relation.GetRelation()));
                
                return;
            }
            
        }
        
        throw new ArgumentException(nameof(groupId1), groupId1 + " and " + groupId2 + "count: " + _relations.Count);
    }
    
    public void  RemoveGroupRelation(int groupId)
    {
        List<Relation> relationsToDelete = new List<Relation>();
        List<int> groupIds = new List<int>();
        
        foreach (var relation in _relations)
        {
            if (relation.Group1Id == groupId || relation.Group2Id == groupId) 
                relationsToDelete.Add(relation);
        }

        if (relationsToDelete.Count != 2)
            throw new ArgumentOutOfRangeException(nameof(relationsToDelete));

        foreach (var relation in relationsToDelete)
        {
            if (relation.Group1Id == groupId)
            {
                groupIds.Add(relation.Group2Id);
            }
            else
            {
                groupIds.Add(relation.Group1Id);
            }
            
            _relations.Remove(relation);
        }
        
        if(_relations.Count > 1)
            _relations.Add(new Relation(PossibleRelationStatus.GetDefault(),groupIds[0], groupIds[1]));
    }
    
    public void CallAllRelations()
    {
        foreach (var relation in _relations)
        {
            RelationChanged?.Invoke((relation.Group1Id, relation.Group2Id, relation.GetRelation()));
        }
    }
}
