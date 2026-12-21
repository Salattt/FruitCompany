using System.Collections.Generic;
using UnityEngine;

public class Groups : MonoBehaviour
{
    private Dictionary<int, GroupView> _groupViewsById;
    private List<GroupHolder>  _groupHolders;
    
    [SerializeField] private GroupHolder  _groupHolderFor1Group;
    [SerializeField] private GroupHolder  _groupHolderFor2Groups;
    [SerializeField] private GroupHolder  _groupHolderFor3Groups;
    [SerializeField] private GroupHolder  _groupHolderFor4Groups;
    [SerializeField] private GroupHolder  _groupHolderFor5Groups;
    [SerializeField] private GroupHolder  _groupHolderFor6Groups;
    [SerializeField] private GroupHolder  _groupHolderFor7Groups;
    [SerializeField] private GroupHolder  _groupHolderFor8Groups;

    private GroupHolder _activeGroupHolder; 
    
    private int _activeGroupHolderGroupCount;
    private int _islandId;    
    
    private void Start()
    {
        _groupHolders = new List<GroupHolder>();
        
        _groupHolders.Add(_groupHolderFor1Group);
        _groupHolders.Add(_groupHolderFor2Groups);
        _groupHolders.Add(_groupHolderFor3Groups);  
        _groupHolders.Add(_groupHolderFor4Groups);
        _groupHolders.Add(_groupHolderFor5Groups);
        _groupHolders.Add(_groupHolderFor6Groups);
        _groupHolders.Add(_groupHolderFor7Groups);
        _groupHolders.Add(_groupHolderFor8Groups);
    }

    public void SetUpGroupViews(IReadOnlyList<GroupView> groupViews)
    {
        _groupViewsById = new Dictionary<int, GroupView>();

        foreach (GroupView groupView in groupViews)
        {
            _groupViewsById.Add(groupView.Id, groupView);
        }
    }

    public void SetUpIslandId(int islandId)
    {
        _islandId = islandId;
    }
    
    public void SetUpGroups(IReadOnlyList<IReadOnlyGroupModel> groups)
    {
        if(groups.Count - 1 < 0 || groups.Count > _groupHolders.Count)
            throw new System.Exception("Invalid groups id");

        List<GroupView> groupViews = new List<GroupView>();
 
        foreach (IReadOnlyGroupModel group in groups)
        {
            if(_groupViewsById.ContainsKey(group.Id) == false)
                throw new System.Exception("Invalid group id");
            
            groupViews.Add(_groupViewsById[group.Id]);
        }
        
        if(_activeGroupHolder is not null)
            _activeGroupHolder.TurnOff();
        
        _activeGroupHolder = _groupHolders[groups.Count - 1];
        _activeGroupHolderGroupCount = groups.Count;
        
        _activeGroupHolder.TurnOn(groupViews, _islandId);
        UpdateGroupViews(groups);
    }

    public void UpdateGroupView(IReadOnlyGroupModel groupModel)
    {
        _activeGroupHolder.UpdateGroupView(groupModel);
    }

    public void UpdateGroupViews(IReadOnlyList<IReadOnlyGroupModel> groupModels)
    {
        if (groupModels.Count != _activeGroupHolderGroupCount)
        {
            SetUpGroups(groupModels);
            
            return;
        }
            
        _activeGroupHolder.UpdateGroupViews(groupModels);
    }

    public void UpdateRelationViews(int group1Id, int group2Id, int newRelationId)
    {
        _activeGroupHolder.UpdateRelations(group1Id, group2Id, newRelationId);
    }

    public void SelectGroupPlace(int groupId)
    {
        _activeGroupHolder.SelectGroupPlace(groupId);
    }

    public void UnselectGroupPlace(int groupId)
    {
        _activeGroupHolder.UnselectGroupPlace(groupId);
    }
}
