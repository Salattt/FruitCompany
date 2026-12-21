using System;
using UnityEngine;

public class GroupPlace : MonoBehaviour
{
    [SerializeField] private MeshRenderer _groupPlaceRenderer;
    [SerializeField] private GroupMenController _leftMenPrefab;
    [SerializeField] private GroupMenController _rightMenPrefab;
    [SerializeField] private GropPlaceIndicators  _groupPlaceIndicators;
    [SerializeField] private SelectableHighlight _highlight;
    
    public int IslandId { get; private set; }
    public int Id { get; private set; } 
    
    public void SetUp(GroupView groupView, int islandId)
    {
        _groupPlaceRenderer.material.color = groupView.GetColor();
        _leftMenPrefab.SetUpPrefab(groupView.GetGroupMenPrefab());
        _rightMenPrefab.SetUpPrefab(groupView.GetGroupMenPrefab());
        _groupPlaceIndicators.SetUpName(groupView.Name);
        _highlight.SetUp();
        Id = groupView.Id;
        IslandId = islandId;
    }

    public void UpdateGroup(IReadOnlyGroupModel groupModel)
    {
       _groupPlaceIndicators.UpdateIndicators(groupModel.Attack, groupModel.Defense, groupModel.Wealth); 
    }

    public void UpdateRightRelation(int newRelation)
    {
        ChangeRelation(newRelation, _rightMenPrefab);
    }

    public void UpdateLeftRelation(int newRelation)
    {
        ChangeRelation(newRelation, _leftMenPrefab);
    }

    public void SelectGroupPlace()
    {
        _highlight.SetHighlight(true);
    }

    public void UnselectGroupPlace()
    {
        _highlight.SetHighlight(false);
    }
    
    private void ChangeRelation(int newRelation, GroupMenController groupMenController)
    {
        groupMenController.ChangeRelation(newRelation);
    }
}
