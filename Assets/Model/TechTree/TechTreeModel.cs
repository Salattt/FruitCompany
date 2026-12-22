using System;
using System.Collections.Generic;

public class TechTreeModel
{
    private Dictionary<int,TechModel>  _techModelsById;

    public event Action<int,int> TechLvlChanged;
    
    public TechTreeModel(Dictionary<int,TechModel>  techModelsById)
    {
        _techModelsById = techModelsById;
    }

    public void IncreaseLvl(int id)
    {
           _techModelsById[id].IncreaseLvl();
    }

    public BigNumber GetCostByTechId(int id)
    {
        return _techModelsById[id].Cost;
    }
    
    public TechBonuses GetTechBonuses()
    {
        List<int> possibleAgents = new List<int>();
        
        float bananaTechMultiplicator =0 ;
        float baseBananaTimeMultiplicator=0;
        float bananaTimeMultiplicatorBonus=0;
        float bananaProductionFrequency=0;
        float agentUpdateFrequency=0;
        int baseBananaProduction=0;
        int agentCount=0;
        int agentsRowMaxCount=0;

        foreach (TechModel techModel in _techModelsById.Values)
        {
            if (techModel.CurrentLvl != 0)
            {
                if (techModel.PossibleAgents.Count > 0)
                {
                    foreach (int agentId in techModel.PossibleAgents)
                        possibleAgents.Add(agentId);
                }
                
                bananaTechMultiplicator += techModel.BananaTechMultiplicator;
                baseBananaTimeMultiplicator += techModel.BaseBananaTimeMultiplicator;
                bananaTimeMultiplicatorBonus += techModel.BananaTimeMultiplicatorBonus;
                bananaProductionFrequency += techModel.BananaProductionFrequency;
                baseBananaProduction += techModel.BaseBananaProduction;
                agentUpdateFrequency += techModel.AgentUpdateFrequency;
                agentCount += techModel.AgentCount;
                agentsRowMaxCount += techModel.AgentsRowMaxCount;
            }
        }

        return new TechBonuses(bananaTechMultiplicator,baseBananaProduction,bananaTimeMultiplicatorBonus,
            baseBananaTimeMultiplicator,agentCount,agentsRowMaxCount,agentUpdateFrequency,
            bananaProductionFrequency,possibleAgents);
    }
    
    private void SubscribeToTech()
    {
        foreach (TechModel tech in _techModelsById.Values)
        {
            tech.LvlIncrease += OnLvlChanged;
        }
    }

    private void UnsubscribeFromTech()
    {
        foreach (TechModel tech in _techModelsById.Values)
        {
            tech.LvlIncrease -= OnLvlChanged;
        }
    }

    private void OnLvlChanged(int id,int lvl)
    {
        TechLvlChanged?.Invoke(id,lvl);
    }
}
