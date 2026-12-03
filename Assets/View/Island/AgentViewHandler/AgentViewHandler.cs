using System;
using System.Collections.Generic;
using UnityEngine;

public class AgentViewHandler : MonoBehaviour
{
    [SerializeField] private AgentController _agentController;
    [SerializeField] private AgentPanelFactory _panelFactory;
    [SerializeField] private AgentPresenter _presenter;
    
    private Dictionary<int, AgentView> _possibleAgentsViewsById;

    private void OnEnable()
    {
        _agentController.AgentRowDeleted += OnAgentRowDeleted;
        _presenter.AgentAdded += AddAgentsLine;
        _presenter.PrepareStarted += AddPossibleAgentsViews;
    }

    private void OnDisable()
    {
        _agentController.AgentRowDeleted -= OnAgentRowDeleted;
        _presenter.AgentAdded -= AddAgentsLine;
        _presenter.PrepareStarted += AddPossibleAgentsViews;
        
    }
    
    public void AddAgentsLine(IReadOnlyList<int> AgentsId)
    {
        List<AgentPanel> places =  new List<AgentPanel>();

        foreach (var id in AgentsId)
        {
            if(_possibleAgentsViewsById.ContainsKey(id) == false)
                throw new KeyNotFoundException(nameof(_possibleAgentsViewsById));
            
            places.Add(_panelFactory.Generate(_possibleAgentsViewsById[id].Sprite, _possibleAgentsViewsById[id].Name,
                _possibleAgentsViewsById[id].Description, _possibleAgentsViewsById[id].Id));
        }
        
        _agentController.PlaceAgentPlanes(places);
    }
    
    public void AddPossibleAgentsViews()
    {
        _possibleAgentsViewsById = new Dictionary<int, AgentView>();

        foreach (var agentView in _presenter.GetAgentsViews())
        {
            if(_possibleAgentsViewsById.ContainsKey(agentView.Id))
                throw new ArgumentException(nameof(agentView.Id));
            
            _possibleAgentsViewsById.Add(agentView.Id, agentView);
        }
    }

    private void OnAgentRowDeleted()
    {
        _presenter.OnAgentRowDeleted();
    }
}
