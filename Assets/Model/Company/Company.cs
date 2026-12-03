public class Company
{
    private float _bananaTimeMultiplicatorBonus;
    
    public float BananaTechMultiplicator { get;}
    public float BananaTimeMultiplicator { get; private set; }
    public int BananaCost { get;}
    public int AgentCountInLine { get;}
    public int AgentsLineMaxCount { get;}
    
    public Company(float  bananaTechMultiplicator, int bananaCost,  float timeMultiplicatorBonus , float baseBananaTimeMultiplicatorBonus,
        int agentCountInLine, int agentsLineMaxCount)
    {
        BananaTechMultiplicator = bananaTechMultiplicator;
        BananaCost = bananaCost;
        _bananaTimeMultiplicatorBonus = timeMultiplicatorBonus;
        BananaTimeMultiplicator = baseBananaTimeMultiplicatorBonus;
        AgentCountInLine = agentCountInLine;
        AgentsLineMaxCount = agentsLineMaxCount;
    }
    
    public void Update()
    {
        BananaTimeMultiplicator += _bananaTimeMultiplicatorBonus;
    }
}