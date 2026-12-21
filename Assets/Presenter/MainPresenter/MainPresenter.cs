using System;
using System.Collections.Generic;
using UnityEngine;

public class MainPresenter : MonoBehaviour
{
    [SerializeField] private AgentPresenter _agentPresenter;
    [SerializeField] private List<IslandPresenter> _islandPresenter;
    [SerializeField] private CompanyPresenter _companyPresenter;
    
    private Dictionary<int,IslandPresenter> _islandPresentersById;
    private List<int> _activeIslandPresentersId;
    private IslandGroupCountToBananaMultiplicatorCalculator _multiplicatorCalculator;

    private void Start()
    {
        _multiplicatorCalculator = new IslandGroupCountToBananaMultiplicatorCalculator();
    }

    private void OnEnable()
    {
        SetUpId();
        Subscribe();
    }

    private void OnDisable()
    {
        Unsubscribe();
    }

    public void Prepare(TechBonuses bonuses)
    {
        _agentPresenter.Prepare(bonuses);

        foreach (var islandPresenter in _islandPresenter)
        {
            islandPresenter.Prepare();  
            _multiplicatorCalculator.AddIsland(islandPresenter.IslandId,islandPresenter.GetGroupModels().Count);
        }
        
        _companyPresenter.Prepare(bonuses);
    }

    public void UpdateModels(float deltaTime)
    {
        _companyPresenter.UpdateModel(deltaTime);
        _agentPresenter.UpdateModel(deltaTime);
        
        foreach (var islandPresenter in _islandPresentersById)
        {
            if(_activeIslandPresentersId.Contains(islandPresenter.Key))
                islandPresenter.Value.UpdateModel(deltaTime);
        }
    }
    
    private void SetUpId()
    {
        _islandPresentersById = new Dictionary<int, IslandPresenter>();
        _activeIslandPresentersId = new List<int>();
        
        for (int i = 0; i < _islandPresenter.Count; i++)
        {
            _activeIslandPresentersId.Add(i);
            _islandPresentersById.Add(i,_islandPresenter[i]);
            _islandPresentersById[i].SetUpIslandId(i);
        }
    }

    private void SubscribeToIslads()
    {
        foreach (var islandPresenter in _islandPresenter)
        {
            islandPresenter.LastGroupRemeins += OnLastGroupRemeinsOnIsland;
            islandPresenter.GroupDefeated += OnGroupDefeated;
        }
    }

    private void UnsubscribeFromIslads()
    {
        foreach (var islandPresenter in _islandPresenter)
        {
            islandPresenter.LastGroupRemeins -= OnLastGroupRemeinsOnIsland;
            islandPresenter.GroupDefeated -= OnGroupDefeated;
        }
    }

    private void Subscribe()
    {
        SubscribeToIslads();
        
        _agentPresenter.GroupSelected += OnGroupSelected;
        _agentPresenter.GroupUnselected += OnGroupUnselected;
        _agentPresenter.AgentAppointedOnGroup += OnAgentAppointed;
    }

    private void Unsubscribe()
    {
        UnsubscribeFromIslads();
        
        _agentPresenter.GroupSelected -= OnGroupSelected;
        _agentPresenter.GroupUnselected -= OnGroupUnselected;
        _agentPresenter.AgentAppointedOnGroup -= OnAgentAppointed;
    }
    
    private void OnLastGroupRemeinsOnIsland(int islandId)
    {
        _activeIslandPresentersId.Remove(islandId);
        UpdateMultiplicator(islandId); 
    }

    private void OnGroupDefeated(int islandId, int groupId)
    {
        UpdateMultiplicator(islandId);   
    }

    private void OnGroupSelected(int islandId, int groupId)
    {
        _islandPresenter[islandId].SelectGroup(groupId);
    }

    private void OnGroupUnselected(int islandId, int groupId)
    {
        _islandPresenter[islandId].UnselectGroup(groupId);
    }
    
    private void UpdateMultiplicator(int islandId)
    {
        _multiplicatorCalculator.IslandGroupCountDecrease(islandId);
        _companyPresenter.UpdateIslandMultiplicator(_multiplicatorCalculator.Calculate());
    }

    private void OnAgentAppointed(Agent agent,int islandId,int groupId)
    {
        if (_islandPresentersById.ContainsKey(islandId) == false)
            throw new ArgumentException("Not found island presenter id");
        
        _islandPresenter[islandId].OnBonusApplied(groupId,agent.LeftRelationBonus,agent.RightRelationBonus,agent.AttackBonus,agent.DefenseBonus,agent.WealthBonus);
    }
}
