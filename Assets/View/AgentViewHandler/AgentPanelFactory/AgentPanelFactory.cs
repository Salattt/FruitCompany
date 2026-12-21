using UnityEngine;

public class AgentPanelFactory : MonoBehaviour
{
    [SerializeField] private AgentPanel _agentPanelPrefab;

    public AgentPanel Generate(Sprite sprite,string name,string description,int id)
    {
        AgentPanel agentPanel = Instantiate(_agentPanelPrefab);
        
        agentPanel.SetUp(sprite,name,description,id);
        
        return agentPanel;
    }
}
