public class Union : RelationStatus
{
    public Union()
    {
        StatusNumber = 2;
    }
    
    public override bool IsInWar()
    {
        return false;
    }

    public override bool IsInUnion()
    {
        return true;
    }

    public override int GetStatusNumber()
    {
        return StatusNumber;
    }
}
