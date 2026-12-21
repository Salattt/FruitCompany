using System;
using System.Collections.Generic;
using UnityEngine;

public class RoundManager : MonoBehaviour
{
    [SerializeField] private MainPresenter _mainPresenter;
    
    private bool _isRoundStarted = false;

    private TechBonuses _bonuses = new TechBonuses(1, 50, 1, 1, 3,
        3, 3, 2,new List<int> { 0, 1, 2, 3 ,4});
    
    private void Update()
    {
        if(_isRoundStarted)
            UpdateModels(Time.deltaTime);
    }

    public void StartRound()
    {
        PrepareRound(_bonuses);
        
        _isRoundStarted = true;
    }

    private void PrepareRound(TechBonuses bonuses)
    {
        _mainPresenter.Prepare(bonuses);
    }

    private void UpdateModels(float deltaTime)
    {
        _mainPresenter.UpdateModels(deltaTime);
    }
}
