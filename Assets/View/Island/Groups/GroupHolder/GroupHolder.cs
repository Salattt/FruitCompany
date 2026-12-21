using System;
using System.Collections.Generic;
using UnityEngine;

public class GroupHolder : MonoBehaviour
{
    [SerializeField] private List<GroupPlace> _groupPlaces;
    [SerializeField] private EmblemController _emblemController;
    
    private Dictionary<int, GroupPlace> _groupPlacesByGroupId;
    
    private int _islandId;
    
    public void TurnOff()
    {
        foreach (var group in _groupPlaces)
        {
            group.gameObject.SetActive(false);
        }
        
        _emblemController.gameObject.SetActive(false);
    }

    public void TurnOn(List<GroupView> groupViews, int islandId)
    {
        if (groupViews.Count == 0 || groupViews.Count != _groupPlaces.Count)
            throw new ArgumentOutOfRangeException(nameof(groupViews));
        
        _groupPlacesByGroupId = new Dictionary<int, GroupPlace>();
        _islandId = islandId;
        
        _emblemController.gameObject.SetActive(true);
        
        for (int i = 0; i < groupViews.Count; i++)
        {
            _groupPlaces[i].gameObject.SetActive(true);
            _groupPlaces[i].SetUp(groupViews[i],_islandId);
            
            _groupPlacesByGroupId.Add(groupViews[i].Id, _groupPlaces[i]);
        }
    }
    
    public void UpdateGroupView(IReadOnlyGroupModel groupModel)
    {
        GetGroupPlace(groupModel.Id).UpdateGroup(groupModel);
    }

    public void UpdateGroupViews(IReadOnlyList<IReadOnlyGroupModel> groupModels)
    {
        foreach (var groupModel in groupModels)
        {
            UpdateGroupView(groupModel);
        }
    }

    public void UpdateRelations(int group1Id, int group2Id, int newRelationId)
    {
        int group1Number = _groupPlaces.IndexOf(_groupPlacesByGroupId[group1Id]);
        int group2Number = _groupPlaces.IndexOf(_groupPlacesByGroupId[group2Id]);

        UpdateEmblem(group1Number, group2Number, newRelationId);
        
        if (group1Number == 0)
        {
            UpdateRelationsWith0Number(group1Id, group2Number, group2Id, newRelationId);
            
            return;
        }
        
        if (group2Number == 0)
        {
            UpdateRelationsWith0Number(group2Id, group1Number, group1Id, newRelationId);
            
            return;
        }

        if (group1Number > group2Number)
        {
            UpdateRelation(group2Id,group1Id,newRelationId);
        }
        else
        {
            UpdateRelation(group1Id,group2Id,newRelationId);
        }
    }

    public void SelectGroupPlace(int groupId)
    {
        if (_groupPlacesByGroupId.ContainsKey(groupId))
        {
            _groupPlacesByGroupId[groupId].SelectGroupPlace();
        }
    }

    public void UnselectGroupPlace(int groupId)
    {
        if (_groupPlacesByGroupId.ContainsKey(groupId))
        {
            _groupPlacesByGroupId[groupId].UnselectGroupPlace();
        }
    }
    
    private void UpdateRelationsWith0Number(int groupWithZeroNumberId,int secondGroupNumber,int secondGroupId, int newRelationId)
    {
        if (secondGroupId == 1)
        {
            UpdateRelation(groupWithZeroNumberId,secondGroupId, newRelationId);
        }
        else
        {
            UpdateRelation(secondGroupId,groupWithZeroNumberId, newRelationId);
        }
    }

    private void UpdateRelation(int leftGroupId, int rightGroupId, int newRelationId)
    {
        GetGroupPlace(leftGroupId).UpdateRightRelation(newRelationId);
        GetGroupPlace(rightGroupId).UpdateLeftRelation(newRelationId);
    }

    private void UpdateEmblem(int group1Number, int group2Number, int newRelationId)
    {
        int minNumber = Math.Min(group1Number, group2Number);

        if(_groupPlaces.Count <= 2)
            _emblemController.SetUpRelation(minNumber, newRelationId);
        
        if (minNumber == 0)
        {
            if (group1Number == _groupPlaces.Count - 1 || group2Number == _groupPlaces.Count - 1)
            {
                _emblemController.SetUpRelation(_groupPlaces.Count - 1, newRelationId);
                return;
            }
        }
        
        _emblemController.SetUpRelation(minNumber, newRelationId);
    }
    
    private GroupPlace GetGroupPlace(int groupViewId)
    {
        if (_groupPlacesByGroupId.ContainsKey(groupViewId) == false)
            throw new KeyNotFoundException();
        
        return _groupPlacesByGroupId[groupViewId];
    }
}
