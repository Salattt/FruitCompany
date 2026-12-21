using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class AgentController : MonoBehaviour
{
    [SerializeField] private GridLayoutGroup _agentHolder;
    [SerializeField] private Canvas _canvasToDragPanel;
    [SerializeField] private GameObject _placeHolder;
    [SerializeField] private Canvas _agentHolderCanvas;
    
    private (int islandId,int groupId) _selectedGroup = (-1,-1);
    private int _childIndex;
    private int _planesInRow = 3;
    
    public event Action<int,int,int> GroupPicked;
    public event Action<int,int> GroupSelected;
    public event Action<int,int> GroupUnselected;
    public event Action AgentRowDeleted;
    
    public void PlaceAgentPlanes(List<AgentPanel> agentPanels)
    {
        foreach (var agentPanel in agentPanels)
        {
            SubscribeToPanel(agentPanel);
            agentPanel.transform.SetParent(_agentHolder.transform, false);
            agentPanel.SetUpNewParent(_agentHolder.transform);
        }
    }
    
    private void OnPanelBeingDragged(AgentPanel panel, PointerEventData eventData, int childIndex)
    {
        _childIndex = childIndex;
        
        panel.SetUpNewParent(_canvasToDragPanel.transform);
        _placeHolder.transform.SetParent(_agentHolder.transform, false);
        _placeHolder.transform.SetSiblingIndex(childIndex);
        
        RectTransform rect = panel.GetComponent<RectTransform>();
        
        rect.SetParent(_canvasToDragPanel.transform, true);
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.localRotation = new Quaternion();
    }

    private void OnPanelDragEnd(AgentPanel panel)
    {
        if (_selectedGroup.groupId == -1)
        {
            ReturnPanel(panel);
        }
        else
        {
            GroupUnselected?.Invoke(_selectedGroup.islandId,_selectedGroup.groupId);
            GroupPicked?.Invoke(panel.Id,_selectedGroup.islandId,_selectedGroup.groupId);
            UnsubscribeToPanel(panel);
            Destroy(panel.gameObject);
            
            ClearPanelRow();
        }
    }

    private void ReturnPanel(AgentPanel agentPanel)
    {
        RectTransform rect = agentPanel.GetComponent<RectTransform>();
        
        rect.rotation = _agentHolderCanvas.transform.rotation;
        rect.SetParent(_agentHolder.transform, true);
        agentPanel.transform.localPosition = new Vector3(agentPanel.transform.localPosition.x,agentPanel.transform.localPosition.y,0);
        _placeHolder.transform.SetParent(transform, false);
        agentPanel.transform.SetSiblingIndex(_childIndex);
        
        _childIndex = -1;
    }

    private void ClearPanelRow()
    {
        _placeHolder.transform.SetParent(transform, false);

        List<AgentPanel> row = new List<AgentPanel>();
        
        for (int i = 0; i < _planesInRow - 1; i++)
        {
            row.Add(_agentHolder.transform.GetChild(i).GetComponent<AgentPanel>());
        }

        foreach (AgentPanel agentPanel in row)
        {
            UnsubscribeToPanel(agentPanel);
            Destroy(agentPanel.gameObject);
        }
        
        AgentRowDeleted?.Invoke();
    }

    private void OnGroupSelected(int islandId,int groupId)
    {
        _selectedGroup = (islandId,groupId);
        
        if(groupId != -1)
            GroupSelected?.Invoke(_selectedGroup.islandId,_selectedGroup.groupId);
    }

    private void OnGroupUnselected(int islandId,int groupId)
    {
        GroupUnselected?.Invoke(islandId, groupId);
        
        _selectedGroup.groupId = -1;
    }
    
    private void SubscribeToPanel(AgentPanel agentPanel)
    {
        agentPanel.DragStarted +=  OnPanelBeingDragged;
        agentPanel.DragEnd += OnPanelDragEnd;
        agentPanel.GroupSelected +=  OnGroupSelected;
        agentPanel.GroupUnselected += OnGroupUnselected;
    }
    
    private void UnsubscribeToPanel(AgentPanel agentPanel)
    {
        agentPanel.DragStarted -=  OnPanelBeingDragged;
        agentPanel.DragEnd -= OnPanelDragEnd;
        agentPanel.GroupSelected -=  OnGroupSelected;
        agentPanel.GroupUnselected -= OnGroupUnselected; 
    }
}
