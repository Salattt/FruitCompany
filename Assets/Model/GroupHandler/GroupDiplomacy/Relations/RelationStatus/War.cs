public class War : RelationStatus
{
    public War()
    {
        StatusNumber = 0;
    }
    
    public override bool IsInWar()
    {
        return true;    
    }

    public override bool IsInUnion()
    {
        return false;
    }

    public override int GetStatusNumber()
    {
        return StatusNumber;
    }
}
