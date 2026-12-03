using UnityEngine;

[CreateAssetMenu(fileName = "GroupBlueprint", menuName = "Scriptable Objects/GroupBlueprint")]
public class GroupBlueprint : ScriptableObject
{
    [SerializeField] private string _name;
    [SerializeField] private Color _color;
    [SerializeField] private Animator _groupMenPrefab;
    [SerializeField] private int _investInfrastructureChance;
    [SerializeField] private int _investInAttackChance;
    [SerializeField] private int _investInDefenceChance;
    
    public string Name => _name;
    public Color Color => _color;
    public Animator GroupMenPrefab => _groupMenPrefab;
    public int InvestInfrastructureChance => _investInfrastructureChance;
    public int InvestInAttackChance => _investInAttackChance;
    public int InvestInDefenceChance => _investInDefenceChance;
}
