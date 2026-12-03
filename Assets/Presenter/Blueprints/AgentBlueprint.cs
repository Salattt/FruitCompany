using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "AgentBlueprint", menuName = "Scriptable Objects/AgentBlueprint")]
public class AgentBlueprint : ScriptableObject
{
    [SerializeField] private string _name;
    [SerializeField] private Sprite _sprite;
    [SerializeField] private int _attackBonus;
    [SerializeField] private int _defenseBonus;
    [SerializeField] private int _wealthBonus;
    [SerializeField] private int _rightRelationBonus;
    [SerializeField] private int _leftRelationBonus;
    [SerializeField] private string _description;
    
    public string Name => _name;
    public Sprite Sprite => _sprite;
    public int AttackBonus => _attackBonus;
    public int DefenseBonus => _defenseBonus;
    public int WealthBonus => _wealthBonus;
    public int RightRelationBonus => _rightRelationBonus;
    public int LeftRelationBonus => _leftRelationBonus;
    public string Description => _description;
}
