using UnityEngine;

public class GroupView
{
    private Color _color;
    private Animator _groupMenPrefab;
    
    public string Name{get;}
    public int Id { get; }
    
    public GroupView(Color color, string name, Animator groupMenPrefab,int id)
    {
        _color = color;
        Name = name;
        _groupMenPrefab = groupMenPrefab;
        Id =id;
    }

    public Color GetColor()
    {
        return new Color(_color.r, _color.g, _color.b, _color.a);
    }

    public Animator GetGroupMenPrefab()
    {
        return _groupMenPrefab;
    }
}
