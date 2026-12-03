public class Relation
{
    public RelationStatus _status;
    private StatusChanger _statusChanger;
    
    public int Group1Id { get; }
    public int Group2Id { get; }
    public bool IsInWar => _status.IsInWar();

    public Relation(RelationStatus status, int group1Id, int group2Id)
    {
        _status = status;
        Group1Id = group1Id;
        Group2Id = group2Id;
        _statusChanger = new StatusChanger();
    }

    public int GetRelation()
    {
        return _status.GetStatusNumber();
    }
    
    public void ChangeStatus(int change)
    {
        _status = _statusChanger.ChangeStatus(_status, change);
    }
}
