using System;
using System.Collections.Generic;

public class TechModel
{
    private BigNumber _baseCost;
    
    public event Action<int> LvlIncrease;
    
    public IReadOnlyList<int> PossibleAgents { get; private set; }
    public int Id { get; private set; }
    public int MaxLvl{ get; private set; }
    public int CurrentLvl{ get; private set; }
    public string Name{ get; private set; }
    public string Description{ get; private set; }
    public float BananaTechMultiplicator { get;private set;}
    public float BaseBananaTimeMultiplicator { get; private set;}
    public float BananaTimeMultiplicatorBonus { get;  private set;}
    public int BaseBananaProduction { get;private set;}
    public float BananaProductionFrequency { get; private set;}
    public int AgentCount { get;private set;}
    public int AgentsRowMaxCount { get;private set;}
    public float AgentUpdateFrequency { get; private set;}

    public BigNumber Cost
    {
        get
        {
            return _baseCost + ( CurrentLvl * _baseCost * TechConf.CostMultiplicatorByLvl);
        }
    }

    public TechModel(int id, int maxLvl, int currentLvl, BigNumber cost, string name, string description, float bananaTechMultiplicator,
        float baseBananaTimeMultiplicator, float bananaTimeMultiplicatorBonus, int baseBananaProduction, float bananaProductionFrequency,
        int agentCount, int agentsRowMaxCount, float agentUpdateFrequency,IReadOnlyList<int> possibleAgents)
    {
        Id = id;
        MaxLvl = maxLvl;
        CurrentLvl = currentLvl;
        _baseCost = cost;
        Name = name;
        Description = description;
        BananaTechMultiplicator = bananaTechMultiplicator;
        BaseBananaTimeMultiplicator = baseBananaTimeMultiplicator;
        BananaTimeMultiplicatorBonus = bananaTimeMultiplicatorBonus;
        BaseBananaProduction = baseBananaProduction;
        BananaProductionFrequency = bananaProductionFrequency;
        AgentCount = agentCount;
        AgentsRowMaxCount = agentsRowMaxCount;
        AgentUpdateFrequency = agentUpdateFrequency;
        PossibleAgents = possibleAgents;
    }
    
    public void IcreaseLvl()
    {
        CurrentLvl++;
        LvlIncrease?.Invoke(Id);
    }
}
