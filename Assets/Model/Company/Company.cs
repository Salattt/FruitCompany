using System;

public class Company
{
    private BigNumber _bananaCount;
    private int _baseBananaProduction;
    private float _bananaTechMultiplicator;
    private float _bananaTimeMultiplicator;
    private float _bananaTimeMultiplicatorBonus;
    private float _bananaIslandMultiplicator;
    private float _timer;
    private float _timeToUpdate;

    
    public event Action<string> BananaCountChanged;
    public event Action<string> MultiplicatorsChanged;
    
    public Company(float  bananaTechMultiplicator, int baseBaseBananaProduction,  float timeMultiplicatorBonus , float bananaTimeMultiplicatorBonus, float productionFrequency)
    {
        _bananaTechMultiplicator = bananaTechMultiplicator;
        _baseBananaProduction = baseBaseBananaProduction;
        _bananaTimeMultiplicatorBonus = timeMultiplicatorBonus;
        _bananaTimeMultiplicator = bananaTimeMultiplicatorBonus;
        _timeToUpdate = productionFrequency;
        _bananaCount = new BigNumber(0);
        
        UpdateIslandMultiplicator(1);
    }
    
    public void Update(float deltaTime)
    {   
        _timer += deltaTime;

        if (_timer > _timeToUpdate)
        {
            _timer -= _timeToUpdate;
            AddBanana();
            UpdateMultiplicators();
        }
    }

    public void UpdateIslandMultiplicator(float newMultiplicator)
    {
        _bananaIslandMultiplicator = newMultiplicator;
        
        MultiplicatorsChanged?.Invoke(GetMultiplicatorsString());
    }

    public void CallEvents()
    {
        MultiplicatorsChanged?.Invoke(GetMultiplicatorsString());
        BananaCountChanged?.Invoke(_bananaCount.ToShortString());
    }
    
    private void UpdateMultiplicators()
    {
        _bananaTimeMultiplicator += _bananaTimeMultiplicatorBonus;
        
        MultiplicatorsChanged?.Invoke(GetMultiplicatorsString());
    }

    private string GetMultiplicatorsString()
    {
        return new string($" {_bananaTechMultiplicator} X {_bananaTimeMultiplicator} X {_bananaIslandMultiplicator}");
    }
    
    private void AddBanana()
    {
        _bananaCount += _baseBananaProduction *
                        _bananaTechMultiplicator * _bananaIslandMultiplicator * _bananaTimeMultiplicator;
        
        BananaCountChanged?.Invoke(_bananaCount.ToShortString());
    }
}