using System.Collections.Generic;
using UnityEngine;

public class TechFactory : MonoBehaviour
{
    [SerializeField] private List<TechBlueprint>  _blueprints;

    private Dictionary<int, TechModel> _models;
    private Dictionary<int,TechView> _views;

    public void Generate()
    {
        _models = new Dictionary<int, TechModel>();
        _views = new Dictionary<int, TechView>();

        foreach (var blueprint in _blueprints)
        {
            _models.Add(blueprint.Id, new TechModel(blueprint.Id, blueprint.MaxLvl, 
                blueprint.BaseCost,blueprint.BananaTechMultiplicator, blueprint.BaseBananaTimeMultiplicator,
                blueprint.BananaTimeMultiplicatorBonus,blueprint.BaseBananaProduction,blueprint.BananaProductionFrequency,
                blueprint.AgentCount, blueprint.AgentsRowMaxCount,blueprint.AgentUpdateFrequency,blueprint.GetPossibleAgents()));
        }
    }
    
    public Dictionary<int, TechModel> Models => _models;
}
