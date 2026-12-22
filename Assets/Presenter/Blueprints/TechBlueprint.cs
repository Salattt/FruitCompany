using System.Collections.Generic;
using UnityEngine;

public class TechBlueprint : ScriptableObject
{
    [SerializeField] private IReadOnlyList<int> possibleAgents;
    
    [SerializeField] private Sprite _icon;
    [SerializeField] private float _agentUpdateFrequency;
    [SerializeField] private float _bananaProductionFrequency;
    [SerializeField] private float _bananaTechMultiplicator;
    [SerializeField] private float _baseBananaTimeMultiplicator;
    [SerializeField] private float _bananaTimeMultiplicatorBonus;
    [SerializeField] private int _id;
    [SerializeField] private int _maxLvl;
    [SerializeField] private int _baseBananaProduction;
    [SerializeField] private int _agentCount;
    [SerializeField] private int _agentsRowMaxCount;
    [SerializeField] private uint _baseCostMantissa;
    [SerializeField] private uint _baseCostExponent;
    [SerializeField] private string _name;
    [SerializeField] private string _description;
    
    public float AgentUpdateFrequency  => _agentUpdateFrequency;
    public float BananaTechMultiplicator => _bananaTechMultiplicator;
    public float BaseBananaTimeMultiplicator => _baseBananaTimeMultiplicator;
    public float BananaTimeMultiplicatorBonus => _bananaTimeMultiplicatorBonus;
    public int BaseBananaProduction => _baseBananaProduction;
    public float BananaProductionFrequency => _bananaProductionFrequency;
    public int AgentCount => _agentCount;
    public int AgentsRowMaxCount => _agentsRowMaxCount;
    public Sprite Icon => _icon;
    public int Id => _id;
    public int MaxLvl => _maxLvl;
    public string Name => _name;
    public string Description => _description;
    public BigNumber BaseCost => new BigNumber(_baseCostMantissa,_baseCostExponent);
    
    public IReadOnlyList<int> GetPossibleAgents()
    {
        return possibleAgents;
    }
}
