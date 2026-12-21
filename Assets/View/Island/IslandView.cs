using System;
using System.Collections.Generic;
using UnityEngine;

public class IslandView : MonoBehaviour
{
    [SerializeField] private IslandPresenter _presenter;
    [SerializeField] private Groups _groups;
    
    private int _islandId;
    
    private void PrepareToStartRound()
    {
        _groups.SetUpIslandId(_islandId);
        _groups.SetUpGroupViews(_presenter.GetGroupsViews());
        _groups.SetUpGroups(_presenter.GetGroupModels());
    }
    
    private void OnEnable()
    {
        _presenter.GroupDefeated += OnGroupDefeated;
        _presenter.GroupUpdated += OnGroupUpdated;
        _presenter.GroupsUpdated += OnGroupsUpdated;
        _presenter.RelationsUpdated += OnRelationUpdated;
        _presenter.IslandIdSetted += OnIslandIdSetted;
        _presenter.PrepareStarted += PrepareToStartRound;
        _presenter.GroupSelected += OnGroupSelected;
        _presenter.GroupUnselected += OnGroupUnselected;
    }

    private void OnDisable()
    {
        _presenter.GroupDefeated -= OnGroupDefeated;
        _presenter.GroupUpdated -= OnGroupUpdated;
        _presenter.GroupsUpdated -= OnGroupsUpdated;
        _presenter.RelationsUpdated -= OnRelationUpdated;
        _presenter.IslandIdSetted -= OnIslandIdSetted;
        _presenter.PrepareStarted -= PrepareToStartRound;
        _presenter.GroupSelected -= OnGroupSelected;
        _presenter.GroupUnselected -= OnGroupUnselected;
    }

    private void OnGroupDefeated(int islandId, int groupId)
    {
    }

    private void OnIslandIdSetted(int islandId)
    {
        _islandId = islandId;
    }
    
    private void OnGroupUpdated(IReadOnlyGroupModel group)
    {
        _groups.UpdateGroupView(group);
    }

    private void OnGroupsUpdated(IReadOnlyList<IReadOnlyGroupModel> groups)
    {
        _groups.UpdateGroupViews(groups);
    }

    private void OnRelationUpdated((int group1Id,int group2Id,int newRelationId) relation)
    {
        _groups.UpdateRelationViews(relation.group1Id, relation.group2Id, relation.newRelationId);
    }

    private void OnGroupSelected(int groupId)
    {
        _groups.SelectGroupPlace(groupId);
    }
    
    private void OnGroupUnselected(int groupId)
    {
        _groups.UnselectGroupPlace(groupId);
    }
}
