using System;
using System.Collections.Generic;
using UnityEngine;

public class MainPresenter : MonoBehaviour
{
    [SerializeField] private AgentPresenter _agentPresenter;
    [SerializeField] private List<IslandPresenter> _islandPresenter;

    private Dictionary<int,IslandPresenter> _islandPresentersById;
    
    private void OnEnable()
    {
        SetUpId();
    }

    public void Prepare(TechBonuses bonuses)
    {
        _agentPresenter.Prepare(bonuses);

        foreach (var islandPresenter in _islandPresenter)
        {
            islandPresenter.Prepare(bonuses);  
        }
    }

    public void UpdateModels(float deltaTime)
    {
        _agentPresenter.UpdateModel(deltaTime);

        foreach (var islandPresenter in _islandPresenter)
        {
            islandPresenter.UpdateModel(deltaTime);
        }
    }
    
    private void SetUpId()
    {
        _islandPresentersById = new Dictionary<int, IslandPresenter>();
        
        for (int i = 0; i < _islandPresenter.Count; i++)
        {
            _islandPresentersById.Add(i,_islandPresenter[i]);
            _islandPresentersById[i].SetUpIslandId(i);
        }
    }
}
