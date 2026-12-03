using UnityEngine;
using UnityEngine.UI;

public class AgentView
{
    public int Id { get; }
    private string _name;
    private string _description;
    private Sprite _sprite;

    public string Name => _name;
    public string Description => _description;
    public Sprite Sprite => _sprite;
    
    public AgentView(int id, string name,string description, Sprite sprite)
    {
        Id = id;
        _name = name;
        _sprite = sprite;
        _description = description;
    }
}
