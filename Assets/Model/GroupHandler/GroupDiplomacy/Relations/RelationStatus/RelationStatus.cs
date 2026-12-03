public abstract class RelationStatus
{
    protected int StatusNumber;
    
    public abstract bool IsInWar();
    public abstract bool IsInUnion();

    public abstract int GetStatusNumber();
}
